using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EasyLab.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), null, "Patients.Create" },
                    { new Guid("00000000-0000-0000-0000-000000000002"), null, "Patients.Read" },
                    { new Guid("00000000-0000-0000-0000-000000000003"), null, "Patients.Update" },
                    { new Guid("00000000-0000-0000-0000-000000000004"), null, "Patients.Delete" },
                    { new Guid("00000000-0000-0000-0000-000000000005"), null, "Tests.Create" },
                    { new Guid("00000000-0000-0000-0000-000000000006"), null, "Tests.Read" },
                    { new Guid("00000000-0000-0000-0000-000000000007"), null, "Tests.Update" },
                    { new Guid("00000000-0000-0000-0000-000000000008"), null, "Tests.Delete" },
                    { new Guid("00000000-0000-0000-0000-000000000009"), null, "Orders.Create" },
                    { new Guid("00000000-0000-0000-0000-000000000010"), null, "Orders.Read" },
                    { new Guid("00000000-0000-0000-0000-000000000011"), null, "Orders.Update" },
                    { new Guid("00000000-0000-0000-0000-000000000012"), null, "Orders.Delete" },
                    { new Guid("00000000-0000-0000-0000-000000000013"), null, "OrderLines.Create" },
                    { new Guid("00000000-0000-0000-0000-000000000014"), null, "OrderLines.Read" },
                    { new Guid("00000000-0000-0000-0000-000000000015"), null, "OrderLines.Update" },
                    { new Guid("00000000-0000-0000-0000-000000000016"), null, "OrderLines.Delete" },
                    { new Guid("00000000-0000-0000-0000-000000000017"), null, "Invoices.Create" },
                    { new Guid("00000000-0000-0000-0000-000000000018"), null, "Invoices.Read" },
                    { new Guid("00000000-0000-0000-0000-000000000019"), null, "Invoices.Update" },
                    { new Guid("00000000-0000-0000-0000-000000000020"), null, "Invoices.Delete" },
                    { new Guid("00000000-0000-0000-0000-000000000021"), null, "Inventory.Create" },
                    { new Guid("00000000-0000-0000-0000-000000000022"), null, "Inventory.Read" },
                    { new Guid("00000000-0000-0000-0000-000000000023"), null, "Inventory.Update" },
                    { new Guid("00000000-0000-0000-0000-000000000024"), null, "Inventory.Delete" },
                    { new Guid("00000000-0000-0000-0000-000000000025"), null, "ReferenceRanges.Create" },
                    { new Guid("00000000-0000-0000-0000-000000000026"), null, "ReferenceRanges.Read" },
                    { new Guid("00000000-0000-0000-0000-000000000027"), null, "ReferenceRanges.Update" },
                    { new Guid("00000000-0000-0000-0000-000000000028"), null, "ReferenceRanges.Delete" },
                    { new Guid("00000000-0000-0000-0000-000000000029"), null, "Users.Create" },
                    { new Guid("00000000-0000-0000-0000-000000000030"), null, "Users.Read" },
                    { new Guid("00000000-0000-0000-0000-000000000031"), null, "Users.Update" },
                    { new Guid("00000000-0000-0000-0000-000000000032"), null, "Users.Delete" },
                    { new Guid("00000000-0000-0000-0000-000000000033"), null, "Permissions.Create" },
                    { new Guid("00000000-0000-0000-0000-000000000034"), null, "Permissions.Read" },
                    { new Guid("00000000-0000-0000-0000-000000000035"), null, "Permissions.Update" },
                    { new Guid("00000000-0000-0000-0000-000000000036"), null, "Permissions.Delete" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000011"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000012"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000013"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000014"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000015"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000016"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000017"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000018"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000019"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000020"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000021"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000022"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000023"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000024"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000025"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000026"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000027"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000028"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000029"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000030"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000031"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000032"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000033"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000034"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000035"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000036"));
        }
    }
}
