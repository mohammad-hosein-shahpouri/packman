using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PackManApplication.Migrations
{
    /// <inheritdoc />
    public partial class CreatedOnAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "StorageClass",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Repository",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "Path",
                table: "Metadata",
                type: "character varying(64)",
                unicode: false,
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldUnicode: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Metadata",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Etag",
                table: "Metadata",
                type: "character varying(32)",
                unicode: false,
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastDownload",
                table: "Metadata",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Distribution",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Component",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Artifact",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "CleanupPolicy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(32)", unicode: false, maxLength: 32, nullable: false),
                    Notes = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    ComponentsOlderThan = table.Column<int>(type: "integer", nullable: true),
                    ComponentsUsedMoreThan = table.Column<int>(type: "integer", nullable: true),
                    RepositoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CleanupPolicy", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CleanupPolicy_Repository_RepositoryId",
                        column: x => x.RepositoryId,
                        principalTable: "Repository",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CleanupPolicy_Name",
                table: "CleanupPolicy",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CleanupPolicy_RepositoryId",
                table: "CleanupPolicy",
                column: "RepositoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CleanupPolicy");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "StorageClass");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Repository");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Metadata");

            migrationBuilder.DropColumn(
                name: "Etag",
                table: "Metadata");

            migrationBuilder.DropColumn(
                name: "LastDownload",
                table: "Metadata");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Distribution");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Component");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Artifact");

            migrationBuilder.AlterColumn<string>(
                name: "Path",
                table: "Metadata",
                type: "text",
                unicode: false,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(64)",
                oldUnicode: false,
                oldMaxLength: 64);
        }
    }
}
