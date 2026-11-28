using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ReservaConSena : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DepositAmount",
                table: "Reservations",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiresAt",
                table: "Reservations",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "MpPaymentId",
                table: "Reservations",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "Courts",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(float),
                oldType: "REAL");

            migrationBuilder.AddColumn<decimal>(
                name: "DepositPercentage",
                table: "Courts",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "Courts",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DepositPercentage", "Price" },
                values: new object[] { 30m, 40000m });

            migrationBuilder.UpdateData(
                table: "Courts",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DepositPercentage", "Price" },
                values: new object[] { 30m, 45000m });

            migrationBuilder.UpdateData(
                table: "Courts",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DepositPercentage", "Price" },
                values: new object[] { 30m, 60000m });

            migrationBuilder.UpdateData(
                table: "Courts",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DepositPercentage", "Price" },
                values: new object[] { 30m, 60000m });

            migrationBuilder.UpdateData(
                table: "Courts",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "DepositPercentage", "Price" },
                values: new object[] { 30m, 70000m });

            migrationBuilder.UpdateData(
                table: "Courts",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "DepositPercentage", "Price" },
                values: new object[] { 30m, 70000m });

            migrationBuilder.UpdateData(
                table: "Courts",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "DepositPercentage", "Price" },
                values: new object[] { 30m, 83000m });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$LdruSiXBLMyg26G1A2ISROOt.49PvCVUEO7pGXvpeXsyDzoeaXRRa");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "$2a$11$sD8j6Fe3Z.9TJ5P2SqNfZuWKG.8nnqK0TonL9W8DQqsNwdBwjxRs2");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "Password",
                value: "$2a$11$UW5xiB14a1TtUQ/bgUFRbOFNuoFGACPOqmhLqUn73WSDPN3Wfp/Ga");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "Password",
                value: "$2a$11$H6lSiytjfjYGcdIvNW/8w.CoiFkYw12MiqXdkPACSEvAfXhPy.3be");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "Password",
                value: "$2a$11$HxqcsGu.9.Bc.vSWbbwlk.rLKc4bu59QHDGzCUB3UICGH1sqs/9fa");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepositAmount",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "ExpiresAt",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "MpPaymentId",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "DepositPercentage",
                table: "Courts");

            migrationBuilder.AlterColumn<float>(
                name: "Price",
                table: "Courts",
                type: "REAL",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "TEXT");

            migrationBuilder.UpdateData(
                table: "Courts",
                keyColumn: "Id",
                keyValue: 1,
                column: "Price",
                value: 40000f);

            migrationBuilder.UpdateData(
                table: "Courts",
                keyColumn: "Id",
                keyValue: 2,
                column: "Price",
                value: 45000f);

            migrationBuilder.UpdateData(
                table: "Courts",
                keyColumn: "Id",
                keyValue: 3,
                column: "Price",
                value: 60000f);

            migrationBuilder.UpdateData(
                table: "Courts",
                keyColumn: "Id",
                keyValue: 4,
                column: "Price",
                value: 60000f);

            migrationBuilder.UpdateData(
                table: "Courts",
                keyColumn: "Id",
                keyValue: 5,
                column: "Price",
                value: 70000f);

            migrationBuilder.UpdateData(
                table: "Courts",
                keyColumn: "Id",
                keyValue: 6,
                column: "Price",
                value: 70000f);

            migrationBuilder.UpdateData(
                table: "Courts",
                keyColumn: "Id",
                keyValue: 7,
                column: "Price",
                value: 83000f);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$1Dm5IVEO0MfqrjW4XRqbne2yFJ8Gbx6qEW.ldvdlHDEyyTmTRRLRS");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "$2a$11$txDwjcao//qN3bZ.rWonfO36lQxTlTHWa6l3Uvsn/tORGMx8QtLRi");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "Password",
                value: "$2a$11$NYA9lCD9JSOIQ9udtHej/.Dlsh/0t.i7BhnCyTNkj92qldjSDKxKy");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "Password",
                value: "$2a$11$W8sWh0lw8x/cuY0/SrjZtOBWpIy44gFPkjUT6tzLNEM24qWrZ0AW.");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "Password",
                value: "$2a$11$GwAsS4X5x.0sye1k7XKPSuTFT3kuopIUQ1ZENWCpW6jJCXIIwwo5C");
        }
    }
}
