using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ResolucionDevolucion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "RefundGranted",
                table: "Reservations",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RefundResolvedAt",
                table: "Reservations",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$HdjCSIrrM4Rz3MsrxlKR0u/K9levX/IMe/eRW/HfrL5ZZpQtQ9bii");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "$2a$11$zbXQEKq51jAeTdG25qI8oe2UD/qyACMVxtD8Bb5NlsZL1jn3GR5TC");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "Password",
                value: "$2a$11$dS1M0rAjTYmkYHJMuv0r1O7Bw0pIUlG9Hvu7zjXdzjCULcdGCU.3K");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "Password",
                value: "$2a$11$MPgvuswvXEmfpwO/CWUkdugovrHJ9oSosb5L5AaCl/ZEJ3FD7y9li");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "Password",
                value: "$2a$11$ApxZCO/IgzicEN8h2kWE1uoaechTcNwE7Y5atiAtF8lpA7nohNsT.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RefundGranted",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "RefundResolvedAt",
                table: "Reservations");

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
    }
}
