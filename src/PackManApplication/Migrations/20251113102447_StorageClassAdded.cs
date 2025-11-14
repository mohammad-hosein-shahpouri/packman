using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PackManApplication.Migrations
{
    /// <inheritdoc />
    public partial class StorageClassAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "RemoteUrl",
                table: "Repository",
                type: "character varying(64)",
                unicode: false,
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Repository",
                type: "character varying(32)",
                unicode: false,
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldUnicode: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPublic",
                table: "Repository",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "StorageClassId",
                table: "Repository",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "Metadata",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Path = table.Column<string>(type: "text", unicode: false, nullable: false),
                    RepositoryId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Metadata", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Metadata_Repository_RepositoryId",
                        column: x => x.RepositoryId,
                        principalTable: "Repository",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StorageClass",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(32)", unicode: false, maxLength: 32, nullable: false),
                    Kind = table.Column<byte>(type: "smallint", nullable: false),
                    LocalDataDirectory = table.Column<string>(type: "character varying(64)", unicode: false, maxLength: 64, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StorageClass", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Repository_StorageClassId",
                table: "Repository",
                column: "StorageClassId");

            migrationBuilder.CreateIndex(
                name: "IX_Metadata_Path_RepositoryId",
                table: "Metadata",
                columns: new[] { "Path", "RepositoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Metadata_RepositoryId",
                table: "Metadata",
                column: "RepositoryId");

            migrationBuilder.CreateIndex(
                name: "IX_StorageClass_Name",
                table: "StorageClass",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Repository_StorageClass_StorageClassId",
                table: "Repository",
                column: "StorageClassId",
                principalTable: "StorageClass",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Repository_StorageClass_StorageClassId",
                table: "Repository");

            migrationBuilder.DropTable(
                name: "Metadata");

            migrationBuilder.DropTable(
                name: "StorageClass");

            migrationBuilder.DropIndex(
                name: "IX_Repository_StorageClassId",
                table: "Repository");

            migrationBuilder.DropColumn(
                name: "IsPublic",
                table: "Repository");

            migrationBuilder.DropColumn(
                name: "StorageClassId",
                table: "Repository");

            migrationBuilder.AlterColumn<string>(
                name: "RemoteUrl",
                table: "Repository",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(64)",
                oldUnicode: false,
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Repository",
                type: "text",
                unicode: false,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldUnicode: false,
                oldMaxLength: 32);
        }
    }
}
