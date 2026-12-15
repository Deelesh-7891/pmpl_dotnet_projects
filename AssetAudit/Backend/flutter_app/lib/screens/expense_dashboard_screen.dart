import "package:flutter/material.dart";
import "package:intl/intl.dart";
import "../api.dart";
import "../theme.dart";
import "expense_capture_screen.dart";

class ExpenseDashboardScreen extends StatefulWidget {
  const ExpenseDashboardScreen({super.key});
  @override
  State<ExpenseDashboardScreen> createState() => _ExpenseDashboardScreenState();
}

class _ExpenseDashboardScreenState extends State<ExpenseDashboardScreen> {
  final _loc = TextEditingController();
  final _asset = TextEditingController();
  bool _loading = true;
  String? _error;
  List<Map<String, dynamic>> _buckets = [];
  List<Map<String, dynamic>> _rows = [];
  Map<String, dynamic> _totals = {};
  int _entries = 0;

  final _inr = NumberFormat.currency(locale: "en_IN", symbol: "₹", decimalDigits: 0);

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    setState(() { _loading = true; _error = null; });
    try {
      final d = await Api.expenseDashboard(locCode: _loc.text.trim(), assetCode: _asset.text.trim());
      setState(() {
        _buckets = ((d["buckets"] as List?) ?? []).map((e) => (e as Map).cast<String, dynamic>()).toList();
        _rows = ((d["rows"] as List?) ?? []).map((e) => (e as Map).cast<String, dynamic>()).toList();
        _totals = (d["totals"] as Map?)?.cast<String, dynamic>() ?? {};
        _entries = (d["entries"] as num?)?.toInt() ?? 0;
        _loading = false;
      });
    } catch (e) {
      setState(() { _error = e.toString(); _loading = false; });
    }
  }

  double _n(dynamic v) => (v as num?)?.toDouble() ?? 0;

  @override
  Widget build(BuildContext context) {
    final grand = _n(_totals["total"]);
    return Scaffold(
      appBar: AppBar(
        title: const Text("Expense dashboard"),
        actions: [
          IconButton(icon: const Icon(Icons.add), tooltip: "Add expense",
            onPressed: () => Navigator.push(context, MaterialPageRoute(builder: (_) => const ExpenseCaptureScreen())).then((_) => _load())),
        ],
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : ListView(padding: const EdgeInsets.all(16), children: [
              _card(Row(children: [
                Expanded(child: TextField(controller: _loc, decoration: const InputDecoration(labelText: "Location", isDense: true))),
                const SizedBox(width: 8),
                Expanded(child: TextField(controller: _asset, decoration: const InputDecoration(labelText: "Asset", isDense: true))),
                const SizedBox(width: 8),
                FilledButton(onPressed: _load, child: const Text("Load")),
              ])),
              if (_error != null)
                Container(padding: const EdgeInsets.all(11), decoration: BoxDecoration(color: const Color(0xFFFDECEA), borderRadius: BorderRadius.circular(10)),
                  child: Text(_error!, style: const TextStyle(color: AppColors.issue))),
              Row(children: [
                _kpi(_inr.format(grand), "Total spend", AppColors.teal),
                _kpi("${_rows.length}", "Assets", Colors.black87),
                _kpi("$_entries", "Entries", AppColors.teal2),
              ]),
              const SizedBox(height: 6),
              _card(Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                const Text("Spend by age bucket", style: TextStyle(fontWeight: FontWeight.w700)),
                const SizedBox(height: 10),
                ..._buckets.map((b) {
                  final v = _n(_totals[b["key"]]);
                  final frac = grand > 0 ? v / grand : 0.0;
                  return Padding(padding: const EdgeInsets.symmetric(vertical: 5), child: Row(children: [
                    SizedBox(width: 62, child: Text(b["label"].toString(), style: const TextStyle(fontSize: 12.5))),
                    Expanded(child: ClipRRect(borderRadius: BorderRadius.circular(5),
                      child: LinearProgressIndicator(value: frac, minHeight: 9, backgroundColor: const Color(0xFFEEF1F6), color: AppColors.teal))),
                    SizedBox(width: 78, child: Text(_inr.format(v), textAlign: TextAlign.right, style: const TextStyle(fontSize: 12.5))),
                  ]));
                }),
              ])),
              const Padding(padding: EdgeInsets.only(top: 4, bottom: 8), child: Text("Asset-wise", style: TextStyle(fontSize: 16, fontWeight: FontWeight.w700))),
              if (_rows.isEmpty) const Padding(padding: EdgeInsets.all(8), child: Text("No expenses recorded.", style: TextStyle(color: AppColors.muted))),
              ..._rows.map(_assetCard),
            ]),
    );
  }

  Widget _assetCard(Map<String, dynamic> r) {
    final chips = _buckets.where((b) => _n(r[b["key"]]) > 0)
        .map((b) => "${b["label"]}: ${_inr.format(_n(r[b["key"]]))}").toList();
    return Card(
      elevation: 0,
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12), side: const BorderSide(color: Color(0xFFE3E8EF))),
      child: ListTile(
        title: Text("${r["AssetCode"]}", style: const TextStyle(fontWeight: FontWeight.w700)),
        subtitle: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
          if ((r["AssetDescription"] ?? "").toString().isNotEmpty) Text("${r["AssetDescription"]}", style: const TextStyle(color: AppColors.muted)),
          const SizedBox(height: 4),
          Wrap(spacing: 6, runSpacing: 4, children: chips.map((c) => Container(
            padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 2),
            decoration: BoxDecoration(color: const Color(0xFFEFF5F6), borderRadius: BorderRadius.circular(20)),
            child: Text(c, style: const TextStyle(fontSize: 11, color: AppColors.teal)),
          )).toList()),
        ]),
        trailing: Text(_inr.format(_n(r["total"])), style: const TextStyle(fontWeight: FontWeight.w700)),
        onTap: () => Navigator.push(context, MaterialPageRoute(
            builder: (_) => ExpenseCaptureScreen(assetCode: r["AssetCode"].toString()))).then((_) => _load()),
      ),
    );
  }

  Widget _kpi(String n, String l, Color c) => Expanded(
      child: Container(
        margin: const EdgeInsets.symmetric(horizontal: 4, vertical: 6),
        padding: const EdgeInsets.symmetric(vertical: 14),
        decoration: BoxDecoration(color: Colors.white, borderRadius: BorderRadius.circular(12), border: Border.all(color: const Color(0xFFE3E8EF))),
        child: Column(children: [
          Text(n, style: TextStyle(fontSize: 18, fontWeight: FontWeight.w700, color: c)),
          const SizedBox(height: 2),
          Text(l, style: const TextStyle(fontSize: 11, color: AppColors.muted)),
        ]),
      ));

  Widget _card(Widget child) => Card(
      elevation: 0,
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(14), side: const BorderSide(color: Color(0xFFE3E8EF))),
      child: Padding(padding: const EdgeInsets.all(14), child: child));
}
