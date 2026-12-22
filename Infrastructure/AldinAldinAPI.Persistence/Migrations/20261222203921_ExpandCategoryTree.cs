using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AldinAldinAPI.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ExpandCategoryTree : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // eski serbest metin mağaza türlerini ana kategori adlarına eşle
            migrationBuilder.Sql("UPDATE \"Stores\" SET \"StoreType\" = 'Giyim' WHERE \"StoreType\" = 'Moda & Giyim';");
            migrationBuilder.Sql("UPDATE \"Stores\" SET \"StoreType\" = 'Çoklu Kategori' WHERE \"StoreType\" IS NULL OR \"StoreType\" NOT IN ('Elektronik','Ev & Yaşam','Giyim','Aksesuar','Çoklu Kategori');");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "DisplayOrder", "ImageUrl", "IsDeleted", "Name", "ParentId", "Slug", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("7a2b1c00-0000-4000-8000-000000000005"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, null, false, "Kozmetik & Kişisel Bakım", null, "kozmetik-kisisel-bakim", null },
                    { new Guid("7a2b1c00-0000-4000-8000-000000000006"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 6, null, false, "Spor & Outdoor", null, "spor-outdoor", null },
                    { new Guid("7a2b1c00-0000-4000-8000-000000000007"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 7, null, false, "Anne & Bebek", null, "anne-bebek", null },
                    { new Guid("7a2b1c00-0000-4000-8000-000000000008"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 8, null, false, "Kitap, Müzik & Hobi", null, "kitap-muzik-hobi", null },
                    { new Guid("7a2b1c00-0000-4000-8000-000000000009"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 9, null, false, "Süpermarket", null, "supermarket", null },
                    { new Guid("7a2b1c00-0000-4000-8000-000000000010"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 10, null, false, "Yapı Market & Bahçe", null, "yapi-market-bahce", null },
                    { new Guid("7a2b1c00-0000-4000-8000-000000000011"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 11, null, false, "Pet Shop", null, "pet-shop", null },
                    { new Guid("7a2b1c01-0001-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, false, "Telefon & Aksesuarları", new Guid("7a2b1c00-0000-4000-8000-000000000001"), "elektronik-telefon-aksesuarlari", null },
                    { new Guid("7a2b1c01-0001-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, false, "Bilgisayar & Tablet", new Guid("7a2b1c00-0000-4000-8000-000000000001"), "elektronik-bilgisayar-tablet", null },
                    { new Guid("7a2b1c01-0001-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, null, false, "Ses Sistemleri & Kulaklık", new Guid("7a2b1c00-0000-4000-8000-000000000001"), "elektronik-ses-sistemleri-kulaklik", null },
                    { new Guid("7a2b1c01-0001-4000-8000-000000000004"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4, null, false, "TV & Görüntü", new Guid("7a2b1c00-0000-4000-8000-000000000001"), "elektronik-tv-goruntu", null },
                    { new Guid("7a2b1c01-0001-4000-8000-000000000005"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, null, false, "Fotoğraf & Kamera", new Guid("7a2b1c00-0000-4000-8000-000000000001"), "elektronik-fotograf-kamera", null },
                    { new Guid("7a2b1c01-0001-4000-8000-000000000006"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 6, null, false, "Akıllı Saat & Giyilebilir", new Guid("7a2b1c00-0000-4000-8000-000000000001"), "elektronik-akilli-saat-giyilebilir", null },
                    { new Guid("7a2b1c01-0001-4000-8000-000000000007"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 7, null, false, "Oyun & Konsol", new Guid("7a2b1c00-0000-4000-8000-000000000001"), "elektronik-oyun-konsol", null },
                    { new Guid("7a2b1c01-0001-4000-8000-000000000008"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 8, null, false, "Küçük Ev Aletleri", new Guid("7a2b1c00-0000-4000-8000-000000000001"), "elektronik-kucuk-ev-aletleri", null },
                    { new Guid("7a2b1c01-0002-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, false, "Mobilya", new Guid("7a2b1c00-0000-4000-8000-000000000002"), "ev-yasam-mobilya", null },
                    { new Guid("7a2b1c01-0002-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, false, "Ev Tekstili", new Guid("7a2b1c00-0000-4000-8000-000000000002"), "ev-yasam-ev-tekstili", null },
                    { new Guid("7a2b1c01-0002-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, null, false, "Mutfak & Sofra", new Guid("7a2b1c00-0000-4000-8000-000000000002"), "ev-yasam-mutfak-sofra", null },
                    { new Guid("7a2b1c01-0002-4000-8000-000000000004"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4, null, false, "Aydınlatma", new Guid("7a2b1c00-0000-4000-8000-000000000002"), "ev-yasam-aydinlatma", null },
                    { new Guid("7a2b1c01-0002-4000-8000-000000000005"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, null, false, "Dekorasyon", new Guid("7a2b1c00-0000-4000-8000-000000000002"), "ev-yasam-dekorasyon", null },
                    { new Guid("7a2b1c01-0002-4000-8000-000000000006"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 6, null, false, "Banyo", new Guid("7a2b1c00-0000-4000-8000-000000000002"), "ev-yasam-banyo", null },
                    { new Guid("7a2b1c01-0002-4000-8000-000000000007"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 7, null, false, "Temizlik & Düzenleme", new Guid("7a2b1c00-0000-4000-8000-000000000002"), "ev-yasam-temizlik-duzenleme", null },
                    { new Guid("7a2b1c01-0003-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, false, "Kadın Giyim", new Guid("7a2b1c00-0000-4000-8000-000000000003"), "giyim-kadin-giyim", null },
                    { new Guid("7a2b1c01-0003-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, false, "Erkek Giyim", new Guid("7a2b1c00-0000-4000-8000-000000000003"), "giyim-erkek-giyim", null },
                    { new Guid("7a2b1c01-0003-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, null, false, "Çocuk Giyim", new Guid("7a2b1c00-0000-4000-8000-000000000003"), "giyim-cocuk-giyim", null },
                    { new Guid("7a2b1c01-0003-4000-8000-000000000004"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4, null, false, "Ayakkabı", new Guid("7a2b1c00-0000-4000-8000-000000000003"), "giyim-ayakkabi", null },
                    { new Guid("7a2b1c01-0003-4000-8000-000000000005"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, null, false, "İç Giyim & Pijama", new Guid("7a2b1c00-0000-4000-8000-000000000003"), "giyim-ic-giyim-pijama", null },
                    { new Guid("7a2b1c01-0003-4000-8000-000000000006"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 6, null, false, "Spor Giyim", new Guid("7a2b1c00-0000-4000-8000-000000000003"), "giyim-spor-giyim", null },
                    { new Guid("7a2b1c01-0004-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, false, "Çanta & Cüzdan", new Guid("7a2b1c00-0000-4000-8000-000000000004"), "aksesuar-canta-cuzdan", null },
                    { new Guid("7a2b1c01-0004-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, false, "Saat", new Guid("7a2b1c00-0000-4000-8000-000000000004"), "aksesuar-saat", null },
                    { new Guid("7a2b1c01-0004-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, null, false, "Takı & Mücevher", new Guid("7a2b1c00-0000-4000-8000-000000000004"), "aksesuar-taki-mucevher", null },
                    { new Guid("7a2b1c01-0004-4000-8000-000000000004"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4, null, false, "Güneş Gözlüğü", new Guid("7a2b1c00-0000-4000-8000-000000000004"), "aksesuar-gunes-gozlugu", null },
                    { new Guid("7a2b1c01-0004-4000-8000-000000000005"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, null, false, "Şapka & Bere", new Guid("7a2b1c00-0000-4000-8000-000000000004"), "aksesuar-sapka-bere", null },
                    { new Guid("7a2b1c01-0004-4000-8000-000000000006"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 6, null, false, "Kemer & Kravat", new Guid("7a2b1c00-0000-4000-8000-000000000004"), "aksesuar-kemer-kravat", null },
                    { new Guid("7a2b1c01-0005-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, false, "Makyaj", new Guid("7a2b1c00-0000-4000-8000-000000000005"), "kozmetik-kisisel-bakim-makyaj", null },
                    { new Guid("7a2b1c01-0005-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, false, "Cilt Bakımı", new Guid("7a2b1c00-0000-4000-8000-000000000005"), "kozmetik-kisisel-bakim-cilt-bakimi", null },
                    { new Guid("7a2b1c01-0005-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, null, false, "Saç Bakımı", new Guid("7a2b1c00-0000-4000-8000-000000000005"), "kozmetik-kisisel-bakim-sac-bakimi", null },
                    { new Guid("7a2b1c01-0005-4000-8000-000000000004"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4, null, false, "Parfüm & Deodorant", new Guid("7a2b1c00-0000-4000-8000-000000000005"), "kozmetik-kisisel-bakim-parfum-deodorant", null },
                    { new Guid("7a2b1c01-0005-4000-8000-000000000005"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, null, false, "Ağız & Diş Bakımı", new Guid("7a2b1c00-0000-4000-8000-000000000005"), "kozmetik-kisisel-bakim-agiz-dis-bakimi", null },
                    { new Guid("7a2b1c01-0005-4000-8000-000000000006"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 6, null, false, "Erkek Bakım", new Guid("7a2b1c00-0000-4000-8000-000000000005"), "kozmetik-kisisel-bakim-erkek-bakim", null },
                    { new Guid("7a2b1c01-0006-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, false, "Fitness & Kondisyon", new Guid("7a2b1c00-0000-4000-8000-000000000006"), "spor-outdoor-fitness-kondisyon", null },
                    { new Guid("7a2b1c01-0006-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, false, "Kamp & Doğa", new Guid("7a2b1c00-0000-4000-8000-000000000006"), "spor-outdoor-kamp-doga", null },
                    { new Guid("7a2b1c01-0006-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, null, false, "Bisiklet & Scooter", new Guid("7a2b1c00-0000-4000-8000-000000000006"), "spor-outdoor-bisiklet-scooter", null },
                    { new Guid("7a2b1c01-0006-4000-8000-000000000004"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4, null, false, "Takım Sporları", new Guid("7a2b1c00-0000-4000-8000-000000000006"), "spor-outdoor-takim-sporlari", null },
                    { new Guid("7a2b1c01-0006-4000-8000-000000000005"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, null, false, "Su Sporları", new Guid("7a2b1c00-0000-4000-8000-000000000006"), "spor-outdoor-su-sporlari", null },
                    { new Guid("7a2b1c01-0007-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, false, "Bebek Bezi & Islak Mendil", new Guid("7a2b1c00-0000-4000-8000-000000000007"), "anne-bebek-bebek-bezi-islak-mendil", null },
                    { new Guid("7a2b1c01-0007-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, false, "Bebek Arabası & Oto Koltuğu", new Guid("7a2b1c00-0000-4000-8000-000000000007"), "anne-bebek-bebek-arabasi-oto-koltugu", null },
                    { new Guid("7a2b1c01-0007-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, null, false, "Emzirme & Beslenme", new Guid("7a2b1c00-0000-4000-8000-000000000007"), "anne-bebek-emzirme-beslenme", null },
                    { new Guid("7a2b1c01-0007-4000-8000-000000000004"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4, null, false, "Bebek Odası", new Guid("7a2b1c00-0000-4000-8000-000000000007"), "anne-bebek-bebek-odasi", null },
                    { new Guid("7a2b1c01-0007-4000-8000-000000000005"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, null, false, "Oyuncak", new Guid("7a2b1c00-0000-4000-8000-000000000007"), "anne-bebek-oyuncak", null },
                    { new Guid("7a2b1c01-0008-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, false, "Kitap", new Guid("7a2b1c00-0000-4000-8000-000000000008"), "kitap-muzik-hobi-kitap", null },
                    { new Guid("7a2b1c01-0008-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, false, "Kırtasiye & Ofis", new Guid("7a2b1c00-0000-4000-8000-000000000008"), "kitap-muzik-hobi-kirtasiye-ofis", null },
                    { new Guid("7a2b1c01-0008-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, null, false, "Müzik Enstrümanları", new Guid("7a2b1c00-0000-4000-8000-000000000008"), "kitap-muzik-hobi-muzik-enstrumanlari", null },
                    { new Guid("7a2b1c01-0008-4000-8000-000000000004"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4, null, false, "Hobi & Sanat", new Guid("7a2b1c00-0000-4000-8000-000000000008"), "kitap-muzik-hobi-hobi-sanat", null },
                    { new Guid("7a2b1c01-0008-4000-8000-000000000005"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, null, false, "Film & Müzik", new Guid("7a2b1c00-0000-4000-8000-000000000008"), "kitap-muzik-hobi-film-muzik", null },
                    { new Guid("7a2b1c01-0009-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, false, "Temel Gıda", new Guid("7a2b1c00-0000-4000-8000-000000000009"), "supermarket-temel-gida", null },
                    { new Guid("7a2b1c01-0009-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, false, "Atıştırmalık", new Guid("7a2b1c00-0000-4000-8000-000000000009"), "supermarket-atistirmalik", null },
                    { new Guid("7a2b1c01-0009-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, null, false, "İçecek", new Guid("7a2b1c00-0000-4000-8000-000000000009"), "supermarket-icecek", null },
                    { new Guid("7a2b1c01-0009-4000-8000-000000000004"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4, null, false, "Kahve & Çay", new Guid("7a2b1c00-0000-4000-8000-000000000009"), "supermarket-kahve-cay", null },
                    { new Guid("7a2b1c01-0009-4000-8000-000000000005"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, null, false, "Deterjan & Temizlik", new Guid("7a2b1c00-0000-4000-8000-000000000009"), "supermarket-deterjan-temizlik", null },
                    { new Guid("7a2b1c01-0010-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, false, "El Aletleri", new Guid("7a2b1c00-0000-4000-8000-000000000010"), "yapi-market-bahce-el-aletleri", null },
                    { new Guid("7a2b1c01-0010-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, false, "Elektrikli Aletler", new Guid("7a2b1c00-0000-4000-8000-000000000010"), "yapi-market-bahce-elektrikli-aletler", null },
                    { new Guid("7a2b1c01-0010-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, null, false, "Bahçe & Balkon", new Guid("7a2b1c00-0000-4000-8000-000000000010"), "yapi-market-bahce-bahce-balkon", null },
                    { new Guid("7a2b1c01-0010-4000-8000-000000000004"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4, null, false, "Hırdavat", new Guid("7a2b1c00-0000-4000-8000-000000000010"), "yapi-market-bahce-hirdavat", null },
                    { new Guid("7a2b1c01-0010-4000-8000-000000000005"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, null, false, "Oto Aksesuar", new Guid("7a2b1c00-0000-4000-8000-000000000010"), "yapi-market-bahce-oto-aksesuar", null },
                    { new Guid("7a2b1c01-0011-4000-8000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, false, "Kedi", new Guid("7a2b1c00-0000-4000-8000-000000000011"), "pet-shop-kedi", null },
                    { new Guid("7a2b1c01-0011-4000-8000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, false, "Köpek", new Guid("7a2b1c00-0000-4000-8000-000000000011"), "pet-shop-kopek", null },
                    { new Guid("7a2b1c01-0011-4000-8000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, null, false, "Kuş & Akvaryum", new Guid("7a2b1c00-0000-4000-8000-000000000011"), "pet-shop-kus-akvaryum", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Categories_Name",
                table: "Categories");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0001-4000-8000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0001-4000-8000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0001-4000-8000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0001-4000-8000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0001-4000-8000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0001-4000-8000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0001-4000-8000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0001-4000-8000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0002-4000-8000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0002-4000-8000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0002-4000-8000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0002-4000-8000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0002-4000-8000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0002-4000-8000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0002-4000-8000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0003-4000-8000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0003-4000-8000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0003-4000-8000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0003-4000-8000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0003-4000-8000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0003-4000-8000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0004-4000-8000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0004-4000-8000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0004-4000-8000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0004-4000-8000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0004-4000-8000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0004-4000-8000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0005-4000-8000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0005-4000-8000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0005-4000-8000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0005-4000-8000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0005-4000-8000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0005-4000-8000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0006-4000-8000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0006-4000-8000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0006-4000-8000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0006-4000-8000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0006-4000-8000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0007-4000-8000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0007-4000-8000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0007-4000-8000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0007-4000-8000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0007-4000-8000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0008-4000-8000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0008-4000-8000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0008-4000-8000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0008-4000-8000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0008-4000-8000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0009-4000-8000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0009-4000-8000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0009-4000-8000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0009-4000-8000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0009-4000-8000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0010-4000-8000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0010-4000-8000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0010-4000-8000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0010-4000-8000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0010-4000-8000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0011-4000-8000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0011-4000-8000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c01-0011-4000-8000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c00-0000-4000-8000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c00-0000-4000-8000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c00-0000-4000-8000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c00-0000-4000-8000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c00-0000-4000-8000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c00-0000-4000-8000-000000000010"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("7a2b1c00-0000-4000-8000-000000000011"));
        }
    }
}
