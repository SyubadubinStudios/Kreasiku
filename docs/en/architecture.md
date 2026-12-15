# Technical Architecture & Optimization Guide (English)

> **Kreasiku: Dunia Imajinasi Anak Nusantara**  
> **Created by Ariana Mischa Fadhila from Syubadubin Studios**

## 1. Layered .NET 10 Architecture

Kreasiku separates domain logic, real-time 2D rendering, and the desktop UI shell into three clean projects:

```text
Kreasiku.sln
├── src/Kreasiku.Core      # Domain models, Localization (ID/EN), CreationRepository,
│                          # NusantaraAudioService (Blitz.Net.Audio + OpenAL), ParentGateService
├── src/Kreasiku.Engine    # Blitz.Net 2D Game Engine: KreasikuBlitzGame, 17 live scenes,
│                          # PooledRasterCanvas, KreasikuVfxManager, KreasikuAssetCache
├── src/Kreasiku.App       # Avalonia UI 11 Desktop Host, High-End Visual Design Theme,
│                          # Embedded BlitzView, Bilingual Controls, Screenshot Capture Harness
└── tests/Kreasiku.Tests   # Automated xUnit verification suite
```

## 2. Avalonia UI + Blitz.Net Integration

Kreasiku embeds `Blitz.Net.Avalonia.BlitzView` directly inside a concentric **Double-Bezel** Avalonia storybook frame:
- **Avalonia UI 11** renders the crisp High-End Visual Design chrome (Fluid Island navigation bar, studio drawer, tactile tool dock, Gallery Bento cards, and Parent Safety Dashboard) using bundled offline OFL fonts (`Fredoka`, `Plus Jakarta Sans`, `JetBrains Mono`).
- **Blitz.Net** drives the vsync-paced 60 FPS interactive canvas (`1200×760` logical framebuffer) for Kampung Pelangi's living village, real-time raster painting, animated `sprite-gen` companion mascots, particle VFX, traditional games, and the Side-Scrolling Credits Parade.

## 3. Performance & Memory Engineering

| Subsystem | Optimization Strategy | Benefit |
|---|---|---|
| **VFX & Particles (`KreasikuVfxManager`)** | Pre-allocated fixed `Particle[512]` struct ring buffer | Zero GC allocations during 60 FPS fireworks, confetti, and fireflies |
| **Raster Canvas (`PooledRasterCanvas`)** | Dirty-rectangle invalidation (`Texture2D.MarkDirty(RectI)`) + iterative scanline flood-fill using pre-allocated `int[]`/`byte[]` buffers | Smooth painting & instant flood-fill with zero recursion stack overflow |
| **Undo / Redo History** | Bounded 14-step snapshot ring | Predictable resident memory ceiling |
| **Audio Synthesis (`NusantaraAudioService`)** | Pre-prepared `AudioClip` cache per `(InstrumentKind, noteIndex)` + pre-allocated 16-band `SpectrumAnalyzer` | Zero per-note audio synthesis allocation + safe `OpenALAudioOutput.CreateOrFallback` |
| **Art & Sprite Assets (`KreasikuAssetCache`)** | Single-load cached `Texture2D` & `256×256` 8-frame `sprite-gen` idle sheets (~115 KB per mascot) | Low RAM footprint with silky smooth animations |

## 4. 2D Art & Sprite Animation Pipeline

1. **2D Storybook Illustrations (Rodin MCP — GPT Image Flare):**
   - Generated cohesive sunlit Indonesian watercolor panoramas (`kampung_pelangi_bg.png`, `hero_splash.png`) and 5 companion mascots (`Kiki`, `Bimo`, `Naya`, `Lala`, `Jaka`).
2. **Sprite Animation & Shadows (`sprite-gen`):**
   - Reproducible pipeline script in [`tools/generate_sprites.ps1`](../../tools/generate_sprites.ps1):
     - Resizes mascot portraits to `256×256` RGBA frames.
     - Runs `sprite-gen breathe --mode smooth --depth 0.018 --depth-x 0.025 --breaths 1` to generate silky 8-frame breathing idle loops packed into `mascot_<name>_idle_sheet.png`.
     - Runs `sprite-gen shadow` to project soft espresso ground contact shadows (`mascot_<name>_shadow.png`).
   - Loaded into `Blitz.Net.Animation.SpriteAnimator` at runtime.

## 5. Cross-Game Creation Persistence

Every saved artwork stores lossless RGBA PNG data (`Blitz.Net.Graphics.PngCodec`), a `200×140` thumbnail, and JSON metadata under `%LocalAppData%\SyubadubinStudios\Kreasiku\`, including `reusableAs` tags (`doll_fabric`, `wall_decoration`, `kite_sail`, `soundtrack`, `playground_prop`, `gallery_art`).

---

*Created by **Ariana Mischa Fadhila** from **Syubadubin Studios***
