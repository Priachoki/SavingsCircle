using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SavingsCircle.API.Migrations
{
    /// <inheritdoc />
    public partial class AddInvitedEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "InvitedEmail",
                table: "Invitations",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Invitations_InvitedEmail",
                table: "Invitations",
                column: "InvitedEmail");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Invitations_InvitedEmail",
                table: "Invitations");

            migrationBuilder.DropColumn(
                name: "InvitedEmail",
                table: "Invitations");
        }
    }
}
