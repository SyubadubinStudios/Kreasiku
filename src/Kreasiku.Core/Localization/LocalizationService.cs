using Kreasiku.Core.Models;

namespace Kreasiku.Core.Localization;

public sealed class LocalizationService
{
    private AppLanguage _language = AppLanguage.Indonesian;

    public AppLanguage CurrentLanguage
    {
        get => _language;
        set
        {
            if (_language == value) return;
            _language = value;
            LanguageChanged?.Invoke(this, value);
        }
    }

    public event EventHandler<AppLanguage>? LanguageChanged;

    public string T(string key)
    {
        var table = _language == AppLanguage.Indonesian ? IdStrings : EnStrings;
        if (table.TryGetValue(key, out var val)) return val;
        if (EnStrings.TryGetValue(key, out var fallback)) return fallback;
        return key;
    }

    public string Format(string key, params object[] args) => string.Format(T(key), args);

    public void ToggleLanguage()
    {
        CurrentLanguage = _language == AppLanguage.Indonesian ? AppLanguage.English : AppLanguage.Indonesian;
    }

    private static readonly Dictionary<string, string> IdStrings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["app.title"] = "Kreasiku: Dunia Imajinasi Anak Nusantara",
        ["app.short"] = "Kreasiku",
        ["app.tagline"] = "Imajinasi Tanpa Batas, Kreasi Penuh Warna!",
        ["app.credit.line"] = "Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios",
        ["app.credit.badge"] = "Syubadubin Studios",
        ["nav.world"] = "Kampung Pelangi",
        ["nav.playground"] = "Taman Main",
        ["nav.gallery"] = "Galeri Karya",
        ["nav.journal"] = "Buku Kreasi",
        ["nav.credits"] = "Kredit",
        ["nav.parent"] = "Orang Tua",
        ["nav.home"] = "Kembali ke Peta",
        ["nav.studios"] = "Semua Studio",
        ["nav.time"] = "Suasana",
        ["time.morning"] = "Pagi Cerah",
        ["time.sunset"] = "Senja Emas",
        ["time.lantern"] = "Lentera Malam",
        ["splash.eyebrow"] = "DUNIA IMAJINASI ANAK NUSANTARA",
        ["splash.enter"] = "Jelajahi Kampung Pelangi",
        ["splash.quickdraw"] = "Langsung Menggambar",
        ["splash.subtitle"] = "Satu desa penuh warna tempat setiap anak bebas melukis, membatik, bermain congklak, merakit mainan, dan mencipta musik Nusantara.",
        ["mode.free"] = "Bebas Berkreasi",
        ["mode.guided"] = "Panduan Ramah",
        ["mode.challenge"] = "Tantangan Seru",
        ["mode.story"] = "Festival Kampung",
        ["mode.family"] = "Bersama Orang Tua",
        ["age.4_6"] = "Usia 4–6",
        ["age.7_9"] = "Usia 7–9",
        ["age.10_12"] = "Usia 10–12",
        ["cat.art"] = "Seni & Warna",
        ["cat.craft"] = "Kerajinan Tangan",
        ["cat.design"] = "Desain & Gaya",
        ["cat.culture"] = "Budaya Nusantara",
        ["cat.play"] = "Permainan & Dunia",

        ["studio.kampung.title"] = "Kampung Pelangi",
        ["studio.kampung.sub"] = "Pilih rumah studio mana saja — semuanya terbuka bebas tanpa kunci level!",
        ["studio.kampung.tip"] = "Halo! Klik bangunan warna-warni di Kampung Pelangi atau pilih dari dok studio untuk mulai berkreasi!",
        ["studio.kampung.challenge"] = "Kunjungi 5 studio berbeda dan kumpulkan Bintang Kreasi!",

        ["studio.lukis.title"] = "Rumah Lukis",
        ["studio.lukis.sub"] = "Studio Menggambar & Kanvas Ajaib Hidup",
        ["studio.lukis.tip"] = "Coba tombol 'Hidupkan!' setelah menggambar ikan, kupu-kupu, atau bintang agar karyamu berenang dan terbang!",
        ["studio.lukis.challenge"] = "Gambar rumah impian di atas awan pelangi!",

        ["studio.warna.title"] = "Studio Warna",
        ["studio.warna.sub"] = "Dunia Mewarnai Ikon Nusantara",
        ["studio.warna.tip"] = "Pilih pola Borobudur, Komodo, Perahu Pinisi, atau Wayang lalu ketuk area untuk Magic Fill atau Rainbow Fill!",
        ["studio.warna.challenge"] = "Warnai Perahu Pinisi dengan warna pelangi favoritmu!",

        ["studio.origami.title"] = "Rumah Origami",
        ["studio.origami.sub"] = "Petualangan Melipat Kertas & Uji Terbang",
        ["studio.origami.tip"] = "Ikuti lipatan kertas langkah demi langkah, lalu klik 'Mainkan!' untuk menerbangkan pesawat atau melompatkan katak!",
        ["studio.origami.challenge"] = "Lipat Perahu Kertas lalu uji melaju di aliran air!",

        ["studio.bengkel.title"] = "Bengkel Kreatif",
        ["studio.bengkel.sub"] = "Daur Ulang Barang Bekas Jadi Mainan",
        ["studio.bengkel.tip"] = "Botol bekas dan kardus bisa jadi roket luar angkasa atau robot lucu! Susun komponen lalu uji coba!",
        ["studio.bengkel.challenge"] = "Rakit Roket Botol Bekas dan luncurkan ke angkasa!",

        ["studio.boneka.title"] = "Salon Boneka",
        ["studio.boneka.sub"] = "Busana Nusantara & Panggung Fashion Show",
        ["studio.boneka.tip"] = "Padukan Kebaya, Songket, Batik, atau kain hasil lukisanmu sendiri, lalu nyalakan Panggung Fashion Show!",
        ["studio.boneka.challenge"] = "Rancang busana Kebaya & Batik lalu tampilkan di panggung!",

        ["studio.pasir.title"] = "Pantai Imajinasi",
        ["studio.pasir.sub"] = "Bangun Istana Pasir & Pasir Ajaib",
        ["studio.pasir.tip"] = "Tumpuk menara pasir basah, ukir gerbang candi, hias kerang & bendera, atau coba Pasir Ajaib bercahaya!",
        ["studio.pasir.challenge"] = "Bangun Istana Pasir Nusantara lengkap dengan bendera dan bintang laut!",

        ["studio.clay.title"] = "Studio Clay",
        ["studio.clay.sub"] = "Bentuk Clay Lembut, Glitter & Glow",
        ["studio.clay.tip"] = "Pilih jenis clay lalu klik dan tarik untuk membentuk dinosaurus, ondel-ondel, donat, atau bakso!",
        ["studio.clay.challenge"] = "Buat patung Komodo atau Donat Glitter warna-warni!",

        ["studio.mainan.title"] = "Pabrik Mainan",
        ["studio.mainan.sub"] = "Rakit Mainan Sendiri & Arena Uji",
        ["studio.mainan.tip"] = "Pilih badan, roda, sayap, dan warna favoritmu lalu klik 'Uji di Arena!' untuk melihat mainanmu bergerak!",
        ["studio.mainan.challenge"] = "Rakit Mobil Pelangi atau Robot Nusantara lalu uji jalannya!",

        ["studio.rumah.title"] = "Rumah Impian",
        ["studio.rumah.sub"] = "Desain Interior & Pajang Lukisanmu",
        ["studio.rumah.tip"] = "Susun furnitur hangat, pilih wallpaper, dan pajang lukisan hasil karyamu sendiri di dinding rumah!",
        ["studio.rumah.challenge"] = "Tata ruang bermain cozy lengkap dengan lukisan karyamu!",

        ["studio.taman.title"] = "Taman Pelangi",
        ["studio.taman.sub"] = "Kebun Melati, Anggrek & Taman Kupu-Kupu",
        ["studio.taman.tip"] = "Tanam bibit Melati, Anggrek, Matahari, dan Pohon Mangga lalu siram air agar mekar dan mengundang kupu-kupu!",
        ["studio.taman.challenge"] = "Tumbuhkan 5 tanaman berbunga hingga kupu-kupu berdatangan!",

        ["studio.lapangan.title"] = "Lapangan Nusantara",
        ["studio.lapangan.sub"] = "Congklak, Layang-Layang, Engklek & Gasing",
        ["studio.lapangan.tip"] = "Mainkan Congklak melawan AI ramah, terbangkan Layang-Layang bermotif karyamu, atau putar Gasing Nusantara!",
        ["studio.lapangan.challenge"] = "Kumpulkan biji terbanyak di papan Congklak atau terbangkan Layang-Layang tinggi!",

        ["studio.budaya.title"] = "Sanggar Budaya",
        ["studio.budaya.sub"] = "Membatik Canting, Wayang & Topeng",
        ["studio.budaya.tip"] = "Goreskan canting malam di kain batik (Parang, Kawung, Mega Mendung) lalu gunakan sebagai pakaian boneka!",
        ["studio.budaya.challenge"] = "Ciptakan kain Batik Mega Mendung lalu pakai di Salon Boneka!",

        ["studio.musik.title"] = "Rumah Musik",
        ["studio.musik.sub"] = "Angklung, Gamelan, Kendang, Kolintang & Suling",
        ["studio.musik.tip"] = "Sentuh bilah nada atau nyalakan pola ketukan! Musik ciptaanmu bisa jadi lagu Fashion Show & Wayang!",
        ["studio.musik.challenge"] = "Susun melodi Angklung ceria 8 ketukan lalu simpan sebagai soundtrack!",

        ["studio.dapur.title"] = "Dapur Kreatif",
        ["studio.dapur.sub"] = "Hias Tumpeng Mini, Klepon, Martabak & Kue",
        ["studio.dapur.tip"] = "Pilih jajanan Nusantara favorit lalu tambahkan taburan meses, stroberi, krim pastel, dan kilau bintang!",
        ["studio.dapur.challenge"] = "Hias Tumpeng Mini Festival Kampung Pelangi!",

        ["studio.galeri.title"] = "Galeri Karya",
        ["studio.galeri.sub"] = "Buku Kreasi, Bintang & Jembatan Lintas-Game",
        ["studio.galeri.tip"] = "Setiap karyamu tersimpan aman di sini! Pasang lukisan jadi kain boneka, lukisan rumah, atau layar layang-layang!",
        ["studio.galeri.challenge"] = "Gunakan satu karyamu di studio lain melalui Jembatan Kreasi!",

        ["studio.playground.title"] = "Taman Main Bebas",
        ["studio.playground.sub"] = "Gabungkan Semua Karyamu dalam Satu Dunia Hidup",
        ["studio.playground.tip"] = "Tarik karya lukisan, boneka, roket, clay, dan pohon ke satu panggung interaktif lengkap dengan musikmu!",
        ["studio.playground.challenge"] = "Buat adegan festival dengan minimal 4 kreasi di Taman Main!",

        ["studio.credits.title"] = "Pawai Kredit Kampung Pelangi",
        ["studio.credits.sub"] = "Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios",
        ["studio.credits.tip"] = "Saksikan Kiki, Bimo, Naya, Lala, dan Jaka berpawai merayakan seluruh kreator Kreasiku!",
        ["studio.credits.challenge"] = "Klik langit untuk menyalakan kembang api perayaan!",

        ["companion.kiki.role"] = "Seniman Cilik",
        ["companion.kiki.greet"] = "Ayo kita warnai dunia dengan kuas ajaib hari ini!",
        ["companion.bimo.role"] = "Penemu Daur Ulang",
        ["companion.bimo.greet"] = "Barang bekas bisa berubah jadi mainan super keren, lho!",
        ["companion.naya.role"] = "Desainer Nusantara",
        ["companion.naya.greet"] = "Setiap motif batik punya cerita indah dari seluruh Indonesia!",
        ["companion.lala.role"] = "Sahabat Alam",
        ["companion.lala.greet"] = "Siram tanaman dengan lembut, lihat kupu-kupu akan datang!",
        ["companion.jaka.role"] = "Juara Permainan Tradisional",
        ["companion.jaka.greet"] = "Siap main Congklak, Engklek, dan Layang-Layang di lapangan?",

        ["action.save"] = "Simpan Karya",
        ["action.saved"] = "Tersimpan ke Galeri!",
        ["action.undo"] = "Urungkan",
        ["action.redo"] = "Ulangi",
        ["action.clear"] = "Bersihkan",
        ["action.magic"] = "Hidupkan Karya!",
        ["action.play"] = "Mainkan!",
        ["action.stop"] = "Berhenti",
        ["action.nextstep"] = "Langkah Berikutnya",
        ["action.reset"] = "Mulai Ulang",
        ["action.export"] = "Ekspor PNG",
        ["action.use_fabric"] = "Jadikan Kain Boneka",
        ["action.use_wall"] = "Pajang di Rumah",
        ["action.use_kite"] = "Motif Layang-Layang",
        ["action.use_music"] = "Jadikan Soundtrack",
        ["action.fashionshow"] = "Mulai Fashion Show!",
        ["action.launch"] = "Luncurkan / Uji!",
        ["action.water"] = "Siram Tanaman",
        ["action.close"] = "Tutup",

        ["tool.pencil"] = "Pensil",
        ["tool.crayon"] = "Krayon",
        ["tool.marker"] = "Spidol",
        ["tool.watercolor"] = "Cat Air",
        ["tool.rainbow"] = "Pelangi",
        ["tool.glitter"] = "Glitter",
        ["tool.symmetry"] = "Simetri",
        ["tool.fill"] = "Isi Ajaib",
        ["tool.eraser"] = "Penghapus",
        ["tool.stamp"] = "Stempel",
        ["tool.size"] = "Ukuran",

        ["gallery.empty.title"] = "Galeri karyamu masih menanti mahakarya pertama",
        ["gallery.empty.desc"] = "Coba menggambar di Rumah Lukis, membatik di Sanggar Budaya, atau mencipta lagu di Rumah Musik lalu tekan Simpan Karya.",
        ["gallery.empty.cta"] = "Buka Rumah Lukis",
        ["gallery.stars"] = "Bintang Kreasi",
        ["gallery.achievements"] = "Lencana Penghargaan",
        ["gallery.crosslink"] = "Jembatan Lintas-Game Aktif",
        ["gallery.count"] = "{0} Karya Tersimpan",

        ["parent.gate.title"] = "Gerbang Orang Tua",
        ["parent.gate.desc"] = "Selesaikan hitungan singkat berikut untuk membuka Pengaturan Orang Tua & Ekspor Aman.",
        ["parent.gate.wrong"] = "Jawaban belum tepat. Silakan coba lagi.",
        ["parent.gate.unlock"] = "Buka Pengaturan",
        ["parent.dash.title"] = "Dasbor Keamanan Orang Tua",
        ["parent.dash.safe"] = "100% Offline-First · Tanpa Iklan · Tanpa Chat Publik · Data Lokal Aman",
        ["parent.dash.age"] = "Filter Tingkat Usia",
        ["parent.dash.limit"] = "Batas Waktu Bermain Harian (menit)",
        ["parent.dash.today"] = "Durasi sesi hari ini: {0} menit",
        ["parent.dash.export"] = "Izinkan ekspor karya PNG ke folder lokal",
        ["parent.dash.sfx"] = "Volume Efek Suara",
        ["parent.dash.music"] = "Volume Musik & Instrumen",

        ["ach.pelukis"] = "Pelukis Cilik",
        ["ach.pelukis.d"] = "Simpan lukisan pertamamu di Rumah Lukis",
        ["ach.warna"] = "Raja Warna",
        ["ach.warna.d"] = "Warnai ilustrasi Nusantara di Studio Warna",
        ["ach.origami"] = "Ahli Origami",
        ["ach.origami.d"] = "Selesaikan lipatan kertas di Rumah Origami",
        ["ach.daur"] = "Pahlawan Daur Ulang",
        ["ach.daur.d"] = "Rakit mainan ramah lingkungan di Bengkel Kreatif",
        ["ach.desainer"] = "Desainer Cilik",
        ["ach.desainer.d"] = "Adakan Fashion Show di Salon Boneka",
        ["ach.pasir"] = "Arsitek Pasir",
        ["ach.pasir.d"] = "Bangun istana di Pantai Imajinasi",
        ["ach.clay"] = "Master Clay",
        ["ach.clay.d"] = "Bentuk patung kreatif di Studio Clay",
        ["ach.nusantara"] = "Sahabat Permainan Nusantara",
        ["ach.nusantara.d"] = "Mainkan permainan tradisional di Lapangan Nusantara",
        ["ach.budaya"] = "Seniman Budaya",
        ["ach.budaya.d"] = "Ciptakan Batik atau Wayang di Sanggar Budaya",
        ["ach.dekorator"] = "Dekorator Hebat",
        ["ach.dekorator.d"] = "Hias Rumah Impian, Taman, atau Dapur Kreatif",

        ["fact.1"] = "Batik Indonesia diakui UNESCO sebagai Warisan Budaya Takbenda Dunia sejak 2009.",
        ["fact.2"] = "Angklung berasal dari Jawa Barat dan terbuat dari tabung bambu yang bergetar harmonis.",
        ["fact.3"] = "Congklak melatih berhitung, strategi, dan kesabaran sejak ratusan tahun di Nusantara.",
        ["fact.4"] = "Mendaur ulang 1 botol plastik menjadi kerajinan membantu menjaga laut Indonesia tetap bersih.",
        ["fact.5"] = "Bunga Melati Putih adalah Puspa Bangsa Indonesia yang harum dan menenangkan."
    };

    private static readonly Dictionary<string, string> EnStrings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["app.title"] = "Kreasiku: Indonesian Kids Imagination World",
        ["app.short"] = "Kreasiku",
        ["app.tagline"] = "Limitless Imagination, Colorful Creations!",
        ["app.credit.line"] = "Created by Ariana Mischa Fadhila from Syubadubin Studios",
        ["app.credit.badge"] = "Syubadubin Studios",
        ["nav.world"] = "Rainbow Village",
        ["nav.playground"] = "Playground",
        ["nav.gallery"] = "Art Gallery",
        ["nav.journal"] = "Creation Book",
        ["nav.credits"] = "Credits",
        ["nav.parent"] = "Parents",
        ["nav.home"] = "Back to Map",
        ["nav.studios"] = "All Studios",
        ["nav.time"] = "Atmosphere",
        ["time.morning"] = "Sunny Morning",
        ["time.sunset"] = "Golden Sunset",
        ["time.lantern"] = "Lantern Night",
        ["splash.eyebrow"] = "INDONESIAN KIDS IMAGINATION WORLD",
        ["splash.enter"] = "Explore Kampung Pelangi",
        ["splash.quickdraw"] = "Start Drawing Now",
        ["splash.subtitle"] = "A sunlit storybook village where every child paints, crafts batik, plays Congklak, builds recycled toys, and composes Nusantara music.",
        ["mode.free"] = "Free Play",
        ["mode.guided"] = "Guided Play",
        ["mode.challenge"] = "Creative Challenge",
        ["mode.story"] = "Village Festival",
        ["mode.family"] = "Parent & Child",
        ["age.4_6"] = "Ages 4–6",
        ["age.7_9"] = "Ages 7–9",
        ["age.10_12"] = "Ages 10–12",
        ["cat.art"] = "Art & Color",
        ["cat.craft"] = "Handicrafts",
        ["cat.design"] = "Design & Style",
        ["cat.culture"] = "Nusantara Culture",
        ["cat.play"] = "Games & World",

        ["studio.kampung.title"] = "Kampung Pelangi",
        ["studio.kampung.sub"] = "Pick any creative studio — every location is open from the start!",
        ["studio.kampung.tip"] = "Hello! Click any colorful house in Kampung Pelangi or pick from the studio dock to start creating!",
        ["studio.kampung.challenge"] = "Visit 5 different studios and earn Creative Stars!",

        ["studio.lukis.title"] = "Painting House",
        ["studio.lukis.sub"] = "Little Artist & Magic Living Canvas",
        ["studio.lukis.tip"] = "Press 'Bring Alive!' after drawing fish, butterflies, or stars to watch your artwork swim and flutter!",
        ["studio.lukis.challenge"] = "Paint your dream house floating above rainbow clouds!",

        ["studio.warna.title"] = "Color Studio",
        ["studio.warna.sub"] = "Nusantara Coloring Wonderland",
        ["studio.warna.tip"] = "Pick Borobudur, Komodo, Pinisi Ship, or Wayang templates, then tap regions for Magic or Rainbow Fill!",
        ["studio.warna.challenge"] = "Color the Pinisi Ship with your favorite rainbow palette!",

        ["studio.origami.title"] = "Origami House",
        ["studio.origami.sub"] = "Paper Craft Adventure & Play Test",
        ["studio.origami.tip"] = "Follow each paper fold step by step, then press 'Play!' to fly your paper plane or hop your frog!",
        ["studio.origami.challenge"] = "Fold a Paper Boat and sail it across the stream!",

        ["studio.bengkel.title"] = "Recycle Workshop",
        ["studio.bengkel.sub"] = "Upcycle Everyday Materials into Toys",
        ["studio.bengkel.tip"] = "Plastic bottles and cardboard can become a space rocket or friendly robot! Assemble and test launch!",
        ["studio.bengkel.challenge"] = "Build a Recycled Bottle Rocket and launch it skyward!",

        ["studio.boneka.title"] = "Doll Fashion Studio",
        ["studio.boneka.sub"] = "Nusantara Attire & Live Fashion Show",
        ["studio.boneka.tip"] = "Style Kebaya, Songket, Batik, or your own painted fabric, then start the animated Fashion Show!",
        ["studio.boneka.challenge"] = "Style a Nusantara Batik outfit and walk the runway!",

        ["studio.pasir.title"] = "Imagination Beach",
        ["studio.pasir.sub"] = "Sand Castle Paradise & Magic Sand",
        ["studio.pasir.tip"] = "Stack wet sand towers, carve arches, decorate with shells & flags, or switch to glowing Magic Sand!",
        ["studio.pasir.challenge"] = "Build a coastal Nusantara Sand Castle with flags and seashells!",

        ["studio.clay.title"] = "Clay Studio",
        ["studio.clay.sub"] = "Soft, Glitter & Glow Clay Sculpting",
        ["studio.clay.tip"] = "Choose clay texture then sculpt dinosaurs, Ondel-ondel, donuts, or bakso bowls with playful stamps!",
        ["studio.clay.challenge"] = "Sculpt a colorful Glitter Komodo or festive Donut!",

        ["studio.mainan.title"] = "Toy Factory",
        ["studio.mainan.sub"] = "Modular Toy Builder & Test Arena",
        ["studio.mainan.tip"] = "Snap together bodies, wheels, wings, and paint colors, then click 'Launch / Test!' in the arena!",
        ["studio.mainan.challenge"] = "Assemble a Rainbow Car or Nusantara Robot and test drive it!",

        ["studio.rumah.title"] = "Dream House",
        ["studio.rumah.sub"] = "Interior Designer & Wall Art Gallery",
        ["studio.rumah.tip"] = "Arrange cozy furniture, switch wallpapers, and hang your own paintings directly on the walls!",
        ["studio.rumah.challenge"] = "Decorate a cozy playroom featuring your own framed painting!",

        ["studio.taman.title"] = "Rainbow Garden",
        ["studio.taman.sub"] = "Jasmine, Orchids & Butterfly Sanctuary",
        ["studio.taman.tip"] = "Plant Melati, Orchid, Sunflower, and Mango trees, then water them to bloom and attract butterflies!",
        ["studio.taman.challenge"] = "Grow 5 blooming flowers until butterflies visit your garden!",

        ["studio.lapangan.title"] = "Nusantara Field",
        ["studio.lapangan.sub"] = "Congklak, Kite Flying, Hopscotch & Tops",
        ["studio.lapangan.tip"] = "Play Congklak against friendly AI, fly a Kite decorated with your own art, or spin traditional Gasing!",
        ["studio.lapangan.challenge"] = "Collect the most seeds in Congklak or fly your kite above the clouds!",

        ["studio.budaya.title"] = "Culture Pavilion",
        ["studio.budaya.sub"] = "Batik Canting, Wayang Shadow & Masks",
        ["studio.budaya.tip"] = "Draw glowing wax batik lines (Parang, Kawung, Mega Mendung) and wear your cloth in Doll Studio!",
        ["studio.budaya.challenge"] = "Create a Mega Mendung Batik cloth and wear it in Doll Studio!",

        ["studio.musik.title"] = "Music House",
        ["studio.musik.sub"] = "Angklung, Gamelan, Kendang, Kolintang & Suling",
        ["studio.musik.tip"] = "Tap notes or build a looping beat! Your song can play live during Fashion Shows and Wayang Theater!",
        ["studio.musik.challenge"] = "Compose a cheerful 8-step Angklung melody and save it as soundtrack!",

        ["studio.dapur.title"] = "Creative Kitchen",
        ["studio.dapur.sub"] = "Decorate Mini Tumpeng, Klepon & Cupcakes",
        ["studio.dapur.tip"] = "Pick classic Indonesian treats and decorate with pastel frosting, fruit, sprinkles, and star sparkles!",
        ["studio.dapur.challenge"] = "Decorate a festive Mini Tumpeng for Kampung Pelangi!",

        ["studio.galeri.title"] = "Creation Gallery",
        ["studio.galeri.sub"] = "Creation Book, Stars & Cross-Game Bridge",
        ["studio.galeri.tip"] = "All your creations live safely here! Send your art to Doll Fabric, Dream House walls, or Kite sails!",
        ["studio.galeri.challenge"] = "Reuse one creation inside another studio via the Cross-Game Bridge!",

        ["studio.playground.title"] = "Creative Playground",
        ["studio.playground.sub"] = "Combine Every Creation in One Living World",
        ["studio.playground.tip"] = "Bring paintings, dolls, rockets, clay creatures, and garden trees together with your custom soundtrack!",
        ["studio.playground.challenge"] = "Build a festival scene with at least 4 creations in Playground!",

        ["studio.credits.title"] = "Kampung Pelangi Credit Parade",
        ["studio.credits.sub"] = "Created by Ariana Mischa Fadhila from Syubadubin Studios",
        ["studio.credits.tip"] = "Watch Kiki, Bimo, Naya, Lala, and Jaka march in a joyful side-scrolling parade!",
        ["studio.credits.challenge"] = "Click the sky to launch celebratory Nusantara fireworks!",

        ["companion.kiki.role"] = "Little Artist",
        ["companion.kiki.greet"] = "Let's paint the sky with magic brushes today!",
        ["companion.bimo.role"] = "Eco Inventor",
        ["companion.bimo.greet"] = "Recycled bottles and boxes can become awesome rockets!",
        ["companion.naya.role"] = "Nusantara Designer",
        ["companion.naya.greet"] = "Every batik pattern tells a colorful story from across Indonesia!",
        ["companion.lala.role"] = "Nature Friend",
        ["companion.lala.greet"] = "Water the flowers gently and watch butterflies dance in!",
        ["companion.jaka.role"] = "Traditional Games Champ",
        ["companion.jaka.greet"] = "Ready for Congklak, Hopscotch, and Kite flying on the field?",

        ["action.save"] = "Save Creation",
        ["action.saved"] = "Saved to Gallery!",
        ["action.undo"] = "Undo",
        ["action.redo"] = "Redo",
        ["action.clear"] = "Clear",
        ["action.magic"] = "Bring Alive!",
        ["action.play"] = "Play!",
        ["action.stop"] = "Stop",
        ["action.nextstep"] = "Next Fold Step",
        ["action.reset"] = "Start Over",
        ["action.export"] = "Export PNG",
        ["action.use_fabric"] = "Use as Doll Fabric",
        ["action.use_wall"] = "Hang in Dream House",
        ["action.use_kite"] = "Use on Kite Sail",
        ["action.use_music"] = "Set as Soundtrack",
        ["action.fashionshow"] = "Start Fashion Show!",
        ["action.launch"] = "Launch / Test!",
        ["action.water"] = "Water Plants",
        ["action.close"] = "Close",

        ["tool.pencil"] = "Pencil",
        ["tool.crayon"] = "Crayon",
        ["tool.marker"] = "Marker",
        ["tool.watercolor"] = "Watercolor",
        ["tool.rainbow"] = "Rainbow",
        ["tool.glitter"] = "Glitter",
        ["tool.symmetry"] = "Symmetry",
        ["tool.fill"] = "Magic Fill",
        ["tool.eraser"] = "Eraser",
        ["tool.stamp"] = "Stamp",
        ["tool.size"] = "Size",

        ["gallery.empty.title"] = "Your gallery is waiting for its first masterpiece",
        ["gallery.empty.desc"] = "Paint in Painting House, craft batik in Culture Pavilion, or compose music in Music House, then click Save Creation.",
        ["gallery.empty.cta"] = "Open Painting House",
        ["gallery.stars"] = "Creative Stars",
        ["gallery.achievements"] = "Achievement Badges",
        ["gallery.crosslink"] = "Active Cross-Game Bridge",
        ["gallery.count"] = "{0} Saved Creations",

        ["parent.gate.title"] = "Parent Gate",
        ["parent.gate.desc"] = "Solve this quick math check to enter Parent Safety Dashboard & Safe Export settings.",
        ["parent.gate.wrong"] = "Not quite right. Please try again.",
        ["parent.gate.unlock"] = "Unlock Dashboard",
        ["parent.dash.title"] = "Parent Safety Dashboard",
        ["parent.dash.safe"] = "100% Offline-First · Zero Ads · No Public Chat · Local Storage Only",
        ["parent.dash.age"] = "Age Experience Filter",
        ["parent.dash.limit"] = "Daily Playtime Reminder (minutes)",
        ["parent.dash.today"] = "Playtime today: {0} minutes",
        ["parent.dash.export"] = "Allow PNG creation export to local folder",
        ["parent.dash.sfx"] = "Sound Effects Volume",
        ["parent.dash.music"] = "Music & Instruments Volume",

        ["ach.pelukis"] = "Little Painter",
        ["ach.pelukis.d"] = "Save your first artwork in Painting House",
        ["ach.warna"] = "Color Royalty",
        ["ach.warna.d"] = "Color a Nusantara illustration in Color Studio",
        ["ach.origami"] = "Origami Master",
        ["ach.origami.d"] = "Finish folding a paper model in Origami House",
        ["ach.daur"] = "Recycle Hero",
        ["ach.daur.d"] = "Craft an eco toy in Recycle Workshop",
        ["ach.desainer"] = "Junior Designer",
        ["ach.desainer.d"] = "Host a Fashion Show in Doll Studio",
        ["ach.pasir"] = "Sand Architect",
        ["ach.pasir.d"] = "Build a castle on Imagination Beach",
        ["ach.clay"] = "Clay Sculptor",
        ["ach.clay.d"] = "Sculpt a playful creation in Clay Studio",
        ["ach.nusantara"] = "Nusantara Game Friend",
        ["ach.nusantara.d"] = "Play traditional games at Nusantara Field",
        ["ach.budaya"] = "Culture Artisan",
        ["ach.budaya.d"] = "Craft Batik or Wayang at Culture Pavilion",
        ["ach.dekorator"] = "Master Decorator",
        ["ach.dekorator.d"] = "Decorate Dream House, Garden, or Creative Kitchen",

        ["fact.1"] = "Indonesian Batik was recognized by UNESCO as Intangible Cultural Heritage in 2009.",
        ["fact.2"] = "Angklung comes from West Java and uses tuned bamboo tubes that ring in warm harmony.",
        ["fact.3"] = "Congklak has trained counting, strategy, and patience across Indonesia for centuries.",
        ["fact.4"] = "Upcycling a single plastic bottle into a toy helps keep Indonesia's tropical oceans clean.",
        ["fact.5"] = "White Melati Jasmine is Indonesia's national flower of purity and warmth."
    };
}
