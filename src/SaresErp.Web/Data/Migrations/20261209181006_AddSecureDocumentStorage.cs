using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaresErp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSecureDocumentStorage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AccountingPosted",
                table: "WorkOrders",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AccountingPosted",
                table: "FuelRecords",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "SizeBytes",
                table: "ErpDocuments",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "UploadedFileName",
                table: "ErpDocuments",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountingPosted",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "AccountingPosted",
                table: "FuelRecords");

            migrationBuilder.DropColumn(
                name: "SizeBytes",
                table: "ErpDocuments");

            migrationBuilder.DropColumn(
                name: "UploadedFileName",
                table: "ErpDocuments");
        }
    }
}
