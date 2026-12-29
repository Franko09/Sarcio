using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sarcio.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class LinkWorkRequestsToUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Link every request to the users of the same names before the typed names go.
            migrationBuilder.AddColumn<Guid>(
                name: "ReportedById",
                table: "WorkRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AssignedToId",
                table: "WorkRequests",
                type: "uniqueidentifier",
                nullable: true);

            // Names typed with no user of that name become users: technicians if they were ever
            // assigned a request, operators otherwise. Blank names are no one.
            migrationBuilder.Sql("""
                WITH Typed AS (
                    SELECT NULLIF(LTRIM(RTRIM(ReportedBy)), '') AS Name, 0 AS Assigned FROM WorkRequests
                    UNION ALL
                    SELECT NULLIF(LTRIM(RTRIM(AssignedTo)), ''), 1 FROM WorkRequests)
                INSERT INTO Users (Id, Name, Role)
                SELECT NEWID(), t.Name, CASE WHEN MAX(t.Assigned) = 1 THEN 'Technician' ELSE 'Operator' END
                FROM Typed AS t
                WHERE t.Name IS NOT NULL AND NOT EXISTS (SELECT 1 FROM Users AS u WHERE u.Name = t.Name)
                GROUP BY t.Name;
                """);

            // Names aren't unique: prefer an active user, then the same letter case, then the first by id,
            // so it is repeatable.
            migrationBuilder.Sql("""
                UPDATE r SET
                    ReportedById = (
                        SELECT TOP 1 u.Id FROM Users AS u
                        WHERE u.Name = LTRIM(RTRIM(r.ReportedBy))
                        ORDER BY
                            CASE WHEN u.DeactivatedAt IS NULL THEN 0 ELSE 1 END,
                            CASE WHEN u.Name = LTRIM(RTRIM(r.ReportedBy)) COLLATE Latin1_General_CS_AS THEN 0 ELSE 1 END,
                            u.Id),
                    AssignedToId = (
                        SELECT TOP 1 u.Id FROM Users AS u
                        WHERE u.Name = NULLIF(LTRIM(RTRIM(r.AssignedTo)), '')
                        ORDER BY
                            CASE WHEN u.DeactivatedAt IS NULL THEN 0 ELSE 1 END,
                            CASE WHEN u.Name = NULLIF(LTRIM(RTRIM(r.AssignedTo)), '') COLLATE Latin1_General_CS_AS THEN 0 ELSE 1 END,
                            u.Id)
                FROM WorkRequests AS r;
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "ReportedById",
                table: "WorkRequests",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkRequests_AssignedToId",
                table: "WorkRequests",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkRequests_ReportedById",
                table: "WorkRequests",
                column: "ReportedById");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkRequests_Users_AssignedToId",
                table: "WorkRequests",
                column: "AssignedToId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkRequests_Users_ReportedById",
                table: "WorkRequests",
                column: "ReportedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.DropColumn(
                name: "AssignedTo",
                table: "WorkRequests");

            migrationBuilder.DropColumn(
                name: "ReportedBy",
                table: "WorkRequests");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Put the names back from the linked users before the links go. The users stay.
            migrationBuilder.AddColumn<string>(
                name: "ReportedBy",
                table: "WorkRequests",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedTo",
                table: "WorkRequests",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE r SET
                    ReportedBy = (SELECT u.Name FROM Users AS u WHERE u.Id = r.ReportedById),
                    AssignedTo = (SELECT u.Name FROM Users AS u WHERE u.Id = r.AssignedToId)
                FROM WorkRequests AS r;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "ReportedBy",
                table: "WorkRequests",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.DropForeignKey(
                name: "FK_WorkRequests_Users_AssignedToId",
                table: "WorkRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkRequests_Users_ReportedById",
                table: "WorkRequests");

            migrationBuilder.DropIndex(
                name: "IX_WorkRequests_AssignedToId",
                table: "WorkRequests");

            migrationBuilder.DropIndex(
                name: "IX_WorkRequests_ReportedById",
                table: "WorkRequests");

            migrationBuilder.DropColumn(
                name: "AssignedToId",
                table: "WorkRequests");

            migrationBuilder.DropColumn(
                name: "ReportedById",
                table: "WorkRequests");
        }
    }
}
