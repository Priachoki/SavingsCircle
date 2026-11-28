using Microsoft.EntityFrameworkCore;
using SavingsCircle.API.Data;
using SavingsCircle.API.Repositories;
using SavingsCircle.API.Repositories.Interfaces;
using SavingsCircle.API.Middleware;

namespace SavingsCircle.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // connect EF Core to SQL Server using the connection string in appsettings.json
            builder.Services.AddDbContext<SavingsCircleDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // repositories: one per request, sharing the same DbContext
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<ISavingsGroupRepository, SavingsGroupRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IRoundRepository, RoundRepository>();
            builder.Services.AddScoped<IContributionRepository, ContributionRepository>();
            builder.Services.AddScoped<IInvitationRepository, InvitationRepository>();

            //one place that turns exceptions into status codes and JSON errors
            builder.Services.AddExceptionHandler<AppExceptionHandler>();
            builder.Services.AddProblemDetails();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            app.UseExceptionHandler();

            // create or update the database and add sample data when the app starts
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<SavingsCircleDbContext>();
                db.Database.Migrate();
                DbSeeder.Seed(db);
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
