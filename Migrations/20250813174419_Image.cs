using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AccountSoftware.Migrations
{
    public partial class Image : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Password" },
                values: new object[] { new DateTime(2025, 8, 13, 23, 44, 18, 823, DateTimeKind.Local).AddTicks(1741), "$2a$11$eRSEfqGwX4mKfkvyxn2JZey1BC3HFANk94/BWeayXXjfZ8cpRitdy" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Products");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Password" },
                values: new object[] { new DateTime(2025, 8, 1, 22, 34, 21, 529, DateTimeKind.Local).AddTicks(7720), "$2a$11$zmvdvZtpjenfy7mNveQOLeLnzFt0YjVya5BPGH//wlfgzzBqXTcXW" });
        }
    }
}
