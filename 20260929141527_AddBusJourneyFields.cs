using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BusAttendanceSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddBusJourneyFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "StopName",
                table: "BusStops",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            // Latitude already exists in the database.
            // Add it only if it does not exist.
            migrationBuilder.Sql(@"
                IF COL_LENGTH(N'dbo.BusStops', N'Latitude') IS NULL
                BEGIN
                    ALTER TABLE [BusStops]
                    ADD [Latitude] float NULL;
                END
            ");

            // Longitude already exists in the database.
            // Add it only if it does not exist.
            migrationBuilder.Sql(@"
                IF COL_LENGTH(N'dbo.BusStops', N'Longitude') IS NULL
                BEGIN
                    ALTER TABLE [BusStops]
                    ADD [Longitude] float NULL;
                END
            ");

            // Radius already exists in the database.
            // Add it only if it does not exist.
            migrationBuilder.Sql(@"
                IF COL_LENGTH(N'dbo.BusStops', N'Radius') IS NULL
                BEGIN
                    ALTER TABLE [BusStops]
                    ADD [Radius] float NULL;
                END
            ");

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "BoardingTime",
                table: "Attendances",
                type: "time",
                nullable: true,
                oldClrType: typeof(TimeSpan),
                oldType: "time");

            migrationBuilder.AlterColumn<string>(
                name: "BoardingPoint",
                table: "Attendances",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AttendanceStatus",
                table: "Attendances",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            // BusStudentAssignments table already exists in the database.
            // Its Primary Key and Foreign Keys also already exist.
            // Therefore, we do NOT create the table again.

            // Create only the indexes if they do not already exist.

            migrationBuilder.Sql(@"
                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = N'IX_BusStudentAssignments_BusId'
                      AND object_id = OBJECT_ID(N'dbo.BusStudentAssignments')
                )
                BEGIN
                    CREATE INDEX [IX_BusStudentAssignments_BusId]
                    ON [BusStudentAssignments] ([BusId]);
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = N'IX_BusStudentAssignments_BusStopId'
                      AND object_id = OBJECT_ID(N'dbo.BusStudentAssignments')
                )
                BEGIN
                    CREATE INDEX [IX_BusStudentAssignments_BusStopId]
                    ON [BusStudentAssignments] ([BusStopId]);
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = N'IX_BusStudentAssignments_StudentId'
                      AND object_id = OBJECT_ID(N'dbo.BusStudentAssignments')
                )
                BEGIN
                    CREATE INDEX [IX_BusStudentAssignments_StudentId]
                    ON [BusStudentAssignments] ([StudentId]);
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Do not drop BusStudentAssignments.
            // The table already existed before this migration.

            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = N'IX_BusStudentAssignments_BusId'
                      AND object_id = OBJECT_ID(N'dbo.BusStudentAssignments')
                )
                BEGIN
                    DROP INDEX [IX_BusStudentAssignments_BusId]
                    ON [BusStudentAssignments];
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = N'IX_BusStudentAssignments_BusStopId'
                      AND object_id = OBJECT_ID(N'dbo.BusStudentAssignments')
                )
                BEGIN
                    DROP INDEX [IX_BusStudentAssignments_BusStopId]
                    ON [BusStudentAssignments];
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = N'IX_BusStudentAssignments_StudentId'
                      AND object_id = OBJECT_ID(N'dbo.BusStudentAssignments')
                )
                BEGIN
                    DROP INDEX [IX_BusStudentAssignments_StudentId]
                    ON [BusStudentAssignments];
                END
            ");

            // Do NOT drop Latitude, Longitude, or Radius here.
            // These columns existed in the database before this migration.

            migrationBuilder.AlterColumn<string>(
                name: "StopName",
                table: "BusStops",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "BoardingTime",
                table: "Attendances",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0),
                oldClrType: typeof(TimeSpan),
                oldType: "time",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BoardingPoint",
                table: "Attendances",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AttendanceStatus",
                table: "Attendances",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}