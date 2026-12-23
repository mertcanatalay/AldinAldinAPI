using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AldinAldinAPI.Persistence.Migrations
{
    /// <summary>
    /// Ürün = katalog kaydı, Listing = satıcı teklifi (fiyat/stok/SKU/durum/kargo) ayrımı.
    /// Veri taşıma: her mevcut ürün için ürünle AYNI Id'ye sahip bir teklif açılır; böylece Redis'teki eski sepet
    /// satırları ve mevcut sipariş kalemleri (ListingId = ProductId) geçerli kalır. Sütunlar ancak veri taşındıktan sonra silinir.
    /// </summary>
    public partial class ProductListings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1) teklif tablosu
            migrationBuilder.CreateTable(
                name: "Listings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    StoreId = table.Column<Guid>(type: "uuid", nullable: false),
                    Sku = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    OldPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    Stock = table.Column<int>(type: "integer", nullable: false),
                    CriticalStockLevel = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    FreeShipping = table.Column<bool>(type: "boolean", nullable: false),
                    ShipsToday = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Listings", x => x.Id);
                    table.CheckConstraint("CK_Listing_Stock", "\"Stock\" >= 0");
                    table.ForeignKey(
                        name: "FK_Listings_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Listings_Stores_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Stores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            // 2) her ürünün satış bilgileri -> ürünle aynı Id'li teklif (silinmiş ürünler de: eski siparişler onlara bağlı)
            migrationBuilder.Sql("""
                INSERT INTO "Listings" ("Id", "ProductId", "StoreId", "Sku", "Price", "OldPrice", "Stock", "CriticalStockLevel",
                                        "Status", "FreeShipping", "ShipsToday", "CreatedAt", "UpdatedAt", "IsDeleted")
                SELECT "Id", "Id", "StoreId", "Sku", "Price", "OldPrice", "Stock", "CriticalStockLevel",
                       "Status", "FreeShipping", "ShipsToday", "CreatedAt", "UpdatedAt", "IsDeleted"
                FROM "Products";
                """);

            // 3) sipariş kalemleri tekliflerine bağlanır
            migrationBuilder.AddColumn<Guid>(
                name: "ListingId",
                table: "OrderItems",
                type: "uuid",
                nullable: true);
            migrationBuilder.Sql("""UPDATE "OrderItems" SET "ListingId" = "ProductId";""");
            migrationBuilder.AlterColumn<Guid>(
                name: "ListingId",
                table: "OrderItems",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            // 4) artık teklifte duran sütunlar üründen kaldırılır; ürünün mağazası = katalog sahibi
            migrationBuilder.DropForeignKey(name: "FK_Products_Stores_StoreId", table: "Products");
            migrationBuilder.DropIndex(name: "IX_Products_Sku", table: "Products");
            migrationBuilder.DropIndex(name: "IX_Products_Status", table: "Products");
            migrationBuilder.DropCheckConstraint(name: "CK_Product_Stock", table: "Products");
            migrationBuilder.DropColumn(name: "CriticalStockLevel", table: "Products");
            migrationBuilder.DropColumn(name: "FreeShipping", table: "Products");
            migrationBuilder.DropColumn(name: "OldPrice", table: "Products");
            migrationBuilder.DropColumn(name: "Price", table: "Products");
            migrationBuilder.DropColumn(name: "ShipsToday", table: "Products");
            migrationBuilder.DropColumn(name: "Sku", table: "Products");
            migrationBuilder.DropColumn(name: "Status", table: "Products");
            migrationBuilder.DropColumn(name: "Stock", table: "Products");

            migrationBuilder.RenameColumn(name: "StoreId", table: "Products", newName: "OwnerStoreId");
            migrationBuilder.RenameIndex(name: "IX_Products_StoreId", table: "Products", newName: "IX_Products_OwnerStoreId");

            migrationBuilder.AddColumn<string>(
                name: "Barcode",
                table: "Products",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            // 5) indeksler ve ilişkiler
            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true,
                filter: "\"Barcode\" IS NOT NULL AND \"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ListingId",
                table: "OrderItems",
                column: "ListingId");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_ProductId_StoreId",
                table: "Listings",
                columns: new[] { "ProductId", "StoreId" },
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_Status",
                table: "Listings",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_StoreId_Sku",
                table: "Listings",
                columns: new[] { "StoreId", "Sku" },
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Listings_ListingId",
                table: "OrderItems",
                column: "ListingId",
                principalTable: "Listings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Stores_OwnerStoreId",
                table: "Products",
                column: "OwnerStoreId",
                principalTable: "Stores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <summary>
        /// Geri alma: satış bilgileri ürüne geri yazılır (katalog sahibinin teklifinden).
        /// Not: aynı ürünü satan DİĞER mağazaların teklifleri geri alınamaz, kaybolur.
        /// </summary>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_OrderItems_Listings_ListingId", table: "OrderItems");
            migrationBuilder.DropForeignKey(name: "FK_Products_Stores_OwnerStoreId", table: "Products");
            migrationBuilder.DropIndex(name: "IX_Products_Barcode", table: "Products");
            migrationBuilder.DropIndex(name: "IX_OrderItems_ListingId", table: "OrderItems");
            migrationBuilder.DropColumn(name: "Barcode", table: "Products");
            migrationBuilder.DropColumn(name: "ListingId", table: "OrderItems");

            migrationBuilder.RenameColumn(name: "OwnerStoreId", table: "Products", newName: "StoreId");
            migrationBuilder.RenameIndex(name: "IX_Products_OwnerStoreId", table: "Products", newName: "IX_Products_StoreId");

            migrationBuilder.AddColumn<int>(name: "CriticalStockLevel", table: "Products", type: "integer", nullable: false, defaultValue: 0);
            migrationBuilder.AddColumn<bool>(name: "FreeShipping", table: "Products", type: "boolean", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<decimal>(name: "OldPrice", table: "Products", type: "numeric(18,2)", precision: 18, scale: 2, nullable: true);
            migrationBuilder.AddColumn<decimal>(name: "Price", table: "Products", type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m);
            migrationBuilder.AddColumn<bool>(name: "ShipsToday", table: "Products", type: "boolean", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<string>(name: "Sku", table: "Products", type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "");
            migrationBuilder.AddColumn<int>(name: "Status", table: "Products", type: "integer", nullable: false, defaultValue: 0);
            migrationBuilder.AddColumn<int>(name: "Stock", table: "Products", type: "integer", nullable: false, defaultValue: 0);

            migrationBuilder.Sql("""
                UPDATE "Products" p SET
                    "Sku" = l."Sku", "Price" = l."Price", "OldPrice" = l."OldPrice", "Stock" = l."Stock",
                    "CriticalStockLevel" = l."CriticalStockLevel", "Status" = l."Status",
                    "FreeShipping" = l."FreeShipping", "ShipsToday" = l."ShipsToday"
                FROM "Listings" l
                WHERE l."Id" = (SELECT x."Id" FROM "Listings" x WHERE x."ProductId" = p."Id"
                                ORDER BY (x."StoreId" = p."StoreId") DESC, x."IsDeleted", x."CreatedAt" LIMIT 1);
                -- teklifi olmayan ürünlerde SKU benzersiz olsun
                UPDATE "Products" SET "Sku" = 'P-' || left(replace("Id"::text, '-', ''), 20) WHERE "Sku" = '';
                """);

            migrationBuilder.DropTable(name: "Listings");

            migrationBuilder.CreateIndex(name: "IX_Products_Sku", table: "Products", column: "Sku", unique: true);
            migrationBuilder.CreateIndex(name: "IX_Products_Status", table: "Products", column: "Status");
            migrationBuilder.AddCheckConstraint(name: "CK_Product_Stock", table: "Products", sql: "\"Stock\" >= 0");
            migrationBuilder.AddForeignKey(
                name: "FK_Products_Stores_StoreId",
                table: "Products",
                column: "StoreId",
                principalTable: "Stores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
