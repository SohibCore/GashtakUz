using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace GashtakUz.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SYS_GROUP",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NAME = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DESCRIPTION = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IMAGE = table.Column<string>(type: "text", nullable: true),
                    CREATE_USER_ID = table.Column<long>(type: "bigint", nullable: true),
                    CREATED_AT = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    MODIFIED_USER_ID = table.Column<long>(type: "bigint", nullable: true),
                    MODIFIED_AT = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYS_GROUP", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "SYS_ROLE",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NAME = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DESCRIPTION = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CREATE_USER_ID = table.Column<long>(type: "bigint", nullable: true),
                    CREATED_AT = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    MODIFIED_USER_ID = table.Column<long>(type: "bigint", nullable: true),
                    MODIFIED_AT = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYS_ROLE", x => x.ID);
                    table.UniqueConstraint("AK_SYS_ROLE_NAME", x => x.NAME);
                });

            migrationBuilder.CreateTable(
                name: "SYS_USER",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    USER_NAME = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PASSWORD = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    FULL_NAME = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    SHORT_NAME = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    PHONE_NUMBER = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    EMAIL = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PROFILE_IMAGE = table.Column<string>(type: "text", nullable: true),
                    CREATE_USER_ID = table.Column<long>(type: "bigint", nullable: true),
                    CREATED_AT = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    MODIFIED_USER_ID = table.Column<long>(type: "bigint", nullable: true),
                    MODIFIED_AT = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYS_USER", x => x.ID);
                    table.UniqueConstraint("AK_SYS_USER_EMAIL", x => x.EMAIL);
                    table.UniqueConstraint("AK_SYS_USER_FULL_NAME", x => x.FULL_NAME);
                    table.UniqueConstraint("AK_SYS_USER_PHONE_NUMBER", x => x.PHONE_NUMBER);
                    table.UniqueConstraint("AK_SYS_USER_USER_NAME", x => x.USER_NAME);
                });

            migrationBuilder.CreateTable(
                name: "SYS_MEETING",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GROUP_ID = table.Column<long>(type: "bigint", nullable: false),
                    TITLE = table.Column<string>(type: "text", nullable: true),
                    SCHEDULED_DATE = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    MEETING_STATUS = table.Column<string>(type: "text", nullable: false),
                    CREATE_USER_ID = table.Column<long>(type: "bigint", nullable: true),
                    CREATED_AT = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    MODIFIED_USER_ID = table.Column<long>(type: "bigint", nullable: true),
                    MODIFIED_AT = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYS_MEETING", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SYS_MEETING_SYS_GROUP_GROUP_ID",
                        column: x => x.GROUP_ID,
                        principalTable: "SYS_GROUP",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SYS_PENALTY_RULE",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GroupId = table.Column<long>(type: "bigint", nullable: false),
                    ABSENCE_FINE = table.Column<decimal>(type: "numeric", nullable: false),
                    LATE_FINE = table.Column<decimal>(type: "numeric", nullable: false),
                    GRACE_PERIOD_MINUTES = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYS_PENALTY_RULE", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SYS_PENALTY_RULE_SYS_GROUP_GroupId",
                        column: x => x.GroupId,
                        principalTable: "SYS_GROUP",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SYS_GROUP_MEMBER",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    USER_ID = table.Column<long>(type: "bigint", nullable: false),
                    GROUP_ID = table.Column<long>(type: "bigint", nullable: false),
                    ROLE_ID = table.Column<int>(type: "integer", nullable: false),
                    JOINED_AT = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CREATE_USER_ID = table.Column<long>(type: "bigint", nullable: true),
                    CREATED_AT = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    MODIFIED_USER_ID = table.Column<long>(type: "bigint", nullable: true),
                    MODIFIED_AT = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYS_GROUP_MEMBER", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SYS_GROUP_MEMBER_SYS_GROUP_GROUP_ID",
                        column: x => x.GROUP_ID,
                        principalTable: "SYS_GROUP",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SYS_GROUP_MEMBER_SYS_ROLE_ROLE_ID",
                        column: x => x.ROLE_ID,
                        principalTable: "SYS_ROLE",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SYS_GROUP_MEMBER_SYS_USER_USER_ID",
                        column: x => x.USER_ID,
                        principalTable: "SYS_USER",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SYS_ATTENDANCE",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MEETING_ID = table.Column<long>(type: "bigint", nullable: false),
                    GROUP_MEMBER_ID = table.Column<long>(type: "bigint", nullable: false),
                    AttendanceStatus = table.Column<string>(type: "text", nullable: false),
                    ARRIVAL_TIME = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    NOTE = table.Column<string>(type: "text", nullable: true),
                    CREATE_USER_ID = table.Column<long>(type: "bigint", nullable: true),
                    CREATED_AT = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    MODIFIED_USER_ID = table.Column<long>(type: "bigint", nullable: true),
                    MODIFIED_AT = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYS_ATTENDANCE", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SYS_ATTENDANCE_SYS_GROUP_MEMBER_GROUP_MEMBER_ID",
                        column: x => x.GROUP_MEMBER_ID,
                        principalTable: "SYS_GROUP_MEMBER",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SYS_ATTENDANCE_SYS_MEETING_MEETING_ID",
                        column: x => x.MEETING_ID,
                        principalTable: "SYS_MEETING",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SYS_PENALTY",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AttendanceId = table.Column<long>(type: "bigint", nullable: false),
                    AMOUNT = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Reason = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IS_PAID = table.Column<bool>(type: "boolean", nullable: false),
                    PAID_DATE = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYS_PENALTY", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SYS_PENALTY_SYS_ATTENDANCE_AttendanceId",
                        column: x => x.AttendanceId,
                        principalTable: "SYS_ATTENDANCE",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SYS_ATTENDANCE_GROUP_MEMBER_ID",
                table: "SYS_ATTENDANCE",
                column: "GROUP_MEMBER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_SYS_ATTENDANCE_MEETING_ID",
                table: "SYS_ATTENDANCE",
                column: "MEETING_ID");

            migrationBuilder.CreateIndex(
                name: "IX_SYS_GROUP_MEMBER_GROUP_ID",
                table: "SYS_GROUP_MEMBER",
                column: "GROUP_ID");

            migrationBuilder.CreateIndex(
                name: "IX_SYS_GROUP_MEMBER_ROLE_ID",
                table: "SYS_GROUP_MEMBER",
                column: "ROLE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_SYS_GROUP_MEMBER_USER_ID",
                table: "SYS_GROUP_MEMBER",
                column: "USER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_SYS_MEETING_GROUP_ID",
                table: "SYS_MEETING",
                column: "GROUP_ID");

            migrationBuilder.CreateIndex(
                name: "IX_SYS_PENALTY_AttendanceId",
                table: "SYS_PENALTY",
                column: "AttendanceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SYS_PENALTY_RULE_GroupId",
                table: "SYS_PENALTY_RULE",
                column: "GroupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SYS_PENALTY");

            migrationBuilder.DropTable(
                name: "SYS_PENALTY_RULE");

            migrationBuilder.DropTable(
                name: "SYS_ATTENDANCE");

            migrationBuilder.DropTable(
                name: "SYS_GROUP_MEMBER");

            migrationBuilder.DropTable(
                name: "SYS_MEETING");

            migrationBuilder.DropTable(
                name: "SYS_ROLE");

            migrationBuilder.DropTable(
                name: "SYS_USER");

            migrationBuilder.DropTable(
                name: "SYS_GROUP");
        }
    }
}
