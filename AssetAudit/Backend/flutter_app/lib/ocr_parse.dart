/// Heuristic parsing of OCR text from a scanned bill.
/// Mirrors the server-side logic (expense/ocr.js): month-name dates,
/// buyer/self skipping for party, total-line amount.
class BillGuess {
  final String? party;
  final double? amount;
  final String? date; // yyyy-MM-dd
  BillGuess({this.party, this.amount, this.date});
}

final _kwSkip = RegExp(
    r'(tax invoice|invoice|bill of supply|bill|receipt|gstin|gst no|estimate|quotation|cash memo|original|duplicate|customer copy)',
    caseSensitive: false);
final _kwTotal = RegExp(
    r'(grand\s*total|total\s*amount\s*after\s*tax|net\s*(amount|payable)|total\s*(amount|payable|due)?|amount\s*payable|payable)',
    caseSensitive: false);
final _kwBuyer = RegExp(
    r'(prem\s*motors|buyer|bill\s*to|ship\s*to|consignee|state\s*name|dispatch|delivery|party\s*mob)',
    caseSensitive: false);
final _biz = RegExp(
    r'\b(enterprises?|traders?|trading|industr(y|ies)|agenc(y|ies)|stores?|pvt|ltd|llp|company|corporation|print|care|services?|solutions?|automobiles?|electricals?|electronics|sales|marketing|spares?|consumables?)\b',
    caseSensitive: false);
final _money = RegExp(
    r'(?:₹|rs\.?|inr)?\s*([0-9]{1,3}(?:,[0-9]{2,3})*(?:\.[0-9]{1,2})?|[0-9]+\.[0-9]{2})',
    caseSensitive: false);

const _mon = {
  "jan": 1, "feb": 2, "mar": 3, "apr": 4, "may": 5, "jun": 6,
  "jul": 7, "aug": 8, "sep": 9, "oct": 10, "nov": 11, "dec": 12
};

String _two(String y) => y.length == 2 ? "20$y" : y;
String? _valid(String dd, int m, String yy) {
  final d = int.tryParse(dd), y = int.tryParse(_two(yy));
  if (d == null || y == null) return null;
  if (d >= 1 && d <= 31 && m >= 1 && m <= 12 && y >= 2000 && y <= 2099) {
    return "$y-${m.toString().padLeft(2, '0')}-${d.toString().padLeft(2, '0')}";
  }
  return null;
}

double? _toNum(String s) => double.tryParse(s.replaceAll(RegExp(r'[^0-9.]'), ''));
String _clean(String s) => s.replaceAll(RegExp(r'^[^A-Za-z0-9]+'), '').replaceAll(RegExp(r'\s{2,}'), ' ').trim();

String? _guessDate(String text) {
  final lines = text.split(RegExp(r'\r?\n'));
  final near = lines.where((l) => RegExp(r'(invoice\s*date|bill\s*date|dated|date|dt\.?)', caseSensitive: false).hasMatch(l));
  final scan = [...near, text];
  for (final s in scan) {
    var m = RegExp(r'\b(\d{1,2})[\s\-\/.]+([A-Za-z]{3,9})[\s\-\/.]+(\d{2,4})\b').firstMatch(s);
    if (m != null) { final mo = _mon[m.group(2)!.substring(0, 3).toLowerCase()]; if (mo != null) { final r = _valid(m.group(1)!, mo, m.group(3)!); if (r != null) return r; } }
    m = RegExp(r'\b([A-Za-z]{3,9})[\s\-\/.]+(\d{1,2}),?[\s\-\/.]+(\d{2,4})\b').firstMatch(s);
    if (m != null) { final mo = _mon[m.group(1)!.substring(0, 3).toLowerCase()]; if (mo != null) { final r = _valid(m.group(2)!, mo, m.group(3)!); if (r != null) return r; } }
    m = RegExp(r'\b(\d{1,2})[\-\/.](\d{1,2})[\-\/.](\d{2,4})\b').firstMatch(s);
    if (m != null) { final r = _valid(m.group(1)!, int.parse(m.group(2)!), m.group(3)!); if (r != null) return r; }
    m = RegExp(r'\b(\d{4})[\-\/.](\d{1,2})[\-\/.](\d{1,2})\b').firstMatch(s);
    if (m != null) { final r = _valid(m.group(3)!, int.parse(m.group(2)!), m.group(1)!); if (r != null) return r; }
  }
  return null;
}

const _wUnits = {
  "zero":0,"one":1,"two":2,"three":3,"four":4,"five":5,"six":6,"seven":7,"eight":8,"nine":9,
  "ten":10,"eleven":11,"twelve":12,"thirteen":13,"fourteen":14,"fifteen":15,"sixteen":16,
  "seventeen":17,"eighteen":18,"nineteen":19,"twenty":20,"thirty":30,"forty":40,"fourty":40,
  "fifty":50,"sixty":60,"seventy":70,"eighty":80,"ninety":90
};
const _wScale = {"thousand":1000,"lakh":100000,"lac":100000,"lakhs":100000,"crore":10000000,"crores":10000000};

double? wordsToNumber(String str) {
  final words = str.toLowerCase().replaceAll(RegExp(r'[^a-z\s]'), ' ').split(RegExp(r'\s+')).where((w) => w.isNotEmpty);
  num total = 0, cur = 0; var seen = false;
  for (final w in words) {
    if (_wUnits.containsKey(w)) { cur += _wUnits[w]!; seen = true; }
    else if (w == "hundred") { cur = (cur == 0 ? 1 : cur) * 100; seen = true; }
    else if (_wScale.containsKey(w)) { total += (cur == 0 ? 1 : cur) * _wScale[w]!; cur = 0; seen = true; }
    else if (["and","only","rupees","rupee","inr","rs","paise"].contains(w)) { continue; }
    else if (seen) { break; }
  }
  final v = (total + cur).toDouble();
  return seen && v > 0 ? v : null;
}

double? _amountFromWords(String text) {
  final lines = text.split(RegExp(r'\r?\n'));
  for (var i = 0; i < lines.length; i++) {
    if (RegExp(r'(in\s*words|amount\s*chargeable|rupees)', caseSensitive: false).hasMatch(lines[i]) ||
        RegExp(r'\bonly\b', caseSensitive: false).hasMatch(lines[i])) {
      final win = "${lines[i]} ${i + 1 < lines.length ? lines[i + 1] : ""}";
      final v = wordsToNumber(win);
      if (v != null && v >= 10) return v;
    }
  }
  return null;
}

double? _guessAmount(String text) {
  final lines = text.split(RegExp(r'\r?\n'));
  double? best;
  // total-keyword line OR the next line (label above value)
  for (var i = 0; i < lines.length; i++) {
    if (!_kwTotal.hasMatch(lines[i])) continue;
    final win = "${lines[i]} ${i + 1 < lines.length ? lines[i + 1] : ""}";
    for (final m in _money.allMatches(win)) {
      final v = _toNum(m.group(1)!);
      if (v != null && (best == null || v > best)) best = v;
    }
  }
  // amount in words — survives bad scans better than digits
  final words = _amountFromWords(text);
  if (words != null) {
    if (best == null) return words;
    final ratio = best! > words ? best! / words : words / best!;
    if (ratio > 1.15) return words;
    return best;
  }
  if (best != null) return best;
  for (final m in _money.allMatches(text)) { final v = _toNum(m.group(1)!); if (v != null && (best == null || v > best)) best = v; }
  return best;
}

bool _ok(String ln) {
  if (ln.length < 4) return false;
  if (_kwBuyer.hasMatch(ln)) return false;
  final letters = RegExp(r'[A-Za-z]').allMatches(ln).length;
  final digits = RegExp(r'[0-9]').allMatches(ln).length;
  if (digits > letters) return false;
  if (RegExp(r'^[\W_]+$').hasMatch(ln)) return false;
  return true;
}

String? _guessParty(String text) {
  final lines = text.split(RegExp(r'\r?\n')).map((l) => l.trim()).where((l) => l.isNotEmpty).toList();
  for (final ln in lines.take(18)) { if (_ok(ln) && _biz.hasMatch(ln)) return _clean(ln); }
  for (final ln in lines.take(8)) { if (_ok(ln) && !_kwSkip.hasMatch(ln)) return _clean(ln); }
  return null;
}

BillGuess parseBill(String text) =>
    BillGuess(party: _guessParty(text), amount: _guessAmount(text), date: _guessDate(text));
