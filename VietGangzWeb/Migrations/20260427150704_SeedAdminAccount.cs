using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VietGangzWeb.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdminAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Address", "CreatedAt", "Email", "FullName", "IsLocked", "PasswordHash", "PhoneNumber", "RoleId", "UserName" },
                values: new object[] { 1, null, new DateTime(2026, 4, 27, 22, 7, 3, 834, DateTimeKind.Local).AddTicks(6408), "admin@vietgangz.com", "Quản trị viên hệ thống", false, "$2a$11$q9hXh3gZ/oYpW1Z.S6SGeO1KkFp9XjX5uY2f8X7vGzE6bH6yG5j6e", "0987654321", 1, "admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
