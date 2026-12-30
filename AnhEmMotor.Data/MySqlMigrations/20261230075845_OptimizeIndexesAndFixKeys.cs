using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnhEmMotor.Data.MySqlMigrations
{
    /// <inheritdoc />
    public partial class OptimizeIndexesAndFixKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductTechnology_ProductId",
                table: "ProductTechnology");

            migrationBuilder.DropIndex(
                name: "IX_InventoryLedger_ProductVariantId",
                table: "InventoryLedger");

            migrationBuilder.AlterColumn<string>(
                name: "VinNumber",
                table: "Vehicle",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "LicensePlate",
                table: "Vehicle",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "ServiceBooking",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "UrlSlug",
                table: "ProductVariant",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "SKU",
                table: "ProductVariant",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopPayment_DeletedAt_CreatedAt",
                table: "WorkshopPayment",
                columns: new[] { "DeletedAt", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_WarrantyClaim_DeletedAt_CreatedAt",
                table: "WarrantyClaim",
                columns: new[] { "DeletedAt", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_WarrantyClaim_DeletedAt_Status",
                table: "WarrantyClaim",
                columns: new[] { "DeletedAt", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_DeletedAt_PurchaseDate",
                table: "Vehicle",
                columns: new[] { "DeletedAt", "PurchaseDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_LicensePlate",
                table: "Vehicle",
                column: "LicensePlate");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_VinNumber",
                table: "Vehicle",
                column: "VinNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceBooking_DeletedAt_Status_CreatedAt",
                table: "ServiceBooking",
                columns: new[] { "DeletedAt", "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ServiceBooking_DeletedAt_Status_ScheduledDate",
                table: "ServiceBooking",
                columns: new[] { "DeletedAt", "Status", "ScheduledDate" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariant_SKU",
                table: "ProductVariant",
                column: "SKU");

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariant_UrlSlug",
                table: "ProductVariant",
                column: "UrlSlug");

            migrationBuilder.CreateIndex(
                name: "IX_ProductTechnology_ProductId_TechnologyId",
                table: "ProductTechnology",
                columns: new[] { "ProductId", "TechnologyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Output_DeletedAt_CreatedAt",
                table: "Output",
                columns: new[] { "DeletedAt", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHistory_DeletedAt_CreatedAt_TotalCost",
                table: "MaintenanceHistory",
                columns: new[] { "DeletedAt", "CreatedAt", "TotalCost" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryLedger_ProductVariantId_ProductVariantColorId_Id",
                table: "InventoryLedger",
                columns: new[] { "ProductVariantId", "ProductVariantColorId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryLedger_TransactionDate_Id",
                table: "InventoryLedger",
                columns: new[] { "TransactionDate", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerFeedback_DeletedAt_CreatedAt",
                table: "CustomerFeedback",
                columns: new[] { "DeletedAt", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WorkshopPayment_DeletedAt_CreatedAt",
                table: "WorkshopPayment");

            migrationBuilder.DropIndex(
                name: "IX_WarrantyClaim_DeletedAt_CreatedAt",
                table: "WarrantyClaim");

            migrationBuilder.DropIndex(
                name: "IX_WarrantyClaim_DeletedAt_Status",
                table: "WarrantyClaim");

            migrationBuilder.DropIndex(
                name: "IX_Vehicle_DeletedAt_PurchaseDate",
                table: "Vehicle");

            migrationBuilder.DropIndex(
                name: "IX_Vehicle_LicensePlate",
                table: "Vehicle");

            migrationBuilder.DropIndex(
                name: "IX_Vehicle_VinNumber",
                table: "Vehicle");

            migrationBuilder.DropIndex(
                name: "IX_ServiceBooking_DeletedAt_Status_CreatedAt",
                table: "ServiceBooking");

            migrationBuilder.DropIndex(
                name: "IX_ServiceBooking_DeletedAt_Status_ScheduledDate",
                table: "ServiceBooking");

            migrationBuilder.DropIndex(
                name: "IX_ProductVariant_SKU",
                table: "ProductVariant");

            migrationBuilder.DropIndex(
                name: "IX_ProductVariant_UrlSlug",
                table: "ProductVariant");

            migrationBuilder.DropIndex(
                name: "IX_ProductTechnology_ProductId_TechnologyId",
                table: "ProductTechnology");

            migrationBuilder.DropIndex(
                name: "IX_Output_DeletedAt_CreatedAt",
                table: "Output");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceHistory_DeletedAt_CreatedAt_TotalCost",
                table: "MaintenanceHistory");

            migrationBuilder.DropIndex(
                name: "IX_InventoryLedger_ProductVariantId_ProductVariantColorId_Id",
                table: "InventoryLedger");

            migrationBuilder.DropIndex(
                name: "IX_InventoryLedger_TransactionDate_Id",
                table: "InventoryLedger");

            migrationBuilder.DropIndex(
                name: "IX_CustomerFeedback_DeletedAt_CreatedAt",
                table: "CustomerFeedback");

            migrationBuilder.AlterColumn<string>(
                name: "VinNumber",
                table: "Vehicle",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "LicensePlate",
                table: "Vehicle",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "ServiceBooking",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "UrlSlug",
                table: "ProductVariant",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "SKU",
                table: "ProductVariant",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_ProductTechnology_ProductId",
                table: "ProductTechnology",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryLedger_ProductVariantId",
                table: "InventoryLedger",
                column: "ProductVariantId");
        }
    }
}
