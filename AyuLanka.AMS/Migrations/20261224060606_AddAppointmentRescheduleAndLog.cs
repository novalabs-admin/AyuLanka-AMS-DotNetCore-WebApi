using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AyuLanka.AMS.Migrations
{
    /// <inheritdoc />
    public partial class AddAppointmentRescheduleAndLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppointmentSchedules_AppointmentSchedules_ParentAppointmentScheduleId",
                table: "AppointmentSchedules");

            migrationBuilder.AddColumn<int>(
                name: "RescheduledFromAppointmentScheduleId",
                table: "AppointmentSchedules",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AppointmentContactReasons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentContactReasons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppointmentLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppointmentScheduleId = table.Column<int>(type: "int", nullable: false),
                    ActionType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ContactReasonId = table.Column<int>(type: "int", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RelatedAppointmentScheduleId = table.Column<int>(type: "int", nullable: true),
                    RelatedTokenNo = table.Column<int>(type: "int", nullable: true),
                    RelatedScheduleDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PerformedBy = table.Column<int>(type: "int", nullable: false),
                    PerformedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppointmentLogs_AppointmentContactReasons_ContactReasonId",
                        column: x => x.ContactReasonId,
                        principalTable: "AppointmentContactReasons",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AppointmentLogs_AppointmentSchedules_AppointmentScheduleId",
                        column: x => x.AppointmentScheduleId,
                        principalTable: "AppointmentSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AppointmentLogs_Employees_PerformedBy",
                        column: x => x.PerformedBy,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentSchedules_RescheduledFromAppointmentScheduleId",
                table: "AppointmentSchedules",
                column: "RescheduledFromAppointmentScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentLogs_AppointmentScheduleId",
                table: "AppointmentLogs",
                column: "AppointmentScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentLogs_ContactReasonId",
                table: "AppointmentLogs",
                column: "ContactReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentLogs_PerformedBy",
                table: "AppointmentLogs",
                column: "PerformedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_AppointmentSchedules_AppointmentSchedules_ParentAppointmentScheduleId",
                table: "AppointmentSchedules",
                column: "ParentAppointmentScheduleId",
                principalTable: "AppointmentSchedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AppointmentSchedules_AppointmentSchedules_RescheduledFromAppointmentScheduleId",
                table: "AppointmentSchedules",
                column: "RescheduledFromAppointmentScheduleId",
                principalTable: "AppointmentSchedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.InsertData(
                table: "AppointmentContactReasons",
                columns: new[] { "Name", "IsActive" },
                values: new object[,]
                {
                    { "Confirmed - Will Attend", true },
                    { "No Answer", true },
                    { "Will Call & Inform Later", true },
                    { "Unable to Attend - Rescheduled", true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppointmentSchedules_AppointmentSchedules_ParentAppointmentScheduleId",
                table: "AppointmentSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_AppointmentSchedules_AppointmentSchedules_RescheduledFromAppointmentScheduleId",
                table: "AppointmentSchedules");

            migrationBuilder.DropTable(
                name: "AppointmentLogs");

            migrationBuilder.DropTable(
                name: "AppointmentContactReasons");

            migrationBuilder.DropIndex(
                name: "IX_AppointmentSchedules_RescheduledFromAppointmentScheduleId",
                table: "AppointmentSchedules");

            migrationBuilder.DropColumn(
                name: "RescheduledFromAppointmentScheduleId",
                table: "AppointmentSchedules");

            migrationBuilder.AddForeignKey(
                name: "FK_AppointmentSchedules_AppointmentSchedules_ParentAppointmentScheduleId",
                table: "AppointmentSchedules",
                column: "ParentAppointmentScheduleId",
                principalTable: "AppointmentSchedules",
                principalColumn: "Id");
        }
    }
}
