using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MilesCarRental.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarUbicacionAVehiculo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vehiculos_Mercados_MercadoId",
                table: "Vehiculos");

            migrationBuilder.AddColumn<Guid>(
                name: "UbicacionId",
                table: "Vehiculos",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculos_UbicacionId",
                table: "Vehiculos",
                column: "UbicacionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehiculos_Mercados_MercadoId",
                table: "Vehiculos",
                column: "MercadoId",
                principalTable: "Mercados",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehiculos_Ubicaciones_UbicacionId",
                table: "Vehiculos",
                column: "UbicacionId",
                principalTable: "Ubicaciones",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vehiculos_Mercados_MercadoId",
                table: "Vehiculos");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehiculos_Ubicaciones_UbicacionId",
                table: "Vehiculos");

            migrationBuilder.DropIndex(
                name: "IX_Vehiculos_UbicacionId",
                table: "Vehiculos");

            migrationBuilder.DropColumn(
                name: "UbicacionId",
                table: "Vehiculos");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehiculos_Mercados_MercadoId",
                table: "Vehiculos",
                column: "MercadoId",
                principalTable: "Mercados",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
