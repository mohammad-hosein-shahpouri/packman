using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PackManApplication.Migrations
{
    /// <inheritdoc />
    public partial class ArtifactDefinitionChanged : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Artifact_Component_ComponentId",
                table: "Artifact");

            migrationBuilder.DropTable(
                name: "Component");

            migrationBuilder.DropTable(
                name: "Metadata");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Artifact",
                table: "Artifact");

            migrationBuilder.DropIndex(
                name: "IX_Artifact_Name_Version_Architecture",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "Architecture",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "Bugs",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "Depends",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "DescriptionMd5",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "Essential",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "Filename",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "Homepage",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "InstalledSize",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "MD5Sum",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "Maintainer",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "MultiArch",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "Origin",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "OriginalMaintainer",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "PreDepends",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "Priority",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "Recommends",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "SHA1",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "SHA256",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "SHA512",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "Section",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "Size",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "Suggests",
                table: "Artifact");

            migrationBuilder.DropColumn(
                name: "Task",
                table: "Artifact");

            migrationBuilder.RenameTable(
                name: "Artifact",
                newName: "Artifacts");

            migrationBuilder.RenameColumn(
                name: "Version",
                table: "Artifacts",
                newName: "ContentType");

            migrationBuilder.RenameColumn(
                name: "ComponentId",
                table: "Artifacts",
                newName: "RepositoryId");

            migrationBuilder.RenameIndex(
                name: "IX_Artifact_ComponentId",
                table: "Artifacts",
                newName: "IX_Artifacts_RepositoryId");

            migrationBuilder.AddColumn<string>(
                name: "Etag",
                table: "Artifacts",
                type: "character varying(32)",
                unicode: false,
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastDownload",
                table: "Artifacts",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Path",
                table: "Artifacts",
                type: "character varying(64)",
                unicode: false,
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Artifacts",
                table: "Artifacts",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "ArtifactAttributes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Key = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true),
                    ArtifactId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArtifactAttributes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArtifactAttributes_Artifacts_ArtifactId",
                        column: x => x.ArtifactId,
                        principalTable: "Artifacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Artifacts_Path_RepositoryId",
                table: "Artifacts",
                columns: new[] { "Path", "RepositoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ArtifactAttributes_ArtifactId_Key",
                table: "ArtifactAttributes",
                columns: new[] { "ArtifactId", "Key" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Artifacts_Repository_RepositoryId",
                table: "Artifacts",
                column: "RepositoryId",
                principalTable: "Repository",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Artifacts_Repository_RepositoryId",
                table: "Artifacts");

            migrationBuilder.DropTable(
                name: "ArtifactAttributes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Artifacts",
                table: "Artifacts");

            migrationBuilder.DropIndex(
                name: "IX_Artifacts_Path_RepositoryId",
                table: "Artifacts");

            migrationBuilder.DropColumn(
                name: "Etag",
                table: "Artifacts");

            migrationBuilder.DropColumn(
                name: "LastDownload",
                table: "Artifacts");

            migrationBuilder.DropColumn(
                name: "Path",
                table: "Artifacts");

            migrationBuilder.RenameTable(
                name: "Artifacts",
                newName: "Artifact");

            migrationBuilder.RenameColumn(
                name: "RepositoryId",
                table: "Artifact",
                newName: "ComponentId");

            migrationBuilder.RenameColumn(
                name: "ContentType",
                table: "Artifact",
                newName: "Version");

            migrationBuilder.RenameIndex(
                name: "IX_Artifacts_RepositoryId",
                table: "Artifact",
                newName: "IX_Artifact_ComponentId");

            migrationBuilder.AddColumn<byte>(
                name: "Architecture",
                table: "Artifact",
                type: "smallint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<string>(
                name: "Bugs",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Depends",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionMd5",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Essential",
                table: "Artifact",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Filename",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Homepage",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "InstalledSize",
                table: "Artifact",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MD5Sum",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Maintainer",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "MultiArch",
                table: "Artifact",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Artifact",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Origin",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OriginalMaintainer",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreDepends",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Priority",
                table: "Artifact",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Recommends",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SHA1",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SHA256",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SHA512",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Section",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "Size",
                table: "Artifact",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Suggests",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Task",
                table: "Artifact",
                type: "text",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Artifact",
                table: "Artifact",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Component",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DistributionId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Component", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Component_Distribution_DistributionId",
                        column: x => x.DistributionId,
                        principalTable: "Distribution",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Metadata",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RepositoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Etag = table.Column<string>(type: "character varying(32)", unicode: false, maxLength: 32, nullable: false),
                    LastDownload = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Path = table.Column<string>(type: "character varying(64)", unicode: false, maxLength: 64, nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "IX_Artifact_Name_Version_Architecture",
                table: "Artifact",
                columns: new[] { "Name", "Version", "Architecture" });

            migrationBuilder.CreateIndex(
                name: "IX_Component_DistributionId",
                table: "Component",
                column: "DistributionId");

            migrationBuilder.CreateIndex(
                name: "IX_Component_Name_DistributionId",
                table: "Component",
                columns: new[] { "Name", "DistributionId" });

            migrationBuilder.CreateIndex(
                name: "IX_Metadata_Path_RepositoryId",
                table: "Metadata",
                columns: new[] { "Path", "RepositoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Metadata_RepositoryId",
                table: "Metadata",
                column: "RepositoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Artifact_Component_ComponentId",
                table: "Artifact",
                column: "ComponentId",
                principalTable: "Component",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
