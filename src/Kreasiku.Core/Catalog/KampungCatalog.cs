using Kreasiku.Core.Models;

namespace Kreasiku.Core.Catalog;

public static class KampungCatalog
{
    public static readonly IReadOnlyList<StudioMetadata> Studios =
    [
        new(StudioKind.RumahLukis, "rumah-lukis", "studio.lukis.title", "studio.lukis.sub", "studio.lukis.tip", "studio.lukis.challenge",
            CompanionId.Kiki, "#E55A43", "#FDECE8", 0.14f, 0.72f, "cat.art", "brush"),
        new(StudioKind.StudioWarna, "studio-warna", "studio.warna.title", "studio.warna.sub", "studio.warna.tip", "studio.warna.challenge",
            CompanionId.Kiki, "#F4A226", "#FEF5E4", 0.12f, 0.44f, "cat.art", "palette"),
        new(StudioKind.RumahOrigami, "rumah-origami", "studio.origami.title", "studio.origami.sub", "studio.origami.tip", "studio.origami.challenge",
            CompanionId.Bimo, "#2A82D9", "#E8F3FC", 0.22f, 0.30f, "cat.craft", "origami"),
        new(StudioKind.BengkelKreatif, "bengkel-kreatif", "studio.bengkel.title", "studio.bengkel.sub", "studio.bengkel.tip", "studio.bengkel.challenge",
            CompanionId.Bimo, "#1D9A72", "#E6F6F0", 0.35f, 0.28f, "cat.craft", "recycle"),
        new(StudioKind.SalonBoneka, "salon-boneka", "studio.boneka.title", "studio.boneka.sub", "studio.boneka.tip", "studio.boneka.challenge",
            CompanionId.Naya, "#E85583", "#FCEBF1", 0.52f, 0.62f, "cat.design", "doll"),
        new(StudioKind.PantaiImajinasi, "pantai-imajinasi", "studio.pasir.title", "studio.pasir.sub", "studio.pasir.tip", "studio.pasir.challenge",
            CompanionId.Lala, "#0D9488", "#E6F7F5", 0.79f, 0.56f, "cat.play", "castle"),
        new(StudioKind.StudioClay, "studio-clay", "studio.clay.title", "studio.clay.sub", "studio.clay.tip", "studio.clay.challenge",
            CompanionId.Kiki, "#D97706", "#FDF3E3", 0.42f, 0.75f, "cat.craft", "clay"),
        new(StudioKind.PabrikMainan, "pabrik-mainan", "studio.mainan.title", "studio.mainan.sub", "studio.mainan.tip", "studio.mainan.challenge",
            CompanionId.Bimo, "#2563EB", "#EAEFFC", 0.68f, 0.75f, "cat.craft", "toy"),
        new(StudioKind.RumahImpian, "rumah-impian", "studio.rumah.title", "studio.rumah.sub", "studio.rumah.tip", "studio.rumah.challenge",
            CompanionId.Naya, "#C26D4A", "#FBF0EA", 0.76f, 0.85f, "cat.design", "house"),
        new(StudioKind.TamanPelangi, "taman-pelangi", "studio.taman.title", "studio.taman.sub", "studio.taman.tip", "studio.taman.challenge",
            CompanionId.Lala, "#16A34A", "#E8F7ED", 0.50f, 0.42f, "cat.design", "flower"),
        new(StudioKind.LapanganNusantara, "lapangan-nusantara", "studio.lapangan.title", "studio.lapangan.sub", "studio.lapangan.tip", "studio.lapangan.challenge",
            CompanionId.Jaka, "#DC5338", "#FDECE8", 0.62f, 0.45f, "cat.culture", "kite"),
        new(StudioKind.SanggarBudaya, "sanggar-budaya", "studio.budaya.title", "studio.budaya.sub", "studio.budaya.tip", "studio.budaya.challenge",
            CompanionId.Naya, "#9A5B25", "#F8EFE6", 0.31f, 0.52f, "cat.culture", "batik"),
        new(StudioKind.RumahMusik, "rumah-musik", "studio.musik.title", "studio.musik.sub", "studio.musik.tip", "studio.musik.challenge",
            CompanionId.Jaka, "#0284C7", "#E6F4FC", 0.45f, 0.32f, "cat.culture", "music"),
        new(StudioKind.DapurKreatif, "dapur-kreatif", "studio.dapur.title", "studio.dapur.sub", "studio.dapur.tip", "studio.dapur.challenge",
            CompanionId.Lala, "#EA580C", "#FEF0E6", 0.27f, 0.82f, "cat.design", "chef"),
        new(StudioKind.GaleriKarya, "galeri-karya", "studio.galeri.title", "studio.galeri.sub", "studio.galeri.tip", "studio.galeri.challenge",
            CompanionId.Kiki, "#0F766E", "#E6F4F2", 0.57f, 0.83f, "cat.play", "gallery")
    ];

    public static readonly StudioMetadata HubWorld = new(
        StudioKind.KampungPelangi, "kampung-pelangi", "studio.kampung.title", "studio.kampung.sub", "studio.kampung.tip", "studio.kampung.challenge",
        CompanionId.Kiki, "#E55A43", "#FDFBF5", 0.5f, 0.5f, "cat.play", "map");

    public static readonly StudioMetadata PlaygroundStudio = new(
        StudioKind.CreativePlayground, "creative-playground", "studio.playground.title", "studio.playground.sub", "studio.playground.tip", "studio.playground.challenge",
        CompanionId.Bimo, "#1D9A72", "#E6F6F0", 0.5f, 0.5f, "cat.play", "spark");

    public static readonly StudioMetadata CreditsStudio = new(
        StudioKind.CreditsParade, "credits-parade", "studio.credits.title", "studio.credits.sub", "studio.credits.tip", "studio.credits.challenge",
        CompanionId.Jaka, "#F4A226", "#FEF5E4", 0.5f, 0.5f, "cat.play", "star");

    public static StudioMetadata GetStudio(StudioKind kind) => kind switch
    {
        StudioKind.KampungPelangi => HubWorld,
        StudioKind.CreativePlayground => PlaygroundStudio,
        StudioKind.CreditsParade => CreditsStudio,
        _ => Studios.FirstOrDefault(s => s.Kind == kind) ?? HubWorld
    };

    public static readonly IReadOnlyList<CompanionProfile> Companions =
    [
        new(CompanionId.Kiki, "Kiki", "kiki", "#E55A43", "companion.kiki.role", "companion.kiki.greet", ["fact.1", "fact.5"]),
        new(CompanionId.Bimo, "Bimo", "bimo", "#1D9A72", "companion.bimo.role", "companion.bimo.greet", ["fact.4"]),
        new(CompanionId.Naya, "Naya", "naya", "#E85583", "companion.naya.role", "companion.naya.greet", ["fact.1"]),
        new(CompanionId.Lala, "Lala", "lala", "#16A34A", "companion.lala.role", "companion.lala.greet", ["fact.5", "fact.4"]),
        new(CompanionId.Jaka, "Jaka", "jaka", "#2A82D9", "companion.jaka.role", "companion.jaka.greet", ["fact.2", "fact.3"])
    ];

    public static CompanionProfile GetCompanion(CompanionId id) =>
        Companions.First(c => c.Id == id);

    public static readonly IReadOnlyList<AchievementDefinition> Achievements =
    [
        new("pelukis", "ach.pelukis", "ach.pelukis.d", "#E55A43", StudioKind.RumahLukis),
        new("warna", "ach.warna", "ach.warna.d", "#F4A226", StudioKind.StudioWarna),
        new("origami", "ach.origami", "ach.origami.d", "#2A82D9", StudioKind.RumahOrigami),
        new("daur", "ach.daur", "ach.daur.d", "#1D9A72", StudioKind.BengkelKreatif),
        new("desainer", "ach.desainer", "ach.desainer.d", "#E85583", StudioKind.SalonBoneka),
        new("pasir", "ach.pasir", "ach.pasir.d", "#0D9488", StudioKind.PantaiImajinasi),
        new("clay", "ach.clay", "ach.clay.d", "#D97706", StudioKind.StudioClay),
        new("nusantara", "ach.nusantara", "ach.nusantara.d", "#DC5338", StudioKind.LapanganNusantara),
        new("budaya", "ach.budaya", "ach.budaya.d", "#9A5B25", StudioKind.SanggarBudaya),
        new("dekorator", "ach.dekorator", "ach.dekorator.d", "#16A34A", StudioKind.RumahImpian)
    ];

    // Harmonious Nusantara Storybook Palette (Saturation calibrated, warm espresso neutrals, zero harsh pure black)
    public static readonly string[] NusantaraPalette =
    [
        "#E55A43", // Terracotta Genteng
        "#F4A226", // Mangga Emas
        "#F7D154", // Kunyit Cerah
        "#1D9A72", // Pandan Emerald
        "#3BB5A1", // Laut Bali
        "#2A82D9", // Langit Nusantara
        "#6875D9", // Anggrek Lembayung
        "#E85583", // Kembang Sepatu
        "#F3A6B8", // Pink Pastel
        "#9A5B25", // Sogan Batik
        "#D4A373", // Pasir Pantai
        "#2B211A", // Tinta Espresso
        "#FDFBF5"  // Kertas Krim
    ];
}
