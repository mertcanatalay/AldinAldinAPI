using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AldinAldinAPI.Persistence.Migrations
{
    /// <summary>
    /// Satıcı bazında gönderim: her siparişte mağaza başına bir Shipment (kendi durumu, kargo firması, takip no).
    /// Veri taşıma: mevcut her sipariş için içindeki her mağazaya, siparişin mevcut durum ve kargo bilgisini taşıyan
    /// bir gönderim açılır ve kalemler bağlanır. Orders.CargoCompany/TrackingNo ancak bundan sonra silinir.
    /// </summary>
    public partial class OrderShipments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Shipments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    StoreId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CargoCompany = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    TrackingNo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ShippedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeliveredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shipments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Shipments_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Shipments_Stores_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Stores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            // mevcut siparişler: (sipariş, mağaza) başına bir gönderim; durum ve kargo bilgisi siparişten
            migrationBuilder.Sql("""
                INSERT INTO "Shipments" ("Id", "OrderId", "StoreId", "Status", "CargoCompany", "TrackingNo",
                                         "ShippedAt", "DeliveredAt", "CreatedAt", "UpdatedAt", "IsDeleted")
                SELECT gen_random_uuid(), o."Id", x."StoreId", o."Status", o."CargoCompany", o."TrackingNo",
                       CASE WHEN o."Status" IN (2, 3) THEN COALESCE(o."UpdatedAt", o."CreatedAt") END,  -- 2 Kargoda, 3 Teslim Edildi
                       o."DeliveredAt", o."CreatedAt", o."UpdatedAt", false
                FROM "Orders" o
                JOIN (SELECT DISTINCT "OrderId", "StoreId" FROM "OrderItems") x ON x."OrderId" = o."Id";
                """);

            migrationBuilder.AddColumn<Guid>(name: "ShipmentId", table: "OrderItems", type: "uuid", nullable: true);
            migrationBuilder.Sql("""
                UPDATE "OrderItems" i SET "ShipmentId" = s."Id"
                FROM "Shipments" s WHERE s."OrderId" = i."OrderId" AND s."StoreId" = i."StoreId";
                """);
            migrationBuilder.AlterColumn<Guid>(
                name: "ShipmentId", table: "OrderItems", type: "uuid", nullable: false,
                oldClrType: typeof(Guid), oldType: "uuid", oldNullable: true);

            // eski takip olayları sipariş geneli olarak kalır (ShipmentId null)
            migrationBuilder.AddColumn<Guid>(name: "ShipmentId", table: "TrackingEvents", type: "uuid", nullable: true);

            migrationBuilder.DropColumn(name: "CargoCompany", table: "Orders");
            migrationBuilder.DropColumn(name: "TrackingNo", table: "Orders");

            migrationBuilder.CreateIndex(name: "IX_TrackingEvents_ShipmentId", table: "TrackingEvents", column: "ShipmentId");
            migrationBuilder.CreateIndex(name: "IX_OrderItems_ShipmentId", table: "OrderItems", column: "ShipmentId");
            migrationBuilder.CreateIndex(
                name: "IX_Shipments_OrderId_StoreId", table: "Shipments", columns: new[] { "OrderId", "StoreId" }, unique: true);
            migrationBuilder.CreateIndex(
                name: "IX_Shipments_StoreId_Status", table: "Shipments", columns: new[] { "StoreId", "Status" });

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Shipments_ShipmentId",
                table: "OrderItems",
                column: "ShipmentId",
                principalTable: "Shipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddForeignKey(
                name: "FK_TrackingEvents_Shipments_ShipmentId",
                table: "TrackingEvents",
                column: "ShipmentId",
                principalTable: "Shipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <summary>Geri alma: kargo bilgisi siparişe ilk gönderimden geri yazılır (çok satıcılı siparişte diğerleri kaybolur).</summary>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(name: "CargoCompany", table: "Orders", type: "character varying(50)", maxLength: 50, nullable: true);
            migrationBuilder.AddColumn<string>(name: "TrackingNo", table: "Orders", type: "character varying(50)", maxLength: 50, nullable: true);
            migrationBuilder.Sql("""
                UPDATE "Orders" o SET "CargoCompany" = s."CargoCompany", "TrackingNo" = s."TrackingNo"
                FROM "Shipments" s
                WHERE s."Id" = (SELECT x."Id" FROM "Shipments" x WHERE x."OrderId" = o."Id" AND x."TrackingNo" IS NOT NULL
                                ORDER BY x."ShippedAt" LIMIT 1);
                """);

            migrationBuilder.DropForeignKey(name: "FK_OrderItems_Shipments_ShipmentId", table: "OrderItems");
            migrationBuilder.DropForeignKey(name: "FK_TrackingEvents_Shipments_ShipmentId", table: "TrackingEvents");
            migrationBuilder.DropIndex(name: "IX_TrackingEvents_ShipmentId", table: "TrackingEvents");
            migrationBuilder.DropIndex(name: "IX_OrderItems_ShipmentId", table: "OrderItems");
            migrationBuilder.DropColumn(name: "ShipmentId", table: "TrackingEvents");
            migrationBuilder.DropColumn(name: "ShipmentId", table: "OrderItems");
            migrationBuilder.DropTable(name: "Shipments");
        }
    }
}
