using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sarcio.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class LinkWorkRequestsToAssets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Link every request to the equipment of the same name before the free-text machine goes.
            migrationBuilder.AddColumn<Guid>(
                name: "AssetId",
                table: "WorkRequests",
                type: "uniqueidentifier",
                nullable: true);

            // Machine names with no equipment of that name become equipment (category Other) with a
            // generated tag, IMP-001 and so on, which can't clash with a tag already used.
            migrationBuilder.Sql("""
                DECLARE @start int = (SELECT COUNT(*) FROM Assets WHERE AssetTag LIKE 'IMP-%');
                INSERT INTO Assets (Id, AssetTag, Name, Category)
                SELECT NEWID(), CONCAT('IMP-', FORMAT(@start + ROW_NUMBER() OVER (ORDER BY m.Name), '000')), m.Name, 'Other'
                FROM (SELECT DISTINCT LTRIM(RTRIM(Machine)) AS Name FROM WorkRequests) AS m
                WHERE NOT EXISTS (SELECT 1 FROM Assets AS a WHERE a.Name = m.Name);
                """);

            // Names aren't unique: prefer equipment in use, then the first tag.
            migrationBuilder.Sql("""
                UPDATE r SET AssetId = (
                    SELECT TOP 1 a.Id FROM Assets AS a
                    WHERE a.Name = LTRIM(RTRIM(r.Machine))
                    ORDER BY CASE WHEN a.RetiredAt IS NULL THEN 0 ELSE 1 END, a.AssetTag)
                FROM WorkRequests AS r;
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "AssetId",
                table: "WorkRequests",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkRequests_AssetId",
                table: "WorkRequests",
                column: "AssetId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkRequests_Assets_AssetId",
                table: "WorkRequests",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.DropColumn(
                name: "Machine",
                table: "WorkRequests");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Put the equipment's name back as the machine. Equipment created by Up stays.
            migrationBuilder.AddColumn<string>(
                name: "Machine",
                table: "WorkRequests",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE r SET Machine = a.Name
                FROM WorkRequests AS r JOIN Assets AS a ON a.Id = r.AssetId;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Machine",
                table: "WorkRequests",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.DropForeignKey(
                name: "FK_WorkRequests_Assets_AssetId",
                table: "WorkRequests");

            migrationBuilder.DropIndex(
                name: "IX_WorkRequests_AssetId",
                table: "WorkRequests");

            migrationBuilder.DropColumn(
                name: "AssetId",
                table: "WorkRequests");
        }
    }
}
