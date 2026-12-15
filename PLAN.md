# PLAN.md — Kreasiku: Dunia Imajinasi Anak Nusantara

> **Imajinasi Tanpa Batas, Kreasi Penuh Warna!**  
> *Limitless Imagination, Colorful Creations!*  
> **Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios**

---

## 1. Vision & Product Architecture

**Kreasiku: Dunia Imajinasi Anak Nusantara** is an offline-first, family-safe 2D creative sandbox & Indonesian cultural mini-game universe built on **.NET 10**, **Avalonia UI 11**, and **Blitz.Net** (`Blitz.Net`, `Blitz.Net.Avalonia`, `Blitz.Net.Audio`, `Blitz.Net.Audio.OpenAL`).

Every child explores **Kampung Pelangi** — a living, sunlit Nusantara storybook village with **15 unlocked creative studios**, **5 animated companion mascots**, **Cross-Game Creation** (every artwork, batik cloth, clay sculpture, toy, or song can be reused across other studios), **Creative Playground** sandbox, and a **Parent-Gated Safety Dashboard**.

### High-End Visual Design System (*Storybook Editorial Luxury + Tactile Paper-Cutout*)
Guided by agency-grade visual design principles:
- **Typography:** Expressive OFL font stack bundled offline — `Fredoka` (warm rounded display), `Plus Jakarta Sans` (refined body & controls), `JetBrains Mono` (tabular numerals for Creative Stars, BPM, timers). Zero generic system fonts (`Inter`, `Arial`, `Roboto` strictly excluded).
- **Color Palette (Warm Sunlit Nusantara Paper):**
  - Canvas Paper: `#FDFBF5` / `#F7F2E7` with subtle tactile grain overlay
  - Espresso Ink: `#231B15` (primary), `#64564A` (secondary) — zero pure `#000000`
  - Nusantara Accents: Sunlit Mangga `#F4A226`, Terracotta Genteng `#E55A43`, Pandan Emerald `#1D9A72`, Cerulean Langit `#2A82D9`, Hibiscus Rose `#E85583`
  - Warm diffused shadows tinted to espresso-amber (`rgba(54, 34, 18, 0.10)`)
- **Haptic Component Architecture:**
  - **Double-Bezel (Doppelrand) Enclosures:** Concentric machined outer tray + inner paper core with subtle top specular rim on all studio panels, location cards, and dialogs.
  - **Fluid Island Top Navigation:** Detached floating frosted-glass pill bar with world switcher, active companion bubble, Creative Stars badge, bilingual `ID | EN` toggle, sound mixer toggle, credits parade trigger, and Parent Gate.
  - **Button-in-Button CTAs:** Pill buttons with flush circular trailing icon capsules and spring-press micro-physics (`CubicBezier(0.32, 0.72, 0, 1)`).
  - **Zero Emoji Policy:** Crisp custom vector `PathIcon` glyphs + hand-crafted 2D art from Rodin MCP & animated sprites via `sprite-gen`.

---

## 2. Solution Architecture

```text
Kreasiku.sln
├── src/
│   ├── Kreasiku.Core/          # Domain models, Bilingual Localization (ID/EN), Creation Store, Cross-Game Pipeline,
│   │                           # Achievements & Creative Stars, Companion Guidance, Parent Controls, Nusantara Audio Synth
│   ├── Kreasiku.Engine/        # Blitz.Net 2D Game Engine: KreasikuBlitzGame, Kampung Pelangi Live World,
│   │                           # Sprite-Gen Animation Loader, Pooled Zero-Alloc Raster Canvas, VFX/Particles,
│   │                           # 15 Interactive Studios + Creative Playground + Side-Scrolling Credits Parade
│   └── Kreasiku.App/           # Avalonia UI 11 Desktop Host: High-End Visual Design Theme, Embedded BlitzView,
│                               # Dynamic Studio Tool Docks, Bilingual Journal & Gallery, Parent Gate, Screenshot Harness
├── tests/
│   └── Kreasiku.Tests/         # Automated xUnit verification suite (Core, Canvas, Congklak, Audio, Cross-Game, Localization)
├── docs/
│   ├── en/                     # Comprehensive English Documentation
│   ├── id/                     # Dokumentasi Lengkap Bahasa Indonesia
│   └── screenshots/            # Real captured application screenshots
└── tools/
    └── generate_sprites.ps1    # Reproducible sprite-gen idle breathing & shadow pipeline
```

---

## 3. Kampung Pelangi — All 15 Studios + Signature Innovations

| # | Location | Studio Activity | Signature Interactive & Cross-Game Features |
|---|---|---|---|
| 1 | **Kampung Pelangi** | Interactive Living Hub World | Dynamic time-of-day (Pagi / Senja / Lentera Malam), drifting clouds, butterflies, swaying palms, animated mascots, clickable landmarks |
| 2 | **Rumah Lukis** | Studio Menggambar (*Little Artist*) | Pooled raster canvas, Pencil/Crayon/Watercolor/Marker/Airbrush/Rainbow/Glitter/Symmetry/Stamps, Undo/Redo, **Magic Living Canvas** (drawings animate on screen!) |
| 3 | **Studio Warna** | Dunia Mewarnai (*Coloring Wonderland*) | Interactive Nusantara coloring templates (Borobudur, Komodo, Pinisi, Wayang, Garuda), Magic Flood-Fill, Rainbow/Pattern/Glitter fill |
| 4 | **Rumah Origami** | Paper Craft Adventure | Step-by-step interactive paper folding (Burung, Perahu, Pesawat, Katak, Kupu-kupu, Bintang) + playable physics test (fly, float, hop!) |
| 5 | **Bengkel Kreatif** | Recycle Craft Workshop | Combine bottles, cardboard, cans, ice-cream sticks into Rocket, Robot, Mini Car, Doll House + playable launch/drive test + 3R eco tips |
| 6 | **Salon Boneka** | Doll Fashion Studio | Inclusive skin tones, hairstyles, expressions, fantasy make-up, **Busana Nusantara** (Kebaya, Bali, Songket, Dayak, Papua), **apply child's Batik/Painting as cloth**, animated Fashion Show stage! |
| 7 | **Pantai Imajinasi** | Sand Castle Paradise | Sculpt castles/temples/towers with dry, wet, and **Magic Glowing Sand**, shell/flag/palm decorations, playful ocean wave physics |
| 8 | **Studio Clay** | Clay Creator | Soft-body layered clay sculpting (regular, glitter, glow, magic clay), pinch/stretch/stamp molds for animals, Nusantara snacks (Bakso, Donat), Komodo & Ondel-ondel |
| 9 | **Pabrik Mainan** | Toy Factory | Assemble modular toys (Robot, Mobil, Pesawat, Kapal, Gasing, Kincir Angin), paint & test live in the Toy Test Arena |
| 10 | **Rumah Impian** | Dream House Designer | Choose Nusantara/Treehouse/Beach architecture, arrange rooms & furniture, **hang child's paintings on walls & invite custom dolls inside!** |
| 11 | **Taman Pelangi** | My Little Garden | Plant Melati, Anggrek, Matahari, Kamboja, Mangga, Kelapa; water to watch plants bloom & sway with visiting butterflies and birds |
| 12 | **Lapangan Nusantara** | Permainan Tradisional | Playable **Congklak** (vs smart AI or 2P), **Layang-Layang** wind flight (with custom painted sail!), **Engklek**, **Gasing** spin battle, and **Balap Perahu Kertas** |
| 13 | **Sanggar Budaya** | Indonesian Cultural Creator | Interactive **Membatik Canting** (Parang, Kawung, Mega Mendung, Sekar Jagad), **Wayang Bayangan** shadow theater, **Topeng Nusantara** painting |
| 14 | **Rumah Musik** | Little Music Composer | Live playable & step-sequenced **Angklung, Gamelan, Kendang, Kolintang, Suling, Piano** with real `Blitz.Net.Audio` DSP synthesis + live FFT spectrum visualizer + soundtrack export to Fashion Show & Wayang! |
| 15 | **Dapur Kreatif** | Little Chef Decoration | Decorate Indonesian treats (Tumpeng Mini, Klepon, Kue Lapis, Martabak, Cupcake, Donat) with colorful toppings, sparkles & plating |
| 16 | **Galeri Karya & Taman Main** | Gallery, Journal & Creative Playground | Browse/edit saved creations, **Creative Journal**, **Magic Creation Book**, **Creative Playground** combining drawings, toys, dolls, clay, and music in one live sandbox! |
| 17 | **Pawai Kredit** | Side-Scrolling Credits Parade | Interactive horizontal side-scrolling festival parade celebrating **Ariana Mischa Fadhila dari Syubadubin Studios** |

---

## 4. Development Phases & Roadmap

### Phase 1: Foundation, Art Assets & Design System
- [x] Inspect `.NET 10`, `Avalonia 11.3`, `Blitz.Net 1.0`, `Rodin MCP`, and `sprite-gen` toolchains.
- [x] Generate cohesive 2D storybook illustrations via Rodin MCP (`GenerateImageWithGptImageFlare`): Kampung Pelangi panoramic backdrop, Hero splash art, and 5 Companion Mascots (Kiki, Bimo, Naya, Lala, Jaka).
- [x] Run `sprite-gen` (`breathe --mode smooth`, `shadow`) to produce multi-frame animated sprites and ground shadows for all 5 mascots.
- [x] Download & bundle open-source OFL typography (`Fredoka`, `Plus Jakarta Sans`, `JetBrains Mono`).
- [x] Scaffold `Kreasiku.sln` (`Kreasiku.Core`, `Kreasiku.Engine`, `Kreasiku.App`, `Kreasiku.Tests`).

### Phase 2: Core Engine, Localization, Persistence & Nusantara Audio
- [x] Bilingual localization engine (`id` / `en`) with live runtime switching.
- [x] Memory-efficient Creation Store (JSON metadata + lossless PNG layers via `Blitz.Net.Graphics.PngCodec`), Creative Journal, Achievements & Creative Stars.
- [x] Procedural Nusantara Audio Synthesizer using `Blitz.Net.Audio` + `OpenALAudioOutput.CreateOrFallback` (Angklung tremolo, Gamelan metallic partials, Kendang drum, Kolintang wood, Suling flute, Piano, playful UI/VFX SFX, FFT Spectrum Analyzer).
- [x] Parent Gate (multiplication guard), Playtime tracker, Age-mode filter (`4–6`, `7–9`, `10–12`), Safe PNG export.

### Phase 3: Blitz.Net World, VFX & All 15 Interactive Studios
- [x] Zero-allocation hot-path architecture: preallocated scanline flood-fill buffers, dirty-region `Texture2D` uploads, preallocated particle pool (`KreasikuVfxManager`).
- [x] Living **Kampung Pelangi** panoramic world scene with clickable buildings, time-of-day cycling, animated clouds/butterflies/water, and `sprite-gen` animated mascots.
- [x] All 15 creative studios + **Creative Playground** + **Cross-Game Creation** bridge + **Side-Scrolling Credits Parade**.

### Phase 4: High-End Avalonia UI, Testing, Screenshots & Bilingual Documentation
- [x] Build High-End Visual Design Avalonia shell (Double-Bezel cards, Fluid Island Nav, Button-in-Button CTAs, smooth spring/bezier transitions, companion guidance bubble, dynamic tool docks).
- [x] Run automated `dotnet test` suite + performance/memory sanity checks (8/8 passing, 0 warnings).
- [x] Capture live application screenshots across major screens via `--capture-screenshots` and perform visual self-critique polish pass.
- [x] Write complete bilingual documentation (`README.md`, `README.id.md`, `docs/en/*`, `docs/id/*`) with embedded screenshots and credits.

---

## 5. Performance & Memory Engineering Standards

1. **Zero-Alloc 60 FPS Render Loop:** Pre-allocated particle buffers, struct-based entities, cached `TextureRegion` descriptors, and span-based pixel writes (`Texture2D.GetRow(y)`).
2. **Dirty-Region Raster Updates:** Drawing, Coloring, Batik, and Sand canvases call `Texture2D.MarkDirty(RectI)` on modified bounds only instead of full-buffer copies.
3. **Bounded Undo/Redo History:** Delta/compressed snapshot ring buffer capped at 16 steps using pooled arrays to keep memory footprint low (< 120 MB resident).
4. **Asset Caching & Disposal:** Shared `AssetCache` loads Rodin PNGs and `sprite-gen` frames once and disposes textures cleanly on exit.
5. **Safe Audio Fallback:** `OpenALAudioOutput.CreateOrFallback` guarantees zero audio-device crashes on headless or driverless environments.

---

*Dibuat oleh **Ariana Mischa Fadhila** dari **Syubadubin Studios***
