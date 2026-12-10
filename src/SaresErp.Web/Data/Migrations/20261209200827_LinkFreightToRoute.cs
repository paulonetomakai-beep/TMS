using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaresErp.Data.Migrations
{
    /// <inheritdoc />
    public partial class LinkFreightToRoute : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DriverBonus",
                table: "Freights",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "FreightRouteId",
                table: "Freights",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Freights_FreightRouteId",
                table: "Freights",
                column: "FreightRouteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Freights_FreightRoutes_FreightRouteId",
                table: "Freights",
                column: "FreightRouteId",
                principalTable: "FreightRoutes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Freights_FreightRoutes_FreightRouteId",
                table: "Freights");

            migrationBuilder.DropIndex(
                name: "IX_Freights_FreightRouteId",
                table: "Freights");

            migrationBuilder.DropColumn(
                name: "DriverBonus",
                table: "Freights");

            migrationBuilder.DropColumn(
                name: "FreightRouteId",
                table: "Freights");
        }
    }
}
