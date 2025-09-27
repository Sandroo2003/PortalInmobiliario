using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PortalInmobiliario.Data.Migrations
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
                    { 1, true, 2, "Lima", "DEP001", "Av. Larco 123", 2, "dep1.jpg", 80.0, 350000m, 0, "Departamento moderno en Miraflores" },
                    { 2, true, 2, "Ica", "CAS002", "Jr. San Martín 456", 3, "casa1.jpg", 120.0, 280000m, 1, "Casa familiar en Ica" },
                    { 3, true, 1, "Lima", "OFI003", "Calle Los Laureles 789", 0, "ofi1.jpg", 60.0, 150000m, 2, "Oficina en San Isidro" },
                    { 4, true, 1, "Ica", "LOC004", "Av. Principal 321", 0, "local1.jpg", 100.0, 200000m, 3, "Local comercial en Chincha" }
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

            migrationBuilder.DeleteData(
                table: "Inmuebles",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
