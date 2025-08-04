using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class Seedingdatafordifficultiesandregions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("07234cbb-e5d5-425f-a42a-1919ec244faa"), "Hard" },
                    { new Guid("aeeff588-0d4c-4343-874e-8941065fa9de"), "Easy" },
                    { new Guid("e24de5ea-eeaa-4f2d-bf2f-cac7d0def75e"), "Medium" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("0d98560b-04ea-4e89-b2a8-1684d58e613c"), "code2", "name2", "uri2" },
                    { new Guid("2c9285e3-78bf-4e9b-8cbf-e36660806491"), "code3", "name3", "uri3" },
                    { new Guid("95878ba5-720d-4c84-be1d-56d6008651ff"), "code1", "name1", "uri1" },
                    { new Guid("d87d890a-6795-409c-8764-ea22982e9d45"), "code4", "name4", "uri4" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("07234cbb-e5d5-425f-a42a-1919ec244faa"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("aeeff588-0d4c-4343-874e-8941065fa9de"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("e24de5ea-eeaa-4f2d-bf2f-cac7d0def75e"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("0d98560b-04ea-4e89-b2a8-1684d58e613c"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("2c9285e3-78bf-4e9b-8cbf-e36660806491"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("95878ba5-720d-4c84-be1d-56d6008651ff"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("d87d890a-6795-409c-8764-ea22982e9d45"));
        }
    }
}
