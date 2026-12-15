import "package:flutter/material.dart";
import "../api.dart";
import "../theme.dart";

class AdminScreen extends StatefulWidget {
  const AdminScreen({super.key});
  @override
  State<AdminScreen> createState() => _AdminScreenState();
}

class _AdminScreenState extends State<AdminScreen> {
  @override
  Widget build(BuildContext context) {
    return DefaultTabController(
      length: 2,
      child: Scaffold(
        appBar: AppBar(
          title: const Text("Admin dashboard"),
          bottom: const TabBar(
            labelColor: Colors.white,
            indicatorColor: Colors.white,
            tabs: [Tab(text: "Compliance"), Tab(text: "Cycle window")],
          ),
        ),
        body: const TabBarView(children: [_ComplianceTab(), _CycleTab()]),
      ),
    );
  }
}

// ------------------------------------------------------------------
class _ComplianceTab extends StatefulWidget {
  const _ComplianceTab();
  @override
  State<_ComplianceTab> createState() => _ComplianceTabState();
}

class _ComplianceTabState extends State<_ComplianceTab> {
  List<Map<String, dynamic>> _cycles = [];
  int? _cycleId;
  bool _loading = false;
  String? _error;
  Map<String, dynamic>? _totals;
  List<Map<String, dynamic>> _byLoc = [];
  List<Map<String, dynamic>> _issues = [];
  bool _closed = false;

  @override
  void initState() {
    super.initState();
    _loadCycles();
  }

  Future<void> _loadCycles() async {
    try {
      final c = await Api.cycles();
      setState(() {
        _cycles = c;
        _cycleId = c.isNotEmpty ? c.first["CycleId"] as int : null;
      });
      if (_cycleId != null) _load();
    } catch (e) {
      setState(() => _error = e.toString());
    }
  }

  Future<void> _load() async {
    if (_cycleId == null) return;
    setState(() { _loading = true; _error = null; });
    try {
      final d = await Api.compliance(_cycleId!);
      final issues = await Api.issues(_cycleId!);
      setState(() {
        _totals = (d["totals"] as Map).cast<String, dynamic>();
        _byLoc = ((d["byLocation"] as List?) ?? []).map((e) => (e as Map).cast<String, dynamic>()).toList();
        _closed = (d["cycle"] as Map?)?["IsClosed"] == true;
        _issues = issues;
        _loading = false;
      });
    } catch (e) {
      setState(() { _error = e.toString(); _loading = false; });
    }
  }

  @override
  Widget build(BuildContext context) {
    return ListView(
      padding: const EdgeInsets.all(16),
      children: [
        Row(children: [
          Expanded(
            child: DropdownButtonFormField<int>(
              initialValue: _cycleId,
              decoration: const InputDecoration(labelText: "Cycle"),
              items: _cycles
                  .map((c) => DropdownMenuItem<int>(
                        value: c["CycleId"] as int,
                        child: Text("${c["CycleName"]}"),
                      ))
                  .toList(),
              onChanged: (v) => setState(() => _cycleId = v),
            ),
          ),
          const SizedBox(width: 10),
          FilledButton(onPressed: _load, child: const Text("Load")),
        ]),
        const SizedBox(height: 14),
        if (_loading) const Center(child: Padding(padding: EdgeInsets.all(24), child: CircularProgressIndicator())),
        if (_error != null)
          Container(
            padding: const EdgeInsets.all(11),
            decoration: BoxDecoration(color: const Color(0xFFFDECEA), borderRadius: BorderRadius.circular(10)),
            child: Text(_error!, style: const TextStyle(color: AppColors.issue)),
          ),
        if (_totals != null) ...[
          Row(children: [
            _kpi("${_totals!["totalAssets"]}", "Total", Colors.black87),
            _kpi("${_totals!["verified"]}", "Verified", AppColors.ok),
            _kpi("${_totals!["pending"]}", _closed ? "Overdue" : "Pending", AppColors.warn),
            _kpi("${_totals!["issuesFound"]}", "Issues", AppColors.issue),
          ]),
          const SizedBox(height: 14),
          _sectionTitle("By location"),
          ..._byLoc.map(_locRow),
          const SizedBox(height: 14),
          _sectionTitle("Issues reported"),
          if (_issues.isEmpty)
            const Padding(padding: EdgeInsets.all(8), child: Text("No issues reported.", style: TextStyle(color: AppColors.muted))),
          ..._issues.map(_issueRow),
        ],
      ],
    );
  }

  Widget _kpi(String n, String l, Color c) => Expanded(
        child: Container(
          margin: const EdgeInsets.symmetric(horizontal: 4),
          padding: const EdgeInsets.symmetric(vertical: 14),
          decoration: BoxDecoration(
              color: Colors.white,
              borderRadius: BorderRadius.circular(12),
              border: Border.all(color: const Color(0xFFE3E8EF))),
          child: Column(children: [
            Text(n, style: TextStyle(fontSize: 22, fontWeight: FontWeight.w700, color: c)),
            const SizedBox(height: 2),
            Text(l, style: const TextStyle(fontSize: 11, color: AppColors.muted)),
          ]),
        ),
      );

  Widget _locRow(Map<String, dynamic> r) {
    final total = ((r["TotalAssets"] ?? 0) as num).toInt();
    final verified = ((r["Verified"] ?? 0) as num).toInt();
    final pct = total > 0 ? verified / total : 0.0;
    return Card(
      elevation: 0,
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12), side: const BorderSide(color: Color(0xFFE3E8EF))),
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
          Row(mainAxisAlignment: MainAxisAlignment.spaceBetween, children: [
            Text("${r["LocCode"] ?? "—"}", style: const TextStyle(fontWeight: FontWeight.w700)),
            Text("$verified / $total verified", style: const TextStyle(color: AppColors.muted, fontSize: 13)),
          ]),
          const SizedBox(height: 8),
          ClipRRect(
            borderRadius: BorderRadius.circular(6),
            child: LinearProgressIndicator(
              value: pct, minHeight: 8, backgroundColor: const Color(0xFFEEF1F6),
              color: pct >= 1.0 ? AppColors.ok : (_closed ? AppColors.issue : AppColors.brand),
            ),
          ),
          const SizedBox(height: 6),
          Text("Pending ${r["Pending"] ?? 0} · Issues ${r["IssuesFound"] ?? 0}",
              style: const TextStyle(fontSize: 12, color: AppColors.muted)),
        ]),
      ),
    );
  }

  Widget _issueRow(Map<String, dynamic> i) => Card(
        elevation: 0,
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12), side: const BorderSide(color: Color(0xFFE3E8EF))),
        child: ListTile(
          title: Text("${i["AssetCode"]} · ${i["LocCode"] ?? "—"}"),
          subtitle: Text("${i["Remark"] ?? ""}\nby ${i["VerifiedByName"] ?? "—"}"),
          isThreeLine: true,
          trailing: i["ComplaintIssueId"] != null
              ? Chip(label: Text("#${i["ComplaintIssueId"]}"))
              : const Text("no ticket", style: TextStyle(color: AppColors.muted, fontSize: 12)),
        ),
      );

  Widget _sectionTitle(String t) => Padding(
        padding: const EdgeInsets.only(bottom: 8, top: 4),
        child: Text(t, style: const TextStyle(fontSize: 16, fontWeight: FontWeight.w700)),
      );
}

// ------------------------------------------------------------------
class _CycleTab extends StatefulWidget {
  const _CycleTab();
  @override
  State<_CycleTab> createState() => _CycleTabState();
}

class _CycleTabState extends State<_CycleTab> {
  final _months = const ["Jan","Feb","Mar","Apr","May","Jun","Jul","Aug","Sep","Oct","Nov","Dec"];
  late int _month;
  late int _year;
  late DateTime _start;
  late DateTime _end;
  bool _busy = false;
  String? _msg;
  bool _ok = false;

  @override
  void initState() {
    super.initState();
    final now = DateTime.now();
    _month = now.month;
    _year = now.year;
    _default13();
  }

  void _default13() {
    _start = DateTime(_year, _month, 1);
    _end = DateTime(_year, _month, 3);
  }

  String _fmt(DateTime d) =>
      "${d.year.toString().padLeft(4, '0')}-${d.month.toString().padLeft(2, '0')}-${d.day.toString().padLeft(2, '0')}";

  Future<void> _pick(bool start) async {
    final init = start ? _start : _end;
    final d = await showDatePicker(
      context: context,
      initialDate: init,
      firstDate: DateTime(_year - 1),
      lastDate: DateTime(_year + 1, 12, 31),
    );
    if (d != null) setState(() => start ? _start = d : _end = d);
  }

  Future<void> _save() async {
    if (_start.isAfter(_end)) {
      setState(() { _msg = "Start date cannot be after end date."; _ok = false; });
      return;
    }
    setState(() { _busy = true; _msg = null; });
    try {
      final name = await Api.saveCycle(month: _month, year: _year, startDate: _fmt(_start), endDate: _fmt(_end));
      setState(() { _msg = "Saved window for $name."; _ok = true; });
    } catch (e) {
      setState(() { _msg = e.toString(); _ok = false; });
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return ListView(
      padding: const EdgeInsets.all(16),
      children: [
        Row(children: [
          Expanded(
            child: DropdownButtonFormField<int>(
              initialValue: _month,
              decoration: const InputDecoration(labelText: "Month"),
              items: List.generate(12, (i) => DropdownMenuItem(value: i + 1, child: Text(_months[i]))),
              onChanged: (v) => setState(() { _month = v!; _default13(); }),
            ),
          ),
          const SizedBox(width: 10),
          Expanded(
            child: DropdownButtonFormField<int>(
              initialValue: _year,
              decoration: const InputDecoration(labelText: "Year"),
              items: List.generate(5, (i) {
                final y = DateTime.now().year - 1 + i;
                return DropdownMenuItem(value: y, child: Text("$y"));
              }),
              onChanged: (v) => setState(() { _year = v!; _default13(); }),
            ),
          ),
        ]),
        const SizedBox(height: 14),
        Row(children: [
          Expanded(child: _dateField("Start date", _start, () => _pick(true))),
          const SizedBox(width: 10),
          Expanded(child: _dateField("End date", _end, () => _pick(false))),
        ]),
        const SizedBox(height: 18),
        FilledButton(
          onPressed: _busy ? null : _save,
          child: _busy
              ? const SizedBox(height: 20, width: 20, child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white))
              : const Text("Save window"),
        ),
        const SizedBox(height: 8),
        OutlinedButton(onPressed: () => setState(_default13), child: const Text("Default 1st–3rd")),
        if (_msg != null) ...[
          const SizedBox(height: 14),
          Container(
            padding: const EdgeInsets.all(11),
            decoration: BoxDecoration(
                color: _ok ? const Color(0xFFE8F6EE) : const Color(0xFFFDECEA),
                borderRadius: BorderRadius.circular(10)),
            child: Text(_msg!, style: TextStyle(color: _ok ? AppColors.ok : AppColors.issue)),
          ),
        ],
      ],
    );
  }

  Widget _dateField(String label, DateTime d, VoidCallback onTap) => InkWell(
        onTap: onTap,
        child: InputDecorator(
          decoration: InputDecoration(labelText: label),
          child: Text(_fmt(d)),
        ),
      );
}
