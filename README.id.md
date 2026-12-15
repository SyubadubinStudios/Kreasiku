# Kreasiku: Dunia Imajinasi Anak Nusantara

> **Imajinasi Tanpa Batas, Kreasi Penuh Warna!** · *Limitless Imagination, Colorful Creations!*  
> **Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios**

[Bahasa Indonesia (README.id.md)](README.id.md) · [English (README.md)](README.md) · [Kit Marketing Sosmed](docs/marketing/SOCIAL_MEDIA_KIT.md) · [Kit Play Store](docs/playstore/PLAY_STORE_LISTING_ID.md) · [Roadmap (PLAN.md)](PLAN.md) · [Progress](Progress.md)

![Banner Kreasiku](docs/marketing/05-x-linkedin-banner.png)

---

## Unduh Installer Multi-Platform (`v1.0.1`)

Semua paket instalasi tersedia langsung di **[GitHub Releases v1.0.1](https://github.com/SyubadubinStudios/Kreasiku/releases/tag/v1.0.1)**:

| Platform | Berkas Rilis | Keterangan |
|---|---|---|
| **Windows (Installer MSI)** | `Kreasiku-v1.0.1-win-x64-setup.msi` | Installer WiX MSI lengkap dengan pintasan Start Menu & Desktop |
| **Windows (Portable ZIP)** | `Kreasiku-v1.0.1-win-x64-portable.zip` | *Self-contained*, ekstrak lalu jalankan `Kreasiku.exe` |
| **Android (APK Siap Pasang)** | `Kreasiku-v1.0.1-android.apk` | APK bertanda tangan (`arm64-v8a` + `armeabi-v7a`, responsif HP & Tablet) |
| **Android (Play Store AAB)** | `Kreasiku-v1.0.1-android-playstore.aab` | Android App Bundle bertanda tangan (`versionCode 2`) siap Google Play Console |
| **macOS (Apple Silicon)** | `Kreasiku-v1.0.1-osx-arm64.tar.gz` | Paket aplikasi `Kreasiku.app` *self-contained* |
| **macOS (Intel)** | `Kreasiku-v1.0.1-osx-x64.tar.gz` | Paket aplikasi `Kreasiku.app` *self-contained* |
| **Linux (x64)** | `Kreasiku-v1.0.1-linux-x64.tar.gz` | Biner *self-contained* + `install.sh` + pintasan `.desktop` |

---

## Gambaran Umum

**Kreasiku: Dunia Imajinasi Anak Nusantara** adalah game kreativitas anak berbasis *creative sandbox* dan budaya Indonesia yang berjalan **100% offline** dan ramah keluarga, dibangun dengan **.NET 10**, **Avalonia UI 11**, dan **Blitz.Net** (`Blitz.Net`, `Blitz.Net.Avalonia`, `Blitz.Net.Android`, `Blitz.Net.Audio`).

Anak usia **4–12 tahun** bebas menjelajahi **Kampung Pelangi** — desa buku cerita yang hidup dengan **15 studio kreatif terbuka sejak awal**, **5 sahabat pendamping beranimasi** (*Kiki, Bimo, Naya, Lala, Jaka*), fitur **Lintas-Kreasi** (*Cross-Game Creation*), sintesis **alat musik Nusantara nyata**, **Taman Main Bebas**, serta **Pawai Kredit Side-Scrolling**.

### Keunggulan Utama

- **15 Studio Kampung Pelangi Terbuka Bebas:** Tanpa penguncian level dan tanpa tekanan kalah-menang pada aktivitas kreatif.
- **Desain UI/UX High-End Visual Design:** Palet kertas storybook Nusantara hangat, wadah konsentris **Double-Bezel**, navigasi mengambang **Fluid Island**, tombol pegas **Button-in-Button**, font OFL offline (`Fredoka`, `Plus Jakarta Sans`, `JetBrains Mono`), dan VFX Blitz.Net 60 FPS.
- **Jembatan Lintas-Kreasi:** Kain Batik dari **Sanggar Budaya** langsung tampil di panggung **Salon Boneka Fashion Show**; lukisan dari **Rumah Lukis** otomatis terbingkai di dinding **Rumah Impian** & layar **Layang-Layang**; melodi **Rumah Musik** menjadi soundtrack panggung!
- **Sintesis Instrumen Nusantara Nyata:** **Angklung, Gamelan, Kolintang, Suling, Kendang, Rebana, Piano, dan Xylophone** dengan visualisator FFT langsung (`OpenAL` di Desktop, `AndroidAudioOutput` latensi rendah di Android).
- **Pipeline Seni 2D & Animasi Sprite:** Ilustrasi storybook dari **Rodin MCP (GPT Image Flare)** dan animasi napas 8-frame + bayangan lantai via **`sprite-gen`**.
- **100% Aman Anak & Offline-First:** Tanpa iklan, tanpa pelacakan, tanpa chat publik, tanpa izin Android sensitif, dilengkapi **Gerbang Orang Tua** dan **Dasbor Keamanan Orang Tua**.

---

## Tangkapan Layar Aplikasi

### Kampung Pelangi — Peta Dunia Interaktif
![Peta Kampung Pelangi](docs/screenshots/02-kampung-pelangi.png)

### Cuplikan Studio Kreatif

| Rumah Lukis & Kanvas Ajaib Hidup | Studio Warna — Perahu Pinisi |
|---|---|
| ![Rumah Lukis](docs/screenshots/03-rumah-lukis.png) | ![Studio Warna](docs/screenshots/04-studio-warna.png) |

| Lapangan Nusantara — Congklak | Rumah Musik — Angklung & Gamelan |
|---|---|
| ![Congklak Nusantara](docs/screenshots/05-lapangan-congklak.png) | ![Rumah Musik](docs/screenshots/06-rumah-musik.png) |

| Sanggar Budaya — Membatik Canting | Salon Boneka — Fashion Show Nusantara |
|---|---|
| ![Sanggar Budaya](docs/screenshots/07-sanggar-budaya.png) | ![Salon Boneka](docs/screenshots/08-salon-boneka.png) |

| Galeri Karya & Jembatan Lintas-Game | Pawai Kredit Side-Scrolling |
|---|---|
| ![Galeri Karya](docs/screenshots/09-galeri-karya.png) | ![Pawai Kredit](docs/screenshots/10-credits-parade.png) |

### Teruji Langsung di Smartphone & Tablet Android + Aset Play Store

| Smartphone Android (`2712×1220` Splash) | Smartphone Android (`Kampung Pelangi`) |
|---|---|
| ![HP Android Splash](docs/playstore/assets/device/android-phone-01-splash.png) | ![HP Android Kampung](docs/playstore/assets/device/android-phone-02-kampung.png) |

| Tablet Android (`1920×1200`) | Feature Graphic Google Play (`1024×500`) |
|---|---|
| ![Tablet Android Langsung](docs/playstore/assets/device/android-tablet-01-splash.png) | ![Feature Graphic Play Store](docs/playstore/assets/feature-graphic-1024x500.png) |

---

## Kit Marketing Sosial Media & Publikasi Google Play Store

- **Kit Marketing Sosial Media:** [docs/marketing/SOCIAL_MEDIA_KIT.md](docs/marketing/SOCIAL_MEDIA_KIT.md) — poster siap unggah Instagram Feed (`1080×1080`), Carousel, Story/Reels (`1080×1920`), Banner X/LinkedIn (`1600×900`) beserta caption dwi-bahasa!
- **Kit Publikasi Google Play Store:**
  - Teks Listing Store: [Bahasa Indonesia (`id-ID`)](docs/playstore/PLAY_STORE_LISTING_ID.md) · [English (`en-US`)](docs/playstore/PLAY_STORE_LISTING_EN.md)
  - Data Safety, Kebijakan Keluarga & IARC: [DATA_SAFETY_AND_FAMILIES.md](docs/playstore/DATA_SAFETY_AND_FAMILIES.md)
  - Halaman Kebijakan Privasi: [privacy-policy.html](docs/playstore/privacy-policy.html) · [PRIVACY_POLICY.md](docs/playstore/PRIVACY_POLICY.md)
  - Aset Grafis Play Store: [docs/playstore/assets/](docs/playstore/assets/feature-graphic-1024x500.png) (`icon-512.png`, `feature-graphic-1024x500.png`, 6× screenshot promo `1920×1080`, dan tangkapan layar asli tablet Android)

---

## Build, Uji & Kemas dari Kode Sumber

```bash
# Build Desktop & jalankan pengujian xUnit
dotnet build src/Kreasiku.App/Kreasiku.App.csproj
dotnet test tests/Kreasiku.Tests/Kreasiku.Tests.csproj

# Jalankan versi Desktop
dotnet run --project src/Kreasiku.App/Kreasiku.App.csproj

# Bangun seluruh installer (Windows MSI, ZIP, Linux, macOS, dan kumpulkan APK/AAB)
powershell -ExecutionPolicy Bypass -File packaging/build-installers.ps1 -Version 1.0.0
```

---

## Kredit

> **Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios**

Nikmati **Pawai Kredit Side-Scrolling** interaktif langsung di dalam aplikasi melalui menu **Kredit**!
