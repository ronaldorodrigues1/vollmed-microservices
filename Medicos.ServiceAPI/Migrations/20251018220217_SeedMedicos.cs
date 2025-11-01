using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Medicos.ServiceAPI.Migrations
{
    /// <inheritdoc />
    public partial class SeedMedicos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "medicos",
                columns: new[] { "Id", "Crm", "Email", "Especialidade", "Nome", "Telefone" },
                values: new object[,]
                {
                    { 1L, "12345-SP", "jsilva@email.com", 1, "Dr. João Silva", "(11)12345-6781" },
                    { 2L, "54321-SP", "msouza@email.com", 2, "Dra. Maria Souza", "(11)12345-6782" },
                    { 3L, "98765-SP", "psantos@email.com", 3, "Dr. Pedro Santos", "(11)12345-6783" },
                    { 4L, "67890-SP", "alima@email.com", 4, "Dra. Ana Lima", "(11)12345-6784" },
                    { 5L, "12222-SP", "malves@email.com", 5, "Dr. Marco Alves", "(11)12345-6785" },
                    { 6L, "98765-SP", "lsouza@email.com", 6, "Dra. Larissa Souza", "(11)12345-6786" },
                    { 7L, "77765-SP", "promano@email.com", 1, "Dr. Pedro Romano", "(11)12345-6787" },
                    { 8L, "67999-SP", "amclara@email.com", 3, "Dra. Ana Maria Clara", "(11)12345-6788" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "medicos",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "medicos",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "medicos",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "medicos",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "medicos",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.DeleteData(
                table: "medicos",
                keyColumn: "Id",
                keyValue: 6L);

            migrationBuilder.DeleteData(
                table: "medicos",
                keyColumn: "Id",
                keyValue: 7L);

            migrationBuilder.DeleteData(
                table: "medicos",
                keyColumn: "Id",
                keyValue: 8L);
        }
    }
}
