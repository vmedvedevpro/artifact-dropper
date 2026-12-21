using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtifactDropper.Bot.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDropTexts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "drop_texts",
                columns: table => new
                {
                    kind = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    drop_code = table.Column<string>(type: "character varying(64)", nullable: false),
                    value = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_drop_texts", x => new { x.drop_code, x.kind });
                    table.ForeignKey(
                        name: "fk_drop_texts_drops_drop_code",
                        column: x => x.drop_code,
                        principalTable: "drops",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "drop_texts");
        }
    }
}
