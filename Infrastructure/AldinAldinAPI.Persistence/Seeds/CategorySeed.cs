// Kategori ağacı: ana kategoriler mağaza türüdür, ürünler alt kategorilere eklenir.
// Sabit Id/tarih -> seed her migration'da yeniden üretilmez.
using AldinAldinAPI.Domain.Entities;

namespace AldinAldinAPI.Persistence.Seeds;

public static class CategorySeed
{
    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static readonly Category[] All =
    [
        C("7a2b1c00-0000-4000-8000-000000000001", "Elektronik", "elektronik", 1, null),
        C("7a2b1c01-0001-4000-8000-000000000001", "Telefon & Aksesuarları", "elektronik-telefon-aksesuarlari", 1, "7a2b1c00-0000-4000-8000-000000000001"),
        C("7a2b1c01-0001-4000-8000-000000000002", "Bilgisayar & Tablet", "elektronik-bilgisayar-tablet", 2, "7a2b1c00-0000-4000-8000-000000000001"),
        C("7a2b1c01-0001-4000-8000-000000000003", "Ses Sistemleri & Kulaklık", "elektronik-ses-sistemleri-kulaklik", 3, "7a2b1c00-0000-4000-8000-000000000001"),
        C("7a2b1c01-0001-4000-8000-000000000004", "TV & Görüntü", "elektronik-tv-goruntu", 4, "7a2b1c00-0000-4000-8000-000000000001"),
        C("7a2b1c01-0001-4000-8000-000000000005", "Fotoğraf & Kamera", "elektronik-fotograf-kamera", 5, "7a2b1c00-0000-4000-8000-000000000001"),
        C("7a2b1c01-0001-4000-8000-000000000006", "Akıllı Saat & Giyilebilir", "elektronik-akilli-saat-giyilebilir", 6, "7a2b1c00-0000-4000-8000-000000000001"),
        C("7a2b1c01-0001-4000-8000-000000000007", "Oyun & Konsol", "elektronik-oyun-konsol", 7, "7a2b1c00-0000-4000-8000-000000000001"),
        C("7a2b1c01-0001-4000-8000-000000000008", "Küçük Ev Aletleri", "elektronik-kucuk-ev-aletleri", 8, "7a2b1c00-0000-4000-8000-000000000001"),
        C("7a2b1c00-0000-4000-8000-000000000002", "Ev & Yaşam", "ev-yasam", 2, null),
        C("7a2b1c01-0002-4000-8000-000000000001", "Mobilya", "ev-yasam-mobilya", 1, "7a2b1c00-0000-4000-8000-000000000002"),
        C("7a2b1c01-0002-4000-8000-000000000002", "Ev Tekstili", "ev-yasam-ev-tekstili", 2, "7a2b1c00-0000-4000-8000-000000000002"),
        C("7a2b1c01-0002-4000-8000-000000000003", "Mutfak & Sofra", "ev-yasam-mutfak-sofra", 3, "7a2b1c00-0000-4000-8000-000000000002"),
        C("7a2b1c01-0002-4000-8000-000000000004", "Aydınlatma", "ev-yasam-aydinlatma", 4, "7a2b1c00-0000-4000-8000-000000000002"),
        C("7a2b1c01-0002-4000-8000-000000000005", "Dekorasyon", "ev-yasam-dekorasyon", 5, "7a2b1c00-0000-4000-8000-000000000002"),
        C("7a2b1c01-0002-4000-8000-000000000006", "Banyo", "ev-yasam-banyo", 6, "7a2b1c00-0000-4000-8000-000000000002"),
        C("7a2b1c01-0002-4000-8000-000000000007", "Temizlik & Düzenleme", "ev-yasam-temizlik-duzenleme", 7, "7a2b1c00-0000-4000-8000-000000000002"),
        C("7a2b1c00-0000-4000-8000-000000000003", "Giyim", "giyim", 3, null),
        C("7a2b1c01-0003-4000-8000-000000000001", "Kadın Giyim", "giyim-kadin-giyim", 1, "7a2b1c00-0000-4000-8000-000000000003"),
        C("7a2b1c01-0003-4000-8000-000000000002", "Erkek Giyim", "giyim-erkek-giyim", 2, "7a2b1c00-0000-4000-8000-000000000003"),
        C("7a2b1c01-0003-4000-8000-000000000003", "Çocuk Giyim", "giyim-cocuk-giyim", 3, "7a2b1c00-0000-4000-8000-000000000003"),
        C("7a2b1c01-0003-4000-8000-000000000004", "Ayakkabı", "giyim-ayakkabi", 4, "7a2b1c00-0000-4000-8000-000000000003"),
        C("7a2b1c01-0003-4000-8000-000000000005", "İç Giyim & Pijama", "giyim-ic-giyim-pijama", 5, "7a2b1c00-0000-4000-8000-000000000003"),
        C("7a2b1c01-0003-4000-8000-000000000006", "Spor Giyim", "giyim-spor-giyim", 6, "7a2b1c00-0000-4000-8000-000000000003"),
        C("7a2b1c00-0000-4000-8000-000000000004", "Aksesuar", "aksesuar", 4, null),
        C("7a2b1c01-0004-4000-8000-000000000001", "Çanta & Cüzdan", "aksesuar-canta-cuzdan", 1, "7a2b1c00-0000-4000-8000-000000000004"),
        C("7a2b1c01-0004-4000-8000-000000000002", "Saat", "aksesuar-saat", 2, "7a2b1c00-0000-4000-8000-000000000004"),
        C("7a2b1c01-0004-4000-8000-000000000003", "Takı & Mücevher", "aksesuar-taki-mucevher", 3, "7a2b1c00-0000-4000-8000-000000000004"),
        C("7a2b1c01-0004-4000-8000-000000000004", "Güneş Gözlüğü", "aksesuar-gunes-gozlugu", 4, "7a2b1c00-0000-4000-8000-000000000004"),
        C("7a2b1c01-0004-4000-8000-000000000005", "Şapka & Bere", "aksesuar-sapka-bere", 5, "7a2b1c00-0000-4000-8000-000000000004"),
        C("7a2b1c01-0004-4000-8000-000000000006", "Kemer & Kravat", "aksesuar-kemer-kravat", 6, "7a2b1c00-0000-4000-8000-000000000004"),
        C("7a2b1c00-0000-4000-8000-000000000005", "Kozmetik & Kişisel Bakım", "kozmetik-kisisel-bakim", 5, null),
        C("7a2b1c01-0005-4000-8000-000000000001", "Makyaj", "kozmetik-kisisel-bakim-makyaj", 1, "7a2b1c00-0000-4000-8000-000000000005"),
        C("7a2b1c01-0005-4000-8000-000000000002", "Cilt Bakımı", "kozmetik-kisisel-bakim-cilt-bakimi", 2, "7a2b1c00-0000-4000-8000-000000000005"),
        C("7a2b1c01-0005-4000-8000-000000000003", "Saç Bakımı", "kozmetik-kisisel-bakim-sac-bakimi", 3, "7a2b1c00-0000-4000-8000-000000000005"),
        C("7a2b1c01-0005-4000-8000-000000000004", "Parfüm & Deodorant", "kozmetik-kisisel-bakim-parfum-deodorant", 4, "7a2b1c00-0000-4000-8000-000000000005"),
        C("7a2b1c01-0005-4000-8000-000000000005", "Ağız & Diş Bakımı", "kozmetik-kisisel-bakim-agiz-dis-bakimi", 5, "7a2b1c00-0000-4000-8000-000000000005"),
        C("7a2b1c01-0005-4000-8000-000000000006", "Erkek Bakım", "kozmetik-kisisel-bakim-erkek-bakim", 6, "7a2b1c00-0000-4000-8000-000000000005"),
        C("7a2b1c00-0000-4000-8000-000000000006", "Spor & Outdoor", "spor-outdoor", 6, null),
        C("7a2b1c01-0006-4000-8000-000000000001", "Fitness & Kondisyon", "spor-outdoor-fitness-kondisyon", 1, "7a2b1c00-0000-4000-8000-000000000006"),
        C("7a2b1c01-0006-4000-8000-000000000002", "Kamp & Doğa", "spor-outdoor-kamp-doga", 2, "7a2b1c00-0000-4000-8000-000000000006"),
        C("7a2b1c01-0006-4000-8000-000000000003", "Bisiklet & Scooter", "spor-outdoor-bisiklet-scooter", 3, "7a2b1c00-0000-4000-8000-000000000006"),
        C("7a2b1c01-0006-4000-8000-000000000004", "Takım Sporları", "spor-outdoor-takim-sporlari", 4, "7a2b1c00-0000-4000-8000-000000000006"),
        C("7a2b1c01-0006-4000-8000-000000000005", "Su Sporları", "spor-outdoor-su-sporlari", 5, "7a2b1c00-0000-4000-8000-000000000006"),
        C("7a2b1c00-0000-4000-8000-000000000007", "Anne & Bebek", "anne-bebek", 7, null),
        C("7a2b1c01-0007-4000-8000-000000000001", "Bebek Bezi & Islak Mendil", "anne-bebek-bebek-bezi-islak-mendil", 1, "7a2b1c00-0000-4000-8000-000000000007"),
        C("7a2b1c01-0007-4000-8000-000000000002", "Bebek Arabası & Oto Koltuğu", "anne-bebek-bebek-arabasi-oto-koltugu", 2, "7a2b1c00-0000-4000-8000-000000000007"),
        C("7a2b1c01-0007-4000-8000-000000000003", "Emzirme & Beslenme", "anne-bebek-emzirme-beslenme", 3, "7a2b1c00-0000-4000-8000-000000000007"),
        C("7a2b1c01-0007-4000-8000-000000000004", "Bebek Odası", "anne-bebek-bebek-odasi", 4, "7a2b1c00-0000-4000-8000-000000000007"),
        C("7a2b1c01-0007-4000-8000-000000000005", "Oyuncak", "anne-bebek-oyuncak", 5, "7a2b1c00-0000-4000-8000-000000000007"),
        C("7a2b1c00-0000-4000-8000-000000000008", "Kitap, Müzik & Hobi", "kitap-muzik-hobi", 8, null),
        C("7a2b1c01-0008-4000-8000-000000000001", "Kitap", "kitap-muzik-hobi-kitap", 1, "7a2b1c00-0000-4000-8000-000000000008"),
        C("7a2b1c01-0008-4000-8000-000000000002", "Kırtasiye & Ofis", "kitap-muzik-hobi-kirtasiye-ofis", 2, "7a2b1c00-0000-4000-8000-000000000008"),
        C("7a2b1c01-0008-4000-8000-000000000003", "Müzik Enstrümanları", "kitap-muzik-hobi-muzik-enstrumanlari", 3, "7a2b1c00-0000-4000-8000-000000000008"),
        C("7a2b1c01-0008-4000-8000-000000000004", "Hobi & Sanat", "kitap-muzik-hobi-hobi-sanat", 4, "7a2b1c00-0000-4000-8000-000000000008"),
        C("7a2b1c01-0008-4000-8000-000000000005", "Film & Müzik", "kitap-muzik-hobi-film-muzik", 5, "7a2b1c00-0000-4000-8000-000000000008"),
        C("7a2b1c00-0000-4000-8000-000000000009", "Süpermarket", "supermarket", 9, null),
        C("7a2b1c01-0009-4000-8000-000000000001", "Temel Gıda", "supermarket-temel-gida", 1, "7a2b1c00-0000-4000-8000-000000000009"),
        C("7a2b1c01-0009-4000-8000-000000000002", "Atıştırmalık", "supermarket-atistirmalik", 2, "7a2b1c00-0000-4000-8000-000000000009"),
        C("7a2b1c01-0009-4000-8000-000000000003", "İçecek", "supermarket-icecek", 3, "7a2b1c00-0000-4000-8000-000000000009"),
        C("7a2b1c01-0009-4000-8000-000000000004", "Kahve & Çay", "supermarket-kahve-cay", 4, "7a2b1c00-0000-4000-8000-000000000009"),
        C("7a2b1c01-0009-4000-8000-000000000005", "Deterjan & Temizlik", "supermarket-deterjan-temizlik", 5, "7a2b1c00-0000-4000-8000-000000000009"),
        C("7a2b1c00-0000-4000-8000-000000000010", "Yapı Market & Bahçe", "yapi-market-bahce", 10, null),
        C("7a2b1c01-0010-4000-8000-000000000001", "El Aletleri", "yapi-market-bahce-el-aletleri", 1, "7a2b1c00-0000-4000-8000-000000000010"),
        C("7a2b1c01-0010-4000-8000-000000000002", "Elektrikli Aletler", "yapi-market-bahce-elektrikli-aletler", 2, "7a2b1c00-0000-4000-8000-000000000010"),
        C("7a2b1c01-0010-4000-8000-000000000003", "Bahçe & Balkon", "yapi-market-bahce-bahce-balkon", 3, "7a2b1c00-0000-4000-8000-000000000010"),
        C("7a2b1c01-0010-4000-8000-000000000004", "Hırdavat", "yapi-market-bahce-hirdavat", 4, "7a2b1c00-0000-4000-8000-000000000010"),
        C("7a2b1c01-0010-4000-8000-000000000005", "Oto Aksesuar", "yapi-market-bahce-oto-aksesuar", 5, "7a2b1c00-0000-4000-8000-000000000010"),
        C("7a2b1c00-0000-4000-8000-000000000011", "Pet Shop", "pet-shop", 11, null),
        C("7a2b1c01-0011-4000-8000-000000000001", "Kedi", "pet-shop-kedi", 1, "7a2b1c00-0000-4000-8000-000000000011"),
        C("7a2b1c01-0011-4000-8000-000000000002", "Köpek", "pet-shop-kopek", 2, "7a2b1c00-0000-4000-8000-000000000011"),
        C("7a2b1c01-0011-4000-8000-000000000003", "Kuş & Akvaryum", "pet-shop-kus-akvaryum", 3, "7a2b1c00-0000-4000-8000-000000000011"),
    ];

    private static Category C(string id, string name, string slug, int order, string? parentId) => new()
    {
        Id = Guid.Parse(id), Name = name, Slug = slug, DisplayOrder = order, CreatedAt = SeedDate,
        ParentId = parentId is null ? null : Guid.Parse(parentId),
    };
}
