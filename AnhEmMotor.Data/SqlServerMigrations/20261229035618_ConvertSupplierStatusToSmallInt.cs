using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnhEmMotor.Data.SqlServerMigrations
{
    /// <inheritdoc />
    public partial class ConvertSupplierStatusToSmallInt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Supplier_SupplierStatus_StatusId",
                table: "Supplier");

            migrationBuilder.RenameColumn(
                name: "StatusId",
                table: "Supplier",
                newName: "SupplierStatusKey");

            migrationBuilder.RenameIndex(
                name: "IX_Supplier_StatusId",
                table: "Supplier",
                newName: "IX_Supplier_SupplierStatusKey");

            migrationBuilder.AddColumn<short>(
                name: "Status",
                table: "Supplier",
                type: "smallint",
                nullable: false,
                defaultValue: (short)1);

            migrationBuilder.Sql("""
                UPDATE Supplier
                SET Status = CASE
                    WHEN DeletedAt IS NOT NULL THEN -1
                    WHEN LOWER(ISNULL(SupplierStatusKey, 'active')) = 'inactive' THEN 0
                    ELSE 1
                END;
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_Supplier_SupplierStatus_SupplierStatusKey",
                table: "Supplier",
                column: "SupplierStatusKey",
                principalTable: "SupplierStatus",
                principalColumn: "Key");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Supplier_SupplierStatus_SupplierStatusKey",
                table: "Supplier");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Supplier");

            migrationBuilder.RenameColumn(
                name: "SupplierStatusKey",
                table: "Supplier",
                newName: "StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Supplier_SupplierStatusKey",
                table: "Supplier",
                newName: "IX_Supplier_StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Supplier_SupplierStatus_StatusId",
                table: "Supplier",
                column: "StatusId",
                principalTable: "SupplierStatus",
                principalColumn: "Key");
        }
    }
}
