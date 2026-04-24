using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PackMan.Application.Migrations
{
    /// <inheritdoc />
    public partial class ObjectStorageSupportAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "S3AccessKey",
                table: "StorageClass",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "S3BucketName",
                table: "StorageClass",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "S3EndpointUrl",
                table: "StorageClass",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "S3Region",
                table: "StorageClass",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "S3SecretKey",
                table: "StorageClass",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RemoteRequestTimeoutSeconds",
                table: "Repository",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "S3AccessKey",
                table: "StorageClass");

            migrationBuilder.DropColumn(
                name: "S3BucketName",
                table: "StorageClass");

            migrationBuilder.DropColumn(
                name: "S3EndpointUrl",
                table: "StorageClass");

            migrationBuilder.DropColumn(
                name: "S3Region",
                table: "StorageClass");

            migrationBuilder.DropColumn(
                name: "S3SecretKey",
                table: "StorageClass");

            migrationBuilder.DropColumn(
                name: "RemoteRequestTimeoutSeconds",
                table: "Repository");
        }
    }
}
