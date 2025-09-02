using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class lessonsDataadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Lessons",
                columns: new[] { "ID", "client", "contact", "department", "project", "segment", "title", "vendor" },
                values: new object[,]
                {
                    { 1, "s", "s", "A", "p1", "s", "The Great Gatsby", "s" },
                    { 2, "f", "fw", "B", "p2", "sf", "The Gatsby", "f" },
                    { 3, "", "", "1925", "F. Scott Fitzgerald", "", "The Great Gatsby", "" },
                    { 4, "", "", "1925", "F. Scott Fitzgerald", "", "", "" },
                    { 5, "", "", "1925", "F. Scott Fitzgerald", "", "The Great Gatsby", "" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "ID",
                keyValue: 5);
        }
    }
}
