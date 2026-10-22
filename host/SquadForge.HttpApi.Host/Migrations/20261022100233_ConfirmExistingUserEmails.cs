using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SquadForge.Migrations
{
    /// <summary>
    /// Sign-in now requires a confirmed e-mail address. Everyone who registered before that keeps access:
    /// their addresses count as confirmed. Data only; the schema does not change.
    /// </summary>
    public partial class ConfirmExistingUserEmails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE users SET email_confirmed = TRUE WHERE email_confirmed = FALSE;");
        }

        /// <inheritdoc />
        /// <remarks>Which addresses were confirmed before cannot be told apart afterwards, so nothing is undone.</remarks>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
