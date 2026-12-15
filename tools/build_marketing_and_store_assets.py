"""
Kreasiku High-End Marketing Kit, Play Store Asset Generator & App Icon Baker.
Combines Rodin MCP 2D art, real in-game screenshots, and bundled OFL Fredoka / Plus Jakarta Sans typography.
"""
import os
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont, ImageFilter

ROOT = Path(__file__).resolve().parent.parent
# Support both Kreasiku.App (before refactor) and Kreasiku.UI (after refactor)
ASSETS_ROOT = ROOT / "src" / "Kreasiku.UI" / "Assets"
if not ASSETS_ROOT.exists():
    ASSETS_ROOT = ROOT / "src" / "Kreasiku.App" / "Assets"

ART_DIR = ASSETS_ROOT / "Art"
FONT_DIR = ASSETS_ROOT / "Fonts"
SHOT_DIR = ROOT / "docs" / "screenshots"
MKT_DIR = ROOT / "docs" / "marketing"
PLAY_DIR = ROOT / "docs" / "playstore" / "assets"

MKT_DIR.mkdir(parents=True, exist_ok=True)
PLAY_DIR.mkdir(parents=True, exist_ok=True)

# Brand palette (Warm Sunlit Nusantara Storybook — zero harsh black, zero generic neon)
PAPER_CREAM = (253, 251, 245, 255)
INK_ESPRESSO = (35, 27, 21, 255)
INK_COCOA = (100, 86, 74, 255)
TERRACOTTA = (229, 90, 67, 255)
MANGO = (244, 162, 38, 255)
PANDAN = (29, 154, 114, 255)
SKY_BLUE = (42, 130, 217, 255)
HIBISCUS = (232, 85, 131, 255)
BEZEL_OUTER = (235, 225, 210, 245)
WARM_SHADOW = (54, 34, 18, 52)


def font_display(size: int) -> ImageFont.FreeTypeFont:
    return ImageFont.truetype(str(FONT_DIR / "Fredoka-700.ttf"), size)


def font_body_bold(size: int) -> ImageFont.FreeTypeFont:
    return ImageFont.truetype(str(FONT_DIR / "PlusJakartaSans-700.ttf"), size)


def font_body_semi(size: int) -> ImageFont.FreeTypeFont:
    return ImageFont.truetype(str(FONT_DIR / "PlusJakartaSans-600.ttf"), size)


def font_body(size: int) -> ImageFont.FreeTypeFont:
    return ImageFont.truetype(str(FONT_DIR / "PlusJakartaSans-500.ttf"), size)


def cover_crop(img: Image.Image, target_w: int, target_h: int) -> Image.Image:
    src_w, src_h = img.size
    scale = max(target_w / src_w, target_h / src_h)
    nw, nh = int(src_w * scale + 0.5), int(src_h * scale + 0.5)
    resized = img.resize((nw, nh), Image.Resampling.LANCZOS)
    left = (nw - target_w) // 2
    top = (nh - target_h) // 2
    return resized.crop((left, top, left + target_w, top + target_h)).convert("RGBA")


def rounded_mask(w: int, h: int, r: int) -> Image.Image:
    mask = Image.new("L", (w, h), 0)
    d = ImageDraw.Draw(mask)
    d.rounded_rectangle((0, 0, w - 1, h - 1), radius=r, fill=255)
    return mask


def paste_double_bezel_image(
    canvas: Image.Image,
    img: Image.Image,
    box: tuple[int, int, int, int],
    radius: int = 28,
    bezel_pad: int = 8,
    accent: tuple[int, int, int, int] | None = None,
) -> None:
    x, y, w, h = box
    # Soft warm ambient drop shadow
    shadow_layer = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
    sd = ImageDraw.Draw(shadow_layer)
    sd.rounded_rectangle((x + 4, y + 14, x + w + 4, y + h + 14), radius=radius + 2, fill=WARM_SHADOW)
    shadow_layer = shadow_layer.filter(ImageFilter.GaussianBlur(18))
    canvas.alpha_composite(shadow_layer)

    # Outer machined Double-Bezel shell
    overlay = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
    od = ImageDraw.Draw(overlay)
    outer_fill = accent if accent else BEZEL_OUTER
    od.rounded_rectangle((x, y, x + w, y + h), radius=radius, fill=outer_fill, outline=(255, 253, 248, 220), width=2)
    # Inner white frame
    ix, iy = x + bezel_pad, y + bezel_pad
    iw, ih = w - bezel_pad * 2, h - bezel_pad * 2
    ir = max(8, radius - bezel_pad)
    od.rounded_rectangle((ix, iy, ix + iw, iy + ih), radius=ir, fill=PAPER_CREAM)
    canvas.alpha_composite(overlay)

    # Clipped screenshot inside inner core
    cropped = cover_crop(img, iw, ih)
    mask = rounded_mask(iw, ih, ir)
    canvas.paste(cropped, (ix, iy), mask)


def draw_pill(
    canvas: Image.Image,
    xy: tuple[int, int],
    text: str,
    fnt: ImageFont.FreeTypeFont,
    bg: tuple[int, int, int, int],
    fg: tuple[int, int, int, int],
    pad_x: int = 20,
    pad_y: int = 10,
    outline: tuple[int, int, int, int] | None = None,
) -> tuple[int, int]:
    d = ImageDraw.Draw(canvas)
    bbox = d.textbbox((0, 0), text, font=fnt)
    tw, th = bbox[2] - bbox[0], bbox[3] - bbox[1]
    pw, ph = tw + pad_x * 2, th + pad_y * 2
    layer = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
    ld = ImageDraw.Draw(layer)
    ld.rounded_rectangle((xy[0], xy[1], xy[0] + pw, xy[1] + ph), radius=ph // 2, fill=bg, outline=outline, width=2 if outline else 0)
    canvas.alpha_composite(layer)
    d = ImageDraw.Draw(canvas)
    d.text((xy[0] + pad_x - bbox[0], xy[1] + pad_y - bbox[1]), text, font=fnt, fill=fg)
    return pw, ph


def draw_panel(canvas: Image.Image, box: tuple[int, int, int, int], radius: int = 24, fill=(255, 253, 248, 238), outline=(223, 209, 188, 255)) -> None:
    x, y, w, h = box
    shadow = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
    ImageDraw.Draw(shadow).rounded_rectangle((x + 2, y + 10, x + w + 2, y + h + 10), radius=radius, fill=(54, 34, 18, 36))
    canvas.alpha_composite(shadow.filter(ImageFilter.GaussianBlur(14)))
    layer = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
    ImageDraw.Draw(layer).rounded_rectangle((x, y, x + w, y + h), radius=radius, fill=fill, outline=outline, width=2)
    canvas.alpha_composite(layer)


def paste_mascot(canvas: Image.Image, name: str, pos: tuple[int, int], size: int) -> None:
    p = ART_DIR / f"mascot_{name}.png"
    if not p.exists():
        return
    m = Image.open(p).convert("RGBA").resize((size, size), Image.Resampling.LANCZOS)
    canvas.alpha_composite(m, pos)


def build_app_icons() -> None:
    master = Image.open(ART_DIR / "app_icon_master.png").convert("RGBA")
    # Play Store 512x512 hi-res PNG (square with clean rounded inner presentation)
    icon512 = master.resize((512, 512), Image.Resampling.LANCZOS)
    icon512.save(PLAY_DIR / "icon-512.png")

    # Windows multi-res .ico
    ico_path = ASSETS_ROOT / "Art" / "kreasiku.ico"
    icon512.save(ico_path, format="ICO", sizes=[(256, 256), (128, 128), (64, 64), (48, 48), (32, 32), (16, 16)])

    # Rounded PNG for Linux .desktop / macOS / README
    rounded512 = Image.new("RGBA", (512, 512), (0, 0, 0, 0))
    rounded512.paste(icon512, (0, 0), rounded_mask(512, 512, 112))
    rounded512.save(PLAY_DIR / "icon-512-rounded.png")
    print("OK: App icons (512x512 PNG + multi-res ICO)")


def build_playstore_feature_graphic() -> None:
    # Exact 1024x500 Google Play Feature Graphic
    bg = cover_crop(Image.open(ART_DIR / "playstore_feature_bg.png"), 1024, 500)
    # Soft sunlit warm paper scrim on left for razor-sharp typography legibility
    scrim = Image.new("RGBA", (1024, 500), (0, 0, 0, 0))
    sd = ImageDraw.Draw(scrim)
    for x in range(620):
        a = int(236 * max(0.0, 1.0 - (x / 620.0) ** 1.35))
        sd.line([(x, 0), (x, 500)], fill=(253, 251, 245, a))
    bg.alpha_composite(scrim)

    # Framed live Kampung Pelangi screenshot on the right
    shot = Image.open(SHOT_DIR / "02-kampung-pelangi.png")
    paste_double_bezel_image(bg, shot, (486, 56, 496, 326), radius=24, bezel_pad=7, accent=(255, 253, 248, 245))
    paste_mascot(bg, "kiki", (405, 286), 192)
    paste_mascot(bg, "jaka", (838, 288), 186)

    draw_pill(bg, (44, 48), "DUNIA IMAJINASI ANAK NUSANTARA", font_body_bold(14), (253, 236, 232, 245), TERRACOTTA, pad_x=16, pad_y=8, outline=(245, 195, 184, 255))
    d = ImageDraw.Draw(bg)
    d.text((44, 96), "Kreasiku", font=font_display(76), fill=INK_ESPRESSO)
    d.text((44, 188), "Imajinasi Tanpa Batas,\nKreasi Penuh Warna!", font=font_display(28), fill=TERRACOTTA)
    d.text((44, 272), "15 Studio Kreatif  |  Budaya Nusantara\n100% Offline & Aman untuk Anak 4-12 Thn", font=font_body_semi(17), fill=INK_COCOA)

    draw_pill(bg, (44, 344), "15 Studio Terbuka Bebas", font_body_bold(15), PANDAN, PAPER_CREAM, pad_x=18, pad_y=9)
    draw_pill(bg, (44, 428), "Dibuat oleh Ariana Mischa Fadhila - Syubadubin Studios", font_body_semi(13), (255, 253, 248, 235), INK_ESPRESSO, pad_x=14, pad_y=7, outline=(223, 209, 188, 255))

    bg.convert("RGB").save(PLAY_DIR / "feature-graphic-1024x500.png", optimize=True)
    print("OK: Play Store Feature Graphic (1024x500)")


def build_social_media_kit() -> None:
    promo_bg = Image.open(ART_DIR / "promo_marketing_bg.png")

    # 1. Instagram Feed Launch Hero (1080x1080)
    c1 = cover_crop(promo_bg, 1080, 1080)
    veil = Image.new("RGBA", (1080, 1080), (253, 251, 245, 150))
    c1.alpha_composite(veil)
    draw_pill(c1, (64, 54), "PELUNCURAN RESMI  |  SYUBADUBIN STUDIOS", font_body_bold(17), (253, 236, 232, 255), TERRACOTTA, pad_x=20, pad_y=10, outline=(245, 195, 184, 255))
    d = ImageDraw.Draw(c1)
    d.text((64, 114), "Kreasiku", font=font_display(96), fill=INK_ESPRESSO)
    d.text((64, 224), "Dunia Imajinasi Anak Nusantara", font=font_display(38), fill=TERRACOTTA)
    d.text((64, 282), "Melukis, membatik, congklak, origami, musik Nusantara & lainnya dalam 1 desa penuh warna!", font=font_body_semi(21), fill=INK_COCOA)

    shot_kp = Image.open(SHOT_DIR / "02-kampung-pelangi.png")
    paste_double_bezel_image(c1, shot_kp, (64, 342, 952, 545), radius=30, bezel_pad=10)
    paste_mascot(c1, "kiki", (20, 745), 255)
    paste_mascot(c1, "jaka", (810, 745), 255)

    draw_panel(c1, (220, 916, 640, 116), radius=24)
    d = ImageDraw.Draw(c1)
    d.text((254, 932), "15 Studio Terbuka Bebas  |  100% Offline & Aman Anak", font=font_body_bold(19), fill=PANDAN)
    d.text((254, 966), "Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios", font=font_body_semi(17), fill=INK_ESPRESSO)
    d.text((254, 996), "Desktop (Win / Mac / Linux) & Android  |  Bahasa ID & EN", font=font_body(15), fill=INK_COCOA)
    c1.convert("RGB").save(MKT_DIR / "01-ig-feed-launch.png", optimize=True)

    # 2. Instagram Carousel Slide 2: 4-Studio Bento Grid Showcase (1080x1080)
    c2 = cover_crop(promo_bg, 1080, 1080)
    c2.alpha_composite(Image.new("RGBA", (1080, 1080), (253, 251, 245, 200)))
    draw_pill(c2, (64, 48), "15 STUDIO KREATIF DALAM SATU APLIKASI", font_body_bold(17), (230, 246, 240, 255), PANDAN, pad_x=20, pad_y=9)
    d = ImageDraw.Draw(c2)
    d.text((64, 104), "Eksplorasi Tanpa Batas di Kampung Pelangi", font=font_display(44), fill=INK_ESPRESSO)

    cards = [
        ("03-rumah-lukis.png", "Rumah Lukis", "Kanvas Ajaib Hidup & 10 Kuas", TERRACOTTA, (64, 184)),
        ("04-studio-warna.png", "Studio Warna", "Pinisi, Borobudur & Komodo", MANGO, (556, 184)),
        ("05-lapangan-congklak.png", "Lapangan Nusantara", "Congklak, Layang-Layang & Gasing", PANDAN, (64, 588)),
        ("06-rumah-musik.png", "Rumah Musik", "Angklung, Gamelan & Suling", SKY_BLUE, (556, 588)),
    ]
    for fname, title, sub, acc, (bx, by) in cards:
        draw_panel(c2, (bx, by, 460, 382), radius=26)
        paste_double_bezel_image(c2, Image.open(SHOT_DIR / fname), (bx + 14, by + 14, 432, 266), radius=18, bezel_pad=5, accent=acc)
        d = ImageDraw.Draw(c2)
        d.text((bx + 22, by + 294), title, font=font_display(27), fill=INK_ESPRESSO)
        d.text((bx + 22, by + 332), sub, font=font_body_semi(17), fill=INK_COCOA)

    draw_pill(c2, (236, 998), "Dibuat oleh Ariana Mischa Fadhila - Syubadubin Studios", font_body_bold(18), INK_ESPRESSO, PAPER_CREAM, pad_x=26, pad_y=12)
    c2.convert("RGB").save(MKT_DIR / "02-ig-carousel-studios.png", optimize=True)

    # 3. Instagram Carousel Slide 3: Cross-Game Creation Magic (1080x1080)
    c3 = cover_crop(promo_bg, 1080, 1080)
    c3.alpha_composite(Image.new("RGBA", (1080, 1080), (253, 251, 245, 205)))
    draw_pill(c3, (64, 48), "FITUR UNGGULAN  |  JEMBATAN LINTAS-KREASI", font_body_bold(17), (252, 235, 241, 255), HIBISCUS, pad_x=20, pad_y=9)
    d = ImageDraw.Draw(c3)
    d.text((64, 104), "Lukis Batikmu, Pakai di Fashion Show!", font=font_display(46), fill=INK_ESPRESSO)
    d.text((64, 168), "Setiap karya anak di satu studio langsung hidup dan bisa dipakai di studio lainnya.", font=font_body_semi(20), fill=INK_COCOA)

    paste_double_bezel_image(c3, Image.open(SHOT_DIR / "07-sanggar-budaya.png"), (64, 224, 456, 294), radius=24, bezel_pad=7, accent=MANGO)
    draw_pill(c3, (80, 528), "1. Cipta Batik di Sanggar Budaya", font_body_bold(17), MANGO, PAPER_CREAM, pad_x=16, pad_y=8)

    paste_double_bezel_image(c3, Image.open(SHOT_DIR / "08-salon-boneka.png"), (560, 224, 456, 294), radius=24, bezel_pad=7, accent=HIBISCUS)
    draw_pill(c3, (576, 528), "2. Tampil di Panggung Fashion Show", font_body_bold(17), HIBISCUS, PAPER_CREAM, pad_x=16, pad_y=8)

    paste_double_bezel_image(c3, Image.open(SHOT_DIR / "09-galeri-karya.png"), (180, 594, 720, 386), radius=26, bezel_pad=8, accent=PANDAN)
    draw_pill(c3, (318, 996), "3. Simpan & Hubungkan di Galeri Karya", font_body_bold(18), PANDAN, PAPER_CREAM, pad_x=22, pad_y=10)
    paste_mascot(c3, "naya", (12, 740), 230)
    paste_mascot(c3, "bimo", (848, 745), 225)
    c3.convert("RGB").save(MKT_DIR / "03-ig-carousel-crossgame.png", optimize=True)

    # 4. Instagram Story / Reels / TikTok Vertical Poster (1080x1920)
    c4 = cover_crop(promo_bg, 1080, 1920)
    c4.alpha_composite(Image.new("RGBA", (1080, 1920), (253, 251, 245, 168)))
    draw_pill(c4, (240, 88), "DUNIA IMAJINASI ANAK NUSANTARA", font_body_bold(22), (253, 236, 232, 255), TERRACOTTA, pad_x=28, pad_y=13, outline=(245, 195, 184, 255))
    d = ImageDraw.Draw(c4)
    title_box = d.textbbox((0, 0), "Kreasiku", font=font_display(124))
    d.text(((1080 - (title_box[2] - title_box[0])) // 2, 166), "Kreasiku", font=font_display(124), fill=INK_ESPRESSO)
    sub = "Imajinasi Tanpa Batas, Kreasi Penuh Warna!"
    sb = d.textbbox((0, 0), sub, font=font_display(40))
    d.text(((1080 - (sb[2] - sb[0])) // 2, 316), sub, font=font_display(40), fill=TERRACOTTA)

    paste_double_bezel_image(c4, Image.open(SHOT_DIR / "02-kampung-pelangi.png"), (64, 412, 952, 540), radius=34, bezel_pad=10, accent=TERRACOTTA)
    paste_double_bezel_image(c4, Image.open(SHOT_DIR / "03-rumah-lukis.png"), (64, 988, 460, 294), radius=24, bezel_pad=7, accent=MANGO)
    paste_double_bezel_image(c4, Image.open(SHOT_DIR / "06-rumah-musik.png"), (556, 988, 460, 294), radius=24, bezel_pad=7, accent=SKY_BLUE)

    # 5 Mascots joyful parade row
    for idx, mname in enumerate(["kiki", "bimo", "naya", "lala", "jaka"]):
        paste_mascot(c4, mname, (48 + idx * 198, 1320), 210)

    draw_panel(c4, (74, 1554, 932, 278), radius=32)
    d = ImageDraw.Draw(c4)
    d.text((120, 1586), "15 Studio Kreatif Terbuka Bebas", font=font_display(38), fill=INK_ESPRESSO)
    d.text((120, 1642), "Lukis  |  Batik  |  Congklak  |  Origami  |  Angklung  |  Fashion Show", font=font_body_semi(23), fill=PANDAN)
    d.text((120, 1688), "100% Offline-First  |  Tanpa Iklan  |  Gerbang Orang Tua Aman", font=font_body_semi(21), fill=INK_COCOA)
    draw_pill(c4, (120, 1742), "Dibuat oleh Ariana Mischa Fadhila - Syubadubin Studios", font_body_bold(22), TERRACOTTA, PAPER_CREAM, pad_x=26, pad_y=14)
    c4.convert("RGB").save(MKT_DIR / "04-ig-story-reels.png", optimize=True)

    # 5. X / LinkedIn / GitHub Social Preview Banner (1600x900)
    c5 = cover_crop(promo_bg, 1600, 900)
    scrim = Image.new("RGBA", (1600, 900), (0, 0, 0, 0))
    sd = ImageDraw.Draw(scrim)
    for x in range(960):
        a = int(244 * max(0.0, 1.0 - (x / 960.0) ** 1.4))
        sd.line([(x, 0), (x, 900)], fill=(253, 251, 245, a))
    c5.alpha_composite(scrim)

    paste_double_bezel_image(c5, Image.open(SHOT_DIR / "02-kampung-pelangi.png"), (724, 68, 816, 482), radius=30, bezel_pad=9, accent=PAPER_CREAM)
    paste_double_bezel_image(c5, Image.open(SHOT_DIR / "05-lapangan-congklak.png"), (724, 578, 394, 248), radius=22, bezel_pad=6, accent=MANGO)
    paste_double_bezel_image(c5, Image.open(SHOT_DIR / "08-salon-boneka.png"), (1146, 578, 394, 248), radius=22, bezel_pad=6, accent=HIBISCUS)
    paste_mascot(c5, "kiki", (544, 595), 240)

    draw_pill(c5, (68, 72), "OPEN-ENDED CREATIVE SANDBOX  |  NUSANTARA", font_body_bold(18), (253, 236, 232, 255), TERRACOTTA, pad_x=22, pad_y=10)
    d = ImageDraw.Draw(c5)
    d.text((68, 136), "Kreasiku", font=font_display(108), fill=INK_ESPRESSO)
    d.text((68, 260), "Dunia Imajinasi Anak Nusantara", font=font_display(38), fill=TERRACOTTA)
    d.text((68, 328), "15 Studio Kreatif Terbuka Bebas\nCross-Game Creation & Sintesis Musik Nusantara\n100% Offline-First & Ramah Keluarga", font=font_body_semi(24), fill=INK_COCOA)
    draw_pill(c5, (68, 480), ".NET 10  +  Avalonia UI  +  Blitz.Net", font_body_bold(20), INK_ESPRESSO, PAPER_CREAM, pad_x=24, pad_y=12)
    draw_pill(c5, (68, 548), "Windows  |  macOS  |  Linux  |  Android", font_body_bold(19), PANDAN, PAPER_CREAM, pad_x=24, pad_y=12)

    draw_panel(c5, (68, 718, 520, 110), radius=22)
    d = ImageDraw.Draw(c5)
    d.text((94, 738), "SYUBADUBIN STUDIOS", font=font_body_bold(15), fill=MANGO)
    d.text((94, 764), "Dibuat oleh Ariana Mischa Fadhila", font=font_display(26), fill=INK_ESPRESSO)
    d.text((94, 798), "dari Syubadubin Studios  |  2026", font=font_body_semi(16), fill=INK_COCOA)
    c5.convert("RGB").save(MKT_DIR / "05-x-linkedin-banner.png", optimize=True)

    print("OK: All 5 Social Media Marketing visuals built in docs/marketing/")


def build_playstore_promo_screenshots() -> None:
    slides = [
        ("02-kampung-pelangi.png", "Jelajahi 15 Studio di Kampung Pelangi", "Semua lokasi terbuka bebas tanpa penguncian level!", TERRACOTTA),
        ("03-rumah-lukis.png", "Rumah Lukis & Kanvas Ajaib Hidup", "Kuas pelangi, glitter, simetri & gambar yang bisa bergerak!", MANGO),
        ("05-lapangan-congklak.png", "Permainan Tradisional Nusantara", "Mainkan Congklak, Layang-Layang, Gasing & Engklek!", PANDAN),
        ("06-rumah-musik.png", "Cipta Musik Angklung & Gamelan", "8 instrumen Nusantara nyata dengan sequencer & FFT!", SKY_BLUE),
        ("08-salon-boneka.png", "Lintas-Kreasi Batik ke Fashion Show", "Kain batik karyamu langsung tampil di panggung boneka!", HIBISCUS),
        ("10-credits-parade.png", "100% Offline, Aman Anak & Tanpa Iklan", "Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios", TERRACOTTA),
    ]

    for idx, (fname, title, sub, acc) in enumerate(slides, start=1):
        # 16:9 Phone/Desktop Store Promo (1920x1080)
        canvas = Image.new("RGBA", (1920, 1080), PAPER_CREAM)
        bg_soft = cover_crop(Image.open(ART_DIR / "promo_marketing_bg.png"), 1920, 1080)
        canvas.alpha_composite(bg_soft)
        canvas.alpha_composite(Image.new("RGBA", (1920, 1080), (253, 251, 245, 206)))

        d = ImageDraw.Draw(canvas)
        tb = d.textbbox((0, 0), title, font=font_display(56))
        d.text(((1920 - (tb[2] - tb[0])) // 2, 34), title, font=font_display(56), fill=INK_ESPRESSO)
        sb = d.textbbox((0, 0), sub, font=font_body_semi(26))
        d.text(((1920 - (sb[2] - sb[0])) // 2, 108), sub, font=font_body_semi(26), fill=INK_COCOA)

        paste_double_bezel_image(canvas, Image.open(SHOT_DIR / fname), (180, 166, 1560, 864), radius=34, bezel_pad=12, accent=acc)
        canvas.convert("RGB").save(PLAY_DIR / f"store-promo-16x9-0{idx}.png", optimize=True)

    print("OK: 6 Google Play Store 16:9 promotional screenshots built")


if __name__ == "__main__":
    build_app_icons()
    build_playstore_feature_graphic()
    build_social_media_kit()
    build_playstore_promo_screenshots()
