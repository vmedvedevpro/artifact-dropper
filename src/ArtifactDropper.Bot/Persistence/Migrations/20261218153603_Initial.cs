using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtifactDropper.Bot.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "drops",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    channel_id = table.Column<long>(type: "bigint", nullable: false),
                    channel_title = table.Column<string>(type: "text", nullable: false),
                    channel_username = table.Column<string>(type: "text", nullable: true),
                    join_url = table.Column<string>(type: "text", nullable: false),
                    bonus_url = table.Column<string>(type: "text", nullable: false),
                    added_by = table.Column<long>(type: "bigint", nullable: false),
                    added_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_drops", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "leads",
                columns: table => new
                {
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    drop_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    bonus_received_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_leads", x => new { x.user_id, x.drop_code });
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    username = table.Column<string>(type: "text", nullable: true),
                    first_name = table.Column<string>(type: "text", nullable: false),
                    last_name = table.Column<string>(type: "text", nullable: true),
                    first_seen_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    last_seen_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_drops_added_by",
                table: "drops",
                column: "added_by");

            migrationBuilder.CreateIndex(
                name: "ix_drops_channel_id",
                table: "drops",
                column: "channel_id");

            migrationBuilder.CreateIndex(
                name: "ix_leads_drop_code",
                table: "leads",
                column: "drop_code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "drops");

            migrationBuilder.DropTable(
                name: "leads");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
