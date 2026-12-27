using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sarcio.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkRequestCancellation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CancellationReason",
                table: "WorkRequests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CancelledAt",
                table: "WorkRequests",
                type: "datetimeoffset",
                nullable: true);

            // Requests cancelled before reasons were recorded get one, so every cancelled request has both.
            migrationBuilder.Sql(
                """
                UPDATE WorkRequests
                SET CancelledAt = ReportedAt, CancellationReason = N'Cancelled before reasons were recorded.'
                WHERE Status = N'Cancelled' AND CancellationReason IS NULL
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CancellationReason",
                table: "WorkRequests");

            migrationBuilder.DropColumn(
                name: "CancelledAt",
                table: "WorkRequests");
        }
    }
}
