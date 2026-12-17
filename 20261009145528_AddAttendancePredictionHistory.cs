
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BusAttendanceSystem.Migrations
{
    public partial class AddAttendancePredictionHistory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AttendancePredictionHistories",
                columns: table => new
                {
                    Id = table.Column<int>(
                        type: "int",
                        nullable: false)
                        .Annotation(
                            "SqlServer:Identity",
                            "1, 1"),

                    StudentId = table.Column<int>(
                        type: "int",
                        nullable: false),

                    AttendancePercentage = table.Column<double>(
                        type: "float",
                        nullable: false),

                    Prediction = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false),

                    TotalAttendanceRecords = table.Column<int>(
                        type: "int",
                        nullable: false),

                    PresentDays = table.Column<int>(
                        type: "int",
                        nullable: false),

                    PredictedAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_AttendancePredictionHistories",
                        x => x.Id);

                    table.ForeignKey(
                        name: "FK_AttendancePredictionHistories_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AttendancePredictionHistories_StudentId",
                table: "AttendancePredictionHistories",
                column: "StudentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AttendancePredictionHistories");
        }
    }
}
