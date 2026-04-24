using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PackMan.Application.Migrations
{
    /// <inheritdoc />
    public partial class CacheValidityAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "ArtifactCacheValidity",
                table: "Repository",
                type: "smallint",
                nullable: false,
                defaultValue: (byte)60);

            migrationBuilder.AddColumn<byte>(
                name: "NotFoundCacheValidity",
                table: "Repository",
                type: "smallint",
                nullable: false,
                defaultValue: (byte)60);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArtifactCacheValidity",
                table: "Repository");

            migrationBuilder.DropColumn(
                name: "NotFoundCacheValidity",
                table: "Repository");
        }
    }
}
