using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CancelacionYOcultar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CancelledAt",
                table: "Reservations",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HiddenByClient",
                table: "Reservations",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RefundReviewRequired",
                table: "Reservations",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$8BgsRyGad5oYJDxf5nwb7OLzDrHPZlWU/XjQGz305phjAWshrlzua");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "$2a$11$i9DkHylpjksLEVzGWdpvauQfAEcSXwt.ITy/6JNVXDBCgrEGQ6F4W");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "Password",
                value: "$2a$11$eqj4bfb77OV1tcQARtoB7O68WiIgNPWIjZ5AsqcZWz3/R9VdaPkTm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "Password",
                value: "$2a$11$TFUzNpxpI6WgsFKDRY0AmOlFvbfWfb/lWQZpliYDI10vL6/Gq7DnS");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "Password",
                value: "$2a$11$CJ578cJHUT0UMtgF2grHy.YCw0T5nyW3JmUxmILpPhFQf8nwxjGTK");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CancelledAt",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "HiddenByClient",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "RefundReviewRequired",
                table: "Reservations");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$QqvFp8wewkOzwSk2D6Dp/ubbhrhx.hfApNXHqsOWDQe/K0J.DP48K");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "$2a$11$ZFG.9Ec7IqbWnXCynO5ckeCJEGkZsz5IfuL7jzegVk9c.htTjrNkO");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "Password",
                value: "$2a$11$tUx2ZczrjIcBrJAIM6rXcuhMFutl22fymwApPA9Kxw7Iprqy8C1UW");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "Password",
                value: "$2a$11$YNX7fJDm/7F5YvZH7H/lHuCYk3kCEoL3XULAdaQpG9slbr9FKrhfW");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "Password",
                value: "$2a$11$lpq/Mq3hTm4YOq.jdj7dp.3Txa5ohLYJ1gRZFRB2B2E0z4ew0Voqy");
        }
    }
}
