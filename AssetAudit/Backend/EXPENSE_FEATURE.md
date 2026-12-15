# Asset Expense Tracking — setup & reference

Records expenses against each asset, with a scanned bill (image/PDF) whose **party
name + amount + date are auto-recognised via OCR** (editable), and an asset-wise
dashboard that breaks spend into **discrete age buckets**:
`0–30d · 31–90d · 91–180d · 181–365d · 1–2y · 2–5y · 5–10y · 10y+`.

Runs on the existing Node backend + SQL DB, with capture & dashboard on **both**
the web portal and the Flutter app.

## Pieces

**Database** — `sql/expense_schema.sql` → table `AssetExpense`
(asset, date, party, amount, category, remark, bill path, OCR text, created-by).

**Backend (Node)** — bill images saved to `AssetAudit/uploads/bills/<year>/`,
served read-only at `/bills/...`; path stored in the DB.
- `expense/ocr.js` — Tesseract OCR + heuristics (party/amount/date).
- `expense/expenseRoutes.js` — routes, wired in `server.js`.

| Method | Route | Purpose |
|---|---|---|
| POST | `/api/expense/ocr` | Upload bill → store + **server OCR** → returns path + guesses (web) |
| POST | `/api/expense/upload` | Upload bill only, no OCR (mobile does OCR on-device) |
| POST | `/api/expense` | Save an expense |
| GET | `/api/expense/asset/:assetCode` | List an asset's expenses + total |
| DELETE | `/api/expense/:id` | Soft-delete |
| GET | `/api/expense/dashboard?locCode=&assetCode=` | Asset-wise bucket totals |

**Web** — `public/expense.html` (capture: load asset → scan bill → auto-fill →
save → list) and `public/expense-dashboard.html` (KPIs, bucket bar chart, asset×bucket table).

**Flutter** — `expense_capture_screen.dart` (camera/gallery → **ML Kit** on-device OCR
→ auto-fill → upload + save) and `expense_dashboard_screen.dart` (KPIs, bucket bars,
per-asset breakdown). Reached from the home menu; helpers in `ocr_parse.dart`, API in `api.dart`.

## Setup

1. **DB:** run `sql/expense_schema.sql` against `ASSET_DB`.
2. **Backend:** `npm install` (pulls `multer`, `tesseract.js`, `sharp` for image
   pre-processing, and `pdf-to-img` for scanned-PDF support), then restart `node server.js`.
   - Enhanced OCR: images are auto-oriented, upscaled, contrast-normalized and sharpened
     before recognition; scanned PDFs are rasterized and read; the parser understands
     month-name dates (e.g. `28-Mar-2025`) and skips the buyer ("PREM MOTORS") when
     guessing the supplier/party.
   - The `uploads/bills` folder is created automatically.
   - **Offline server?** Tesseract downloads `eng.traineddata` from a CDN on first use.
     For an air-gapped box, place `eng.traineddata` in a folder and set
     `TESSERACT_LANG_PATH=/path/to/langdata` in `.env`.
3. **Flutter:** `flutter pub get` (adds `image_picker`, `google_mlkit_text_recognition`, `intl`).

### Flutter platform notes (in addition to the camera perms already documented)
- **iOS** `Info.plist`: add `NSPhotoLibraryUsageDescription` (gallery). ML Kit needs
  iOS deployment target **15.5+** — set `platform :ios, '15.5'` in `ios/Podfile`.
- **Android**: `minSdkVersion 21+`. ML Kit adds ~few MB; to keep the model bundled set
  in `android/app/build.gradle` under `android { }` nothing extra is required, but you
  may add the play-services dependency auto-added by the plugin.

## How the buckets work

Each expense is placed by **age of the expense date** relative to today
(`DATEDIFF(day, ExpenseDate, today)`), non-overlapping:
`0–30, 31–90, 91–180, 181–365, 366–730 (1–2y), 731–1825 (2–5y), 1826–3650 (5–10y), >3650 (10y+)`.
The dashboard sums each asset's spend into these columns, with grand totals and a chart.

## OCR accuracy

On-device OCR is best-effort — the party name, amount and date are **pre-filled but
always editable** before saving. The amount picker prefers a number on a line mentioning
“total/grand total/net/payable”, else the largest money-like value; the party is the first
prominent non-heading line near the top of the bill.
