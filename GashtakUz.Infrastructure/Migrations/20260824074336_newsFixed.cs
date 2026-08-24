using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GashtakUz.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class newsFixed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CREATED_AT",
                table: "SYS_PENALTY_RULE",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "CREATE_USER_ID",
                table: "SYS_PENALTY_RULE",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IS_ACTIVE",
                table: "SYS_PENALTY_RULE",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "MODIFIED_AT",
                table: "SYS_PENALTY_RULE",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "MODIFIED_USER_ID",
                table: "SYS_PENALTY_RULE",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CREATED_AT",
                table: "SYS_PENALTY",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "CREATE_USER_ID",
                table: "SYS_PENALTY",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IS_ACTIVE",
                table: "SYS_PENALTY",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "MODIFIED_AT",
                table: "SYS_PENALTY",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "MODIFIED_USER_ID",
                table: "SYS_PENALTY",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CREATED_AT",
                table: "SYS_PENALTY_RULE");

            migrationBuilder.DropColumn(
                name: "CREATE_USER_ID",
                table: "SYS_PENALTY_RULE");

            migrationBuilder.DropColumn(
                name: "IS_ACTIVE",
                table: "SYS_PENALTY_RULE");

            migrationBuilder.DropColumn(
                name: "MODIFIED_AT",
                table: "SYS_PENALTY_RULE");

            migrationBuilder.DropColumn(
                name: "MODIFIED_USER_ID",
                table: "SYS_PENALTY_RULE");

            migrationBuilder.DropColumn(
                name: "CREATED_AT",
                table: "SYS_PENALTY");

            migrationBuilder.DropColumn(
                name: "CREATE_USER_ID",
                table: "SYS_PENALTY");

            migrationBuilder.DropColumn(
                name: "IS_ACTIVE",
                table: "SYS_PENALTY");

            migrationBuilder.DropColumn(
                name: "MODIFIED_AT",
                table: "SYS_PENALTY");

            migrationBuilder.DropColumn(
                name: "MODIFIED_USER_ID",
                table: "SYS_PENALTY");
        }
    }
}
