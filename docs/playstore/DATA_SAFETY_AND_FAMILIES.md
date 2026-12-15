# Google Play Console — Data Safety, Families Policy & Publication Checklist

> **Package ID:** `com.syubadubinstudios.kreasiku`  
> **App Name:** Kreasiku: Dunia Imajinasi Anak Nusantara  
> **Creator:** Ariana Mischa Fadhila — Syubadubin Studios

---

## 1. Visual Assets Checklist (`docs/playstore/assets/`)

| Requirement | Spec | File in Repo | Status |
|---|---|---|---|
| **App Icon** | `512 × 512` PNG (32-bit, no alpha transparency issues) | `docs/playstore/assets/icon-512.png` | Ready |
| **Feature Graphic** | `1024 × 500` PNG/JPEG | `docs/playstore/assets/feature-graphic-1024x500.png` | Ready |
| **Phone / 16:9 Promo Screenshots** | Min 2, max 8 (`1920 × 1080`) | `docs/playstore/assets/store-promo-16x9-01..06.png` | Ready |
| **Real Android Tablet Screenshots** | Captured live from Huawei MatePad `AGS6-W09` (`1920 × 1200`) | `docs/playstore/assets/device/*.png` | Captured during deploy |
| **Signed App Bundle (`.aab`)** | Release-signed, `minSdk 24`, `targetSdk 36` | `releases/Kreasiku-v1.0.0-android.aab` | Ready |
| **Signed Sideload APK (`.apk`)** | Release-signed for direct testing & GitHub Release | `releases/Kreasiku-v1.0.0-android.apk` | Ready |

---

## 2. Google Play Data Safety Form Answers

| Question | Exact Answer |
|---|---|
| Does your app collect or share any of the required user data types? | **No** |
| Is all of the user data collected by your app encrypted in transit? | *N/A — zero data transmitted; 100% offline local app* |
| Android Permissions requested | **None** (zero internet, camera, microphone, location, or contacts permissions requested!) |
| Local storage | Creations (PNG + JSON metadata) stored exclusively inside app-private local storage; optional manual PNG export guarded behind Parent Gate. |

---

## 3. Target Audience & Families Policy Declaration

- **Target age groups:** `5 and under`, `6–8`, `9–12` (primarily designed for children **4–12**).
- **Appeal to children:** Yes — meets all **Google Play Families Policy** requirements:
  - Zero third-party ad SDKs or analytics SDKs.
  - Zero social / public chat / user-to-user messaging.
  - Zero external unguarded links (settings & export protected behind **Parent Gate** multiplication challenge).
  - Privacy Policy URL required -> host [`docs/playstore/privacy-policy.html`](privacy-policy.html) via GitHub Pages:  
    `https://syubadubinstudios.github.io/Kreasiku/playstore/privacy-policy.html` (or raw/docs GitHub Pages URL).

---

## 4. Content Rating (IARC) Expected Result

- Violence: **None**
- Fear / Horror: **None**
- Sexuality / Language / Gambling / Controlled Substances: **None**
- User Interaction / Sharing Location / Digital Purchases: **None**
- **Result:** **ESRB Everyone (E)** · **PEGI 3** · **IARC 3+** · **IGRS 3+ (Indonesia)**

---

## 5. Signing & Upload Instructions

1. In Google Play Console, create app **Kreasiku: Dunia Anak Nusantara** (`com.syubadubinstudios.kreasiku`).
2. Enable **Play App Signing** (recommended by Google Play).
3. Upload `Kreasiku-v1.0.0-android.aab` to Internal Testing / Closed Testing / Production track.
4. Keep your release upload keystore (`syubadubin-kreasiku.keystore`) backed up securely offline (never commit private keystores to Git).
5. Upload `icon-512.png`, `feature-graphic-1024x500.png`, `store-promo-16x9-01..06.png`, and `device/*.png` screenshots.
6. Copy listing text from [`PLAY_STORE_LISTING_ID.md`](PLAY_STORE_LISTING_ID.md) and [`PLAY_STORE_LISTING_EN.md`](PLAY_STORE_LISTING_EN.md).
