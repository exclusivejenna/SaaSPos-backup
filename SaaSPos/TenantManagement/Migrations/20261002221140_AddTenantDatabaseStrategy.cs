using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantDatabaseStrategy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tenants_Identifier",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "DatabaseMode",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "Identifier",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "OrderConnectionString",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "ProductConnectionString",
                table: "Tenants");

            migrationBuilder.RenameColumn(
                name: "Plan",
                table: "Tenants",
                newName: "DatabaseStrategy");

            migrationBuilder.AddColumn<string>(
                name: "ConnectionStringSecretName",
                table: "Tenants",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tenants_Name",
                table: "Tenants",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tenants_Name",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "ConnectionStringSecretName",
                table: "Tenants");

            migrationBuilder.RenameColumn(
                name: "DatabaseStrategy",
                table: "Tenants",
                newName: "Plan");

            migrationBuilder.AddColumn<string>(
                name: "DatabaseMode",
                table: "Tenants",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Identifier",
                table: "Tenants",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OrderConnectionString",
                table: "Tenants",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductConnectionString",
                table: "Tenants",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tenants_Identifier",
                table: "Tenants",
                column: "Identifier",
                unique: true);
        }
    }
}
