using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ST10050442_PROG6212_PART_1.Migrations
{
    /// <inheritdoc />
    public partial class SecondMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "6410610b-b19d-4a58-807a-bb0f94178c49", null, "AcademicManager", "ACADEMIC MANAGER" },
                    { "dc0b5f2b-5016-42d4-adbc-9f75fa2de3a4", null, "Lecturer", "LECTURER" },
                    { "e145616d-34e6-465f-b9a6-892d8dcdc1ca", null, "ProgramCoordinator", "PROGRAM COORDINATOR" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6410610b-b19d-4a58-807a-bb0f94178c49");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "dc0b5f2b-5016-42d4-adbc-9f75fa2de3a4");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "e145616d-34e6-465f-b9a6-892d8dcdc1ca");
        }
    }
}
