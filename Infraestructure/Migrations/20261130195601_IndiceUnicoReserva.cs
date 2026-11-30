using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IndiceUnicoReserva : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reservations_CourtId",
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

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CourtId_Date_Time",
                table: "Reservations",
                columns: new[] { "CourtId", "Date", "Time" },
                unique: true,
                filter: "\"Status\" IN (0, 1)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reservations_CourtId_Date_Time",
                table: "Reservations");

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

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CourtId",
                table: "Reservations",
                column: "CourtId");
        }
    }
}
