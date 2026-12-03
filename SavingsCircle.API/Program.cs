using Microsoft.EntityFrameworkCore;
using SavingsCircle.API.Data;
using SavingsCircle.API.Repositories;
using SavingsCircle.API.Repositories.Interfaces;
using SavingsCircle.API.Middleware;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Services;
using SavingsCircle.API.Services.Interfaces;
using SavingsCircle.API.Settings;
using System.Text.Json.Serialization;
using Scalar.AspNetCore;

namespace SavingsCircle.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

           

            // enums go in and out as text, e.g. "Monthly" instead of 1
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

            
            // connect EF Core to SQL Server; retry if the database is waking up (Azure SQL free tier pauses)
            builder.Services.AddDbContext<SavingsCircleDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    sql => sql.EnableRetryOnFailure()));

            // repositories: one per request, sharing the same DbContext
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<ISavingsGroupRepository, SavingsGroupRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IRoundService, RoundService>();
            builder.Services.AddScoped<IContributionService, ContributionService>();
            builder.Services.AddScoped<IRoundRepository, RoundRepository>();
            builder.Services.AddScoped<IContributionRepository, ContributionRepository>();
            builder.Services.AddScoped<IInvitationRepository, InvitationRepository>();
            builder.Services.AddScoped<IInvitationService, InvitationService>();

            //one place that turns exceptions into status codes and JSON errors
            builder.Services.AddExceptionHandler<AppExceptionHandler>();
            builder.Services.AddProblemDetails();

            // JWT settings from appsettings.json and User Secrets (Options pattern)
            builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
            var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()
                ?? throw new InvalidOperationException("The Jwt settings are missing.");

            if (jwtSettings.Key.Length < 32)
            {
                throw new InvalidOperationException("Jwt:Key must be set in User Secrets and be at least 32 characters.");
            }

            // check the token sent with each request
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    // keep the claim names exactly as they are in the token (e.g. "sub")
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtSettings.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwtSettings.Audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromMinutes(1)
                    };
                });
            builder.Services.AddAuthorization();

            // services
            builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IGroupAccessService, GroupAccessService>();
            builder.Services.AddScoped<IGroupService, GroupService>();
            builder.Services.AddScoped<IMemberService, MemberService>();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // CORS: let the Blazor client (running on localhost) call this API from the browser
            builder.Services.AddCors(options =>
                options.AddPolicy("BlazorClient", policy => policy
                    .SetIsOriginAllowed(origin => new Uri(origin).Host == "localhost")
                    .AllowAnyHeader()
                    .AllowAnyMethod()));

            var app = builder.Build();

            app.UseExceptionHandler();

            // create or update the database and add sample data when the app starts
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<SavingsCircleDbContext>();
                db.Database.Migrate();
                DbSeeder.Seed(db);
            }

            // API docs: the OpenAPI document + a Scalar page to browse and try the endpoints.
            // Not limited to Development so it also works on Azure.
            // Source: Scalar docs - https://guides.scalar.com/scalar/scalar-api-references/integrations/net-aspnet-core
            app.MapOpenApi();
            app.MapScalarApiReference(options => options.WithTitle("Savings Circle API"));

            // Opening the base URL goes straight to the docs instead of a blank 404
            app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();

            app.UseHttpsRedirection();

            app.UseCors("BlazorClient");

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
