# Panduan Arsitektur Teknis & Optimasi (Bahasa Indonesia)

> **Kreasiku: Dunia Imajinasi Anak Nusantara**  
> **Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios**

## 1. Arsitektur Berlapis .NET 10

Kreasiku memisahkan logika domain, mesin grafis 2D real-time, dan antarmuka desktop menjadi tiga proyek bersih dan modular:

```text
Kreasiku.sln
├── src/Kreasiku.Core      # Model domain, Lokalisasi (ID/EN), CreationRepository,
│                          # NusantaraAudioService (Blitz.Net.Audio + OpenAL), ParentGateService
├── src/Kreasiku.Engine    # Mesin 2D Blitz.Net: KreasikuBlitzGame, 17 scene interaktif,
│                          # PooledRasterCanvas, KreasikuVfxManager, KreasikuAssetCache
├── src/Kreasiku.App       # Host Desktop Avalonia UI 11, Tema High-End Visual Design,
│                          # BlitzView tertanam, Kontrol Dwi-Bahasa, Harness Screenshot
└── tests/Kreasiku.Tests   # Pengujian otomatis xUnit
```

## 2. Integrasi Avalonia UI + Blitz.Net

Kreasiku menanamkan kontrol `Blitz.Net.Avalonia.BlitzView` langsung di dalam bingkai **Double-Bezel** bergaya buku cerita:
- **Avalonia UI 11** merender antarmuka High-End Visual Design (navigasi *Fluid Island* mengambang, laci studio, dok alat taktil, kartu Bento Galeri Karya, serta Dasbor Orang Tua) dengan font OFL offline (`Fredoka`, `Plus Jakarta Sans`, `JetBrains Mono`).
- **Blitz.Net** menjalankan kanvas interaktif 60 FPS yang sinkron vsync (`1200×760`) untuk dunia hidup Kampung Pelangi, kanvas lukis raster real-time, maskot animasi `sprite-gen`, partikel VFX, permainan tradisional, dan Pawai Kredit *side-scrolling*.

## 3. Optimasi Performa & Efisiensi Memori

| Subsistem | Strategi Optimasi | Manfaat |
|---|---|---|
| **VFX & Partikel (`KreasikuVfxManager`)** | Pool struct tetap `Particle[512]` | Nol alokasi GC saat kembang api, konfeti, dan kunang-kunang 60 FPS |
| **Kanvas Raster (`PooledRasterCanvas`)** | Invalidasi area kotor (`Texture2D.MarkDirty(RectI)`) + *scanline flood-fill* iteratif dengan buffer `int[]`/`byte[]` prapool | Menggambar mulus & isi warna instan tanpa risiko stack overflow |
| **Riwayat Undo / Redo** | Ring snapshot terbatas 14 langkah | Penggunaan RAM tetap stabil dan ringan |
| **Sintesis Audio (`NusantaraAudioService`)** | Cache `AudioClip` per `(InstrumentKind, noteIndex)` + `SpectrumAnalyzer` 16-band prapool | Tanpa alokasi saat menekan nada + fallback aman `OpenALAudioOutput.CreateOrFallback` |
| **Aset Gambar & Sprite (`KreasikuAssetCache`)** | Memuat satu kali dan men-cache `Texture2D` serta sprite sheet `256×256` 8-frame dari `sprite-gen` (~115 KB per maskot) | Memori hemat dengan animasi lembut |

## 4. Alur Pembuatan Aset 2D & Animasi Sprite

1. **Ilustrasi 2D Storybook (Rodin MCP — GPT Image Flare):**
   - Menghasilkan panorama Kampung Pelangi dan Splash Screen bergaya cat air hangat Indonesia, beserta 5 maskot pendamping (`Kiki`, `Bimo`, `Naya`, `Lala`, `Jaka`).
2. **Animasi Sprite & Bayangan (`sprite-gen`):**
   - Skrip otomatis di [`tools/generate_sprites.ps1`](../../tools/generate_sprites.ps1):
     - Mengoptimalkan maskot ke resolusi game `256×256` RGBA.
     - Menjalankan `sprite-gen breathe --mode smooth --depth 0.018 --depth-x 0.025 --breaths 1` untuk animasi napas 8-frame (`mascot_<nama>_idle_sheet.png`).
     - Menjalankan `sprite-gen shadow` untuk proyeksi bayangan lantai lembut (`mascot_<nama>_shadow.png`).
   - Dimuat langsung ke `Blitz.Net.Animation.SpriteAnimator` saat aplikasi berjalan.

## 5. Penyimpanan & Jembatan Lintas-Kreasi

Setiap karya menyimpan berkas PNG lossless (`Blitz.Net.Graphics.PngCodec`), thumbnail `200×140`, dan metadata JSON di `%LocalAppData%\SyubadubinStudios\Kreasiku\` lengkap dengan penanda `reusableAs` (`doll_fabric`, `wall_decoration`, `kite_sail`, `soundtrack`, `playground_prop`, `gallery_art`).

---

*Dibuat oleh **Ariana Mischa Fadhila** dari **Syubadubin Studios***
