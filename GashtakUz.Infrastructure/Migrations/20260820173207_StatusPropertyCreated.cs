using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GashtakUz.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class StatusPropertyCreated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "STATUS",
                table: "SYS_USER",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "STATUS",
                table: "SYS_ROLE",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "STATUS",
                table: "SYS_PENALTY_RULE",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "STATUS",
                table: "SYS_PENALTY",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "STATUS",
                table: "SYS_MEETING",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "STATUS",
                table: "SYS_GROUP_MEMBER",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "STATUS",
                table: "SYS_GROUP",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "STATUS",
                table: "SYS_ATTENDANCE",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "STATUS",
                table: "SYS_USER");

            migrationBuilder.DropColumn(
                name: "STATUS",
                table: "SYS_ROLE");

            migrationBuilder.DropColumn(
                name: "STATUS",
                table: "SYS_PENALTY_RULE");

            migrationBuilder.DropColumn(
                name: "STATUS",
                table: "SYS_PENALTY");

            migrationBuilder.DropColumn(
                name: "STATUS",
                table: "SYS_MEETING");

            migrationBuilder.DropColumn(
                name: "STATUS",
                table: "SYS_GROUP_MEMBER");

            migrationBuilder.DropColumn(
                name: "STATUS",
                table: "SYS_GROUP");

            migrationBuilder.DropColumn(
                name: "STATUS",
                table: "SYS_ATTENDANCE");
        }
    }
}
