// ============================================================
//  Enhanced on-device OCR for scanned bills (server side).
//    - sharp: pre-process (auto-orient, grayscale, upscale,
//      contrast-normalize, sharpen) — big accuracy win on photos
//    - tesseract.js: recognise (persistent worker, PSM 6)
//    - scanned PDFs are rasterised first (pdf-to-img)
//  runOcr(filePath) -> raw text;  parseBill(text) -> {party, amount, date}
//  Extraction is best-effort; the UI lets the user confirm/edit.
// ============================================================
const fs = require("fs");
const path = require("path");
// NOTE: sharp / tesseract.js / pdf-to-img are loaded lazily inside the
// functions below, so a missing OCR package can never crash the server at
// startup — login, verify and expense-save keep working regardless.

const LANG_PATH = process.env.TESSERACT_LANG_PATH || undefined;

// ---- persistent Tesseract worker ----
let _worker = null;
async function getWorker() {
  if (!_worker) {
    const { createWorker } = require("tesseract.js");
    _worker = await createWorker("eng", 1, LANG_PATH ? { langPath: LANG_PATH } : undefined);
    try { await _worker.setParameters({ tessedit_pageseg_mode: "6" }); } catch (_) {}
  }
  return _worker;
}

// ---- image pre-processing ----
async function preprocess(input) {
  try {
    const sharp = require("sharp");
    const img = sharp(input, { failOn: "none" }).rotate(); // honour EXIF orientation
    const meta = await img.metadata();
    let pipe = img.grayscale().normalize().sharpen();
    if ((meta.width || 0) < 1800) pipe = pipe.resize({ width: 1800 }); // upscale small photos
    // Stamp 300dpi metadata so Tesseract doesn't warn "Invalid resolution".
    return await pipe.withMetadata({ density: 300 }).png().toBuffer();
  } catch (_) {
    // if sharp can't handle it, fall back to the raw bytes/path
    return Buffer.isBuffer(input) ? input : fs.readFileSync(input);
  }
}

async function ocrBuffer(buf) {
  const pre = await preprocess(buf);
  const worker = await getWorker();
  const { data } = await worker.recognize(pre);
  return data.text || "";
}

async function runOcr(filePath) {
  const ext = path.extname(filePath).toLowerCase();
  if (ext === ".pdf") {
    // rasterise scanned PDF pages, OCR up to the first 2 pages
    const { pdf } = await import("pdf-to-img");
    const doc = await pdf(filePath, { scale: 2.5 });
    let text = "", n = 0;
    for await (const page of doc) {
      text += "\n" + (await ocrBuffer(page));
      if (++n >= 2) break;
    }
    return text;
  }
  return ocrBuffer(fs.readFileSync(filePath));
}

// ============================================================
//  Parsing helpers
// ============================================================
const KW_SKIP = /(tax invoice|invoice|bill of supply|bill|receipt|gstin|gst no|estimate|quotation|cash memo|original|duplicate|customer copy)/i;
const KW_TOTAL = /(grand\s*total|total\s*amount\s*after\s*tax|net\s*(amount|payable)|total\s*(amount|payable|due)?|amount\s*payable|payable)/i;
const KW_BUYER = /(prem\s*motors|buyer|bill\s*to|ship\s*to|consignee|state\s*name|dispatch|delivery|party\s*mob)/i;
const BIZ = /\b(enterprises?|traders?|trading|industr(y|ies)|agenc(y|ies)|stores?|pvt|ltd|llp|company|corporation|print|care|services?|solutions?|automobiles?|electricals?|electronics|sales|marketing|spares?|consumables?)\b/i;

const MON = { jan:1, feb:2, mar:3, apr:4, may:5, jun:6, jul:7, aug:8, sep:9, oct:10, nov:11, dec:12 };
const _two = (y) => (String(y).length === 2 ? "20" + y : String(y));
function _valid(d, m, y) {
  d = +d; m = +m; y = +_two(y);
  if (d >= 1 && d <= 31 && m >= 1 && m <= 12 && y >= 2000 && y <= 2099)
    return `${y}-${String(m).padStart(2, "0")}-${String(d).padStart(2, "0")}`;
  return null;
}
function toNumber(s) { const n = parseFloat(String(s).replace(/[^0-9.]/g, "")); return isNaN(n) ? null : n; }
function clean(s) { return s.replace(/^[^A-Za-z0-9]+/, "").replace(/\s{2,}/g, " ").trim().slice(0, 200); }

// A parsed date is only accepted if it's plausible for a bill:
// not in the future (beyond tomorrow) and not older than ~10 years.
function _plausible(iso) {
  const t = Date.parse(iso);
  if (isNaN(t)) return null;
  const now = Date.now();
  if (t > now + 86400000) return null;                    // future date -> misread
  if (t < now - 10 * 365 * 86400000) return null;         // ancient -> misread
  return iso;
}

function _datesIn(s) {
  const out = [];
  let m;
  // NOTE: (?<!\d) instead of \b — OCR often glues the label to the value
  // ("Date2-03-2026"), and \b does not separate a letter from a digit.
  // 28-Mar-2025 / 28 Mar 25 / 5 March 2025
  const re1 = /(?<!\d)(\d{1,2})[\s\-\/.]+([A-Za-z]{3,9})[\s\-\/.]+(\d{2,4})(?!\d)/g;
  while ((m = re1.exec(s))) { const mo = MON[m[2].slice(0, 3).toLowerCase()]; if (mo) { const r = _plausible(_valid(m[1], mo, m[3]) || ""); if (r) out.push(r); } }
  // Mar 28, 2025
  const re2 = /([A-Za-z]{3,9})[\s\-\/.]+(\d{1,2}),?[\s\-\/.]+(\d{2,4})(?!\d)/g;
  while ((m = re2.exec(s))) { const mo = MON[m[1].slice(0, 3).toLowerCase()]; if (mo) { const r = _plausible(_valid(m[2], mo, m[3]) || ""); if (r) out.push(r); } }
  // 28/03/2025 · 28-03-25  (also try month-first as fallback)
  const re3 = /(?<!\d)(\d{1,2})[\-\/.](\d{1,2})[\-\/.](\d{2,4})(?!\d)/g;
  while ((m = re3.exec(s))) {
    const a = _plausible(_valid(m[1], m[2], m[3]) || "");
    if (a) out.push(a);
    else { const b = _plausible(_valid(m[2], m[1], m[3]) || ""); if (b) out.push(b); }
  }
  // 2025-03-28
  const re4 = /(?<!\d)(\d{4})[\-\/.](\d{1,2})[\-\/.](\d{1,2})(?!\d)/g;
  while ((m = re4.exec(s))) { const r = _plausible(_valid(m[3], m[2], m[1]) || ""); if (r) out.push(r); }
  return out;
}

function guessDate(text) {
  const lines = text.split(/\r?\n/);
  const kw = /(invoice\s*date|bill\s*date|dated|date|dt\.?)/i;
  // 1) date on a keyword line, or on the next 1-2 lines (label above value)
  for (let i = 0; i < lines.length; i++) {
    if (!kw.test(lines[i])) continue;
    const windowTxt = [lines[i], lines[i + 1] || "", lines[i + 2] || ""].join("\n");
    const ds = _datesIn(windowTxt);
    if (ds.length) return ds[0];
  }
  // 2) any plausible date anywhere (most recent wins — bills are usually recent)
  const all = _datesIn(text);
  if (all.length) return all.sort().reverse()[0];
  return null;
}

// ---- amount in words ("One Thousand Seven Hundred Seventy Only") ----
const W_UNITS = { zero:0, one:1, two:2, three:3, four:4, five:5, six:6, seven:7, eight:8, nine:9,
  ten:10, eleven:11, twelve:12, thirteen:13, fourteen:14, fifteen:15, sixteen:16, seventeen:17,
  eighteen:18, nineteen:19, twenty:20, thirty:30, forty:40, fourty:40, fifty:50, sixty:60,
  seventy:70, eighty:80, ninety:90 };
const W_SCALE = { hundred:100, thousand:1000, lakh:100000, lac:100000, lakhs:100000, crore:10000000, crores:10000000 };

function wordsToNumber(str) {
  const words = str.toLowerCase().replace(/[^a-z\s]/g, " ").split(/\s+/).filter(Boolean);
  let total = 0, cur = 0, seen = false;
  for (const w of words) {
    if (w in W_UNITS) { cur += W_UNITS[w]; seen = true; }
    else if (w === "hundred") { cur = (cur || 1) * 100; seen = true; }
    else if (w in W_SCALE && w !== "hundred") { total += (cur || 1) * W_SCALE[w]; cur = 0; seen = true; }
    else if (["and", "only", "rupees", "rupee", "inr", "rs", "paise"].includes(w)) continue;
    else if (seen) break;   // stop at the first unrelated word after the number
  }
  const v = total + cur;
  return seen && v > 0 ? v : null;
}

function amountFromWords(text) {
  // look at lines mentioning "in words" / "rupees ... only" / "amount chargeable"
  const lines = text.split(/\r?\n/);
  for (let i = 0; i < lines.length; i++) {
    if (/(in\s*words|amount\s*chargeable|rupees)/i.test(lines[i]) || /\bonly\b/i.test(lines[i])) {
      const windowTxt = [lines[i], lines[i + 1] || ""].join(" ");
      const v = wordsToNumber(windowTxt);
      if (v != null && v >= 10) return v;
    }
  }
  return null;
}

// On total lines, OCR often reads digits as letters (6250 -> "62SO").
// Normalize common confusions ONLY when adjacent to digits; iterate so
// letter runs collapse ("62SO" -> "62S0" -> "6250").
function digitFix(s) {
  const map = { O: "0", o: "0", I: "1", l: "1", S: "5", B: "8" };
  let prev = null;
  while (prev !== s) {
    prev = s;
    s = s.replace(/(?<=\d)[OoIlSB]|[OoIlSB](?=\d)/g, (c) => map[c] || c);
  }
  return s;
}

function guessAmount(text) {
  const lines = text.split(/\r?\n/);
  // comma-grouped (1,770.00) OR plain 1-6 digit integers/decimals (6250, 1770.00).
  // (?<![A-Za-z]) rejects numbers glued to letters (IFSC/GSTIN codes like CBINO283335).
  const moneyRe = /(?<![A-Za-z0-9])(?:₹|rs\.?|inr)?\s*([0-9]{1,3}(?:,[0-9]{2,3})+(?:\.[0-9]{1,2})?|[0-9]{1,6}(?:\.[0-9]{1,2})?)(?![0-9])/gi;
  const grab = (s) => { const out = []; let m; while ((m = moneyRe.exec(s))) { const v = toNumber(m[1]); if (v != null) out.push(v); } moneyRe.lastIndex = 0; return out; };

  // 1) numbers on a total-keyword line OR the next line (label above value).
  //    Strip 7+ digit runs (phones/accounts/IFSC) so they can't be mistaken.
  const prep = (s) => digitFix(s).replace(/\d{7,}/g, " ");
  let best = null;
  for (let i = 0; i < lines.length; i++) {
    if (!KW_TOTAL.test(lines[i])) continue;
    const vals = [...grab(prep(lines[i])), ...grab(prep(lines[i + 1] || ""))];
    for (const v of vals) if (best == null || v > best) best = v;
  }

  // 2) amount written in words — often survives bad scans better than digits
  const words = amountFromWords(text);
  if (words != null) {
    // words win when digits are missing or wildly different (misread digits)
    if (best == null) return words;
    const ratio = best > words ? best / words : words / best;
    if (ratio > 1.15) return words;   // digits disagree with words -> trust words
    return best;
  }
  if (best != null) return best;

  // 3) fallback: the largest money-looking number anywhere — but first strip
  //    phone/account/GSTIN digit runs (7+ digits) so they can't win.
  const cleaned = text.replace(/\d{7,}/g, " ");
  let m, any = null;
  while ((m = moneyRe.exec(cleaned))) { const v = toNumber(m[1]); if (v != null && (any == null || v > any)) any = v; }
  return any;
}

const KW_TAGLINE = /(deals?\s*in|dealer\s*(of|in)|authori[sz]ed|specialist|all\s*kinds?|suppliers?\s*of|works?:|regd|mfrs?\.?|manufacturer)/i;

function cleanParty(s) {
  let out = clean(s);
  // cut trailing document words that OCR merges onto the name line
  out = out.replace(/\s*(tax\s*invoice|invoice\s*no\.?.*|bill\s*no\.?.*|gstin.*|estimate.*)$/i, "").trim();
  return out || null;
}

function guessParty(text) {
  const lines = text.split(/\r?\n/).map((l) => l.trim()).filter(Boolean);
  const ok = (ln) => {
    if (ln.length < 4) return false;
    if (KW_BUYER.test(ln)) return false;          // skip buyer / our own company
    if (KW_TAGLINE.test(ln)) return false;        // skip "Deals in: ..." tagline lines
    if (/[gs]stin|udyam|msme|pan\s*no/i.test(ln)) return false; // GSTIN/registration lines (incl. OCR misreads)
    if (/\d{7,}/.test(ln)) return false;          // phone / registration numbers
    const letters = (ln.match(/[A-Za-z]/g) || []).length;
    const digits = (ln.match(/[0-9]/g) || []).length;
    if (digits > letters) return false;
    if (/^[\W_]+$/.test(ln)) return false;
    // gibberish gate: too many symbols, or mostly tiny fragments -> OCR noise
    const symbols = (ln.match(/[^A-Za-z0-9\s]/g) || []).length;
    if (symbols / ln.length > 0.18) return false;
    const words = ln.split(/\s+/).filter(Boolean);
    const longWords = words.filter((w) => /[A-Za-z]{4,}/.test(w)).length;
    if (longWords < Math.max(1, Math.floor(words.length / 3))) return false;
    return true;
  };
  const upperRatio = (ln) => {
    const letters = ln.match(/[A-Za-z]/g) || [];
    if (!letters.length) return 0;
    return letters.filter((c) => c === c.toUpperCase()).length / letters.length;
  };
  const cands = [];
  // pass 1: business-name keywords (Enterprises/Traders/Print/Care/Pvt/Ltd...)
  for (const ln of lines.slice(0, 18)) if (ok(ln) && BIZ.test(ln)) cands.push(ln);
  // prefer the candidate that LOOKS like a printed name (mostly capitals, short)
  if (cands.length) {
    cands.sort((a, b) => (upperRatio(b) - upperRatio(a)) || (a.length - b.length));
    const best = cleanParty(cands[0]);
    if (best) return best;
  }
  // pass 2: first prominent non-heading line near the top
  for (const ln of lines.slice(0, 8)) if (ok(ln) && !KW_SKIP.test(ln)) { const c = cleanParty(ln); if (c) return c; }
  return null;
}

function parseBill(text) {
  return { party: guessParty(text), amount: guessAmount(text), date: guessDate(text) };
}

module.exports = { runOcr, parseBill };
