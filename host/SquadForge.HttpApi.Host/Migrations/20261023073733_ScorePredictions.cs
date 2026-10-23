using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SquadForge.Migrations
{
    /// <inheritdoc />
    public partial class ScorePredictions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "score_predictions",
                schema: "squad_forge",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    match_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_member_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    home_score = table.Column<int>(type: "integer", nullable: false),
                    away_score = table.Column<int>(type: "integer", nullable: false),
                    result = table.Column<int>(type: "integer", nullable: true),
                    points = table.Column<int>(type: "integer", nullable: true),
                    extra_properties = table.Column<string>(type: "text", nullable: false),
                    concurrency_stamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creator_id = table.Column<Guid>(type: "uuid", nullable: true),
                    last_modification_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    last_modifier_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_score_predictions", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_score_predictions_match_id_team_member_id",
                schema: "squad_forge",
                table: "score_predictions",
                columns: new[] { "match_id", "team_member_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_score_predictions_team_id_match_id",
                schema: "squad_forge",
                table: "score_predictions",
                columns: new[] { "team_id", "match_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "score_predictions",
                schema: "squad_forge");
        }
    }
}
