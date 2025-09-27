using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InmoPortal.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedInmuebles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Inmuebles",
                columns: new[] { "Id", "Activo", "Banos", "Ciudad", "Codigo", "Direccion", "Dormitorios", "Imagen", "MetrosCuadrados", "Precio", "Tipo", "Titulo" },
                values: new object[,]
                {
                    { 1, true, 2, "Lima", "DEP001", "Av. Principal 123", 3, null, 85, 120000m, "Departamento", "Departamento moderno" },
                    { 2, true, 3, "Cusco", "CAS001", "Jr. Los Olivos 45", 4, null, 140, 250000m, "Casa", "Casa familiar" },
                    { 3, true, 2, "Arequipa", "OFI001", "Calle Comercio 99", 0, null, 70, 180000m, "Oficina", "Oficina ejecutiva" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Inmuebles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Inmuebles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Inmuebles",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
