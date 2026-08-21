using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserService.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexOnUserProfileEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Índice único case-insensitive: nunca deve haver dois perfis com o mesmo e-mail,
            // mesmo grafado com maiúsculas/minúsculas diferentes.
            migrationBuilder.Sql(
                "CREATE UNIQUE INDEX \"IX_user_profiles_Email_lower\" ON users.user_profiles (lower(\"Email\"));");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX users.\"IX_user_profiles_Email_lower\";");
        }
    }
}
