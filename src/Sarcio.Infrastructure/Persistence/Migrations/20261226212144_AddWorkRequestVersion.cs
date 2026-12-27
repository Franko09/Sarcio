using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sarcio.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkRequestVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Version",
                table: "WorkRequests",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Version",
                table: "WorkRequests");
        }
    }
}
