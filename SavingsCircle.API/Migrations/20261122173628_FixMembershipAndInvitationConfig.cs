using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SavingsCircle.API.Migrations
{
    /// <inheritdoc />
    public partial class FixMembershipAndInvitationConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invitations_Users_CreatedById",
                table: "Invitations");

            migrationBuilder.DropIndex(
                name: "IX_Memberships_UserId",
                table: "Memberships");

            migrationBuilder.DropIndex(
                name: "IX_Invitations_CreatedById",
                table: "Invitations");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Invitations");

            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "Memberships",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Memberships_UserId_GroupId",
                table: "Memberships",
                columns: new[] { "UserId", "GroupId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Invitations_CreatedByUserId",
                table: "Invitations",
                column: "CreatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Invitations_Users_CreatedByUserId",
                table: "Invitations",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invitations_Users_CreatedByUserId",
                table: "Invitations");

            migrationBuilder.DropIndex(
                name: "IX_Memberships_UserId_GroupId",
                table: "Memberships");

            migrationBuilder.DropIndex(
                name: "IX_Invitations_CreatedByUserId",
                table: "Invitations");

            migrationBuilder.AlterColumn<int>(
                name: "Role",
                table: "Memberships",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<int>(
                name: "CreatedById",
                table: "Invitations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Memberships_UserId",
                table: "Memberships",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Invitations_CreatedById",
                table: "Invitations",
                column: "CreatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Invitations_Users_CreatedById",
                table: "Invitations",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
