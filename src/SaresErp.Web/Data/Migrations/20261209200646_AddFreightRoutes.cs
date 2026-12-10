using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaresErp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFreightRoutes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FreightRoutes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                    TripType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    CargoType = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    LoadLocation = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    UnloadLocation = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    ReturnLocation = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Itinerary = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    DistanceOutKm = table.Column<decimal>(type: "numeric", nullable: false),
                    DistanceReturnKm = table.Column<decimal>(type: "numeric", nullable: false),
                    FreightPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    InternalDriverBonus = table.Column<decimal>(type: "numeric", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FreightRoutes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FreightRoutes_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FreightRoutes_CompanyId_CustomerId_IsActive",
                table: "FreightRoutes",
                columns: new[] { "CompanyId", "CustomerId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_FreightRoutes_CustomerId",
                table: "FreightRoutes",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FreightRoutes");
        }
    }
}
