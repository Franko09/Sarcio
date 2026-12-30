using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sarcio.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSignInSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SignInSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MfaRequirement = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    MfaRoleIds = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SignInSettings", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "SignInSettings",
                columns: new[] { "Id", "MfaRequirement", "MfaRoleIds" },
                values: new object[] { new Guid("5e771265-0000-4000-8000-000000000001"), "Nobody", "[]" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SignInSettings");
        }
    }
}
