using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sarcio.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRoles : Migration
    {
        // The four starting roles, with the ids SeededRoles gives the sample users. Written out here, not read
        // from code, because a migration must never change once it has run somewhere.
        private const string AdministratorId = "7d1f4e2a-1c3b-4a5e-9f00-000000000001";
        private const string SupervisorId = "7d1f4e2a-1c3b-4a5e-9f00-000000000002";
        private const string TechnicianId = "7d1f4e2a-1c3b-4a5e-9f00-000000000003";
        private const string OperatorId = "7d1f4e2a-1c3b-4a5e-9f00-000000000004";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsAdministrator = table.Column<bool>(type: "bit", nullable: false),
                    Version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    Permissions = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            // What each role could do before roles became data. The Administrator role's permissions aren't
            // stored: it always has every one, including permissions added later.
            migrationBuilder.Sql($"""
                INSERT INTO Roles (Id, Name, Description, IsAdministrator, Permissions) VALUES
                ('{AdministratorId}', N'Administrator', N'Manages everything, including roles and who can sign in.', 1, N'[]'),
                ('{SupervisorId}', N'Supervisor', N'Plans the repairs and manages the equipment and the people.', 0,
                 N'["ViewRequests","ReportRequests","EditRequests","AssignRequests","CancelRequests","ViewEquipment","ManageEquipment","ViewUsers","ManageUsers"]'),
                ('{TechnicianId}', N'Technician', N'Maintenance staff who do the repairs.', 0,
                 N'["ViewRequests","ReportRequests","EditRequests","TakeRepairs","ViewEquipment","ViewUsers"]'),
                ('{OperatorId}', N'Operator', N'Shop floor staff who report broken equipment.', 0,
                 N'["ViewRequests","ReportRequests","ViewEquipment","ViewUsers"]');
                """);

            // Each user keeps their role: the old text column is matched to the new role of the same name.
            migrationBuilder.AddColumn<Guid>(
                name: "RoleId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.Sql($"""
                UPDATE Users SET RoleId = CASE Role
                    WHEN 'Administrator' THEN '{AdministratorId}'
                    WHEN 'Supervisor' THEN '{SupervisorId}'
                    WHEN 'Technician' THEN '{TechnicianId}'
                    ELSE '{OperatorId}' END;
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "RoleId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Users");

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Roles_RoleId",
                table: "Users",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Roles_RoleId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_RoleId",
                table: "Users");

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Users",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Operator");

            // Back to the four fixed roles: a role added since becomes Operator.
            migrationBuilder.Sql($"""
                UPDATE Users SET Role = CASE RoleId
                    WHEN '{AdministratorId}' THEN 'Administrator'
                    WHEN '{SupervisorId}' THEN 'Supervisor'
                    WHEN '{TechnicianId}' THEN 'Technician'
                    ELSE 'Operator' END;
                """);

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
