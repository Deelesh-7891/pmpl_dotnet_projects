import "package:flutter/material.dart";
import "package:image_picker/image_picker.dart";
import "package:google_mlkit_text_recognition/google_mlkit_text_recognition.dart";
import "package:intl/intl.dart";
import "../api.dart";
import "../session.dart";
import "../theme.dart";
import "../ocr_parse.dart";

class ExpenseCaptureScreen extends StatefulWidget {
  final String? assetCode;
  const ExpenseCaptureScreen({super.key, this.assetCode});
  @override
  State<ExpenseCaptureScreen> createState() => _ExpenseCaptureScreenState();
}

class _ExpenseCaptureScreenState extends State<ExpenseCaptureScreen> {
  final _asset = TextEditingController();
  final _party = TextEditingController();
  final _amount = TextEditingController();
  final _remark = TextEditingController();
  DateTime _date = DateTime.now();
  String _category = "";
  final _cats = const ["", "Repair", "Service", "Spare Parts", "Insurance", "AMC", "Fuel", "Other"];

  Map<String, dynamic>? _assetInfo;
  String? _billPath, _billName, _ocrText, _localImagePath;
  bool _busy = false, _ocrBusy = false;
  String? _msg;
  bool _msgOk = false;
  List<Map<String, dynamic>> _list = [];
  double _listTotal = 0;

  final _df = DateFormat("yyyy-MM-dd");
  final _inr = NumberFormat.currency(locale: "en_IN", symbol: "₹", decimalDigits: 0);

  @override
  void initState() {
    super.initState();
    if (widget.assetCode != null && widget.assetCode!.isNotEmpty) {
      _asset.text = widget.assetCode!;
      _loadAsset();
    }
  }

  void _show(String m, {bool ok = false}) => setState(() { _msg = m; _msgOk = ok; });

  Future<void> _loadAsset() async {
    final code = _asset.text.trim();
    if (code.isEmpty) return;
    try {
      final d = await Api.lookupAsset(code);
      setState(() => _assetInfo = (d["asset"] as Map).cast<String, dynamic>());
      _loadList();
    } catch (e) {
      setState(() => _assetInfo = null);
      _show(e.toString());
    }
  }

  Future<void> _scanBill(ImageSource source) async {
    try {
      final XFile? x = await ImagePicker().pickImage(source: source, imageQuality: 70);
      if (x == null) return;
      setState(() { _ocrBusy = true; _localImagePath = x.path; _msg = null; });

      // 1) On-device OCR (ML Kit)
      final recognizer = TextRecognizer(script: TextRecognitionScript.latin);
      String text = "";
      try {
        final result = await recognizer.processImage(InputImage.fromFilePath(x.path));
        text = result.text;
      } finally {
        await recognizer.close();
      }
      _ocrText = text;
      final g = parseBill(text);
      if (g.party != null) _party.text = g.party!;
      if (g.amount != null) _amount.text = g.amount!.toStringAsFixed(2);
      if (g.date != null) { final dt = DateTime.tryParse(g.date!); if (dt != null) _date = dt; }

      // 2) Upload the bill image to the server (store + get path)
      final up = await Api.uploadBill(x.path);
      _billPath = up["billFilePath"]?.toString();
      _billName = up["billOriginalName"]?.toString();
      _show("Bill scanned & uploaded — check the auto-filled fields.", ok: true);
    } catch (e) {
      _show("Scan failed: $e");
    } finally {
      if (mounted) setState(() => _ocrBusy = false);
    }
  }

  Future<void> _pickDate() async {
    final d = await showDatePicker(context: context, initialDate: _date, firstDate: DateTime(2015), lastDate: DateTime.now());
    if (d != null) setState(() => _date = d);
  }

  Future<void> _save() async {
    FocusScope.of(context).unfocus();
    if (_assetInfo == null) return _show("Load an asset first.");
    final amt = double.tryParse(_amount.text.trim());
    if (amt == null || amt < 0) return _show("Enter a valid amount.");
    setState(() => _busy = true);
    try {
      await Api.saveExpense(
        assetCode: _assetInfo!["assetCode"].toString(),
        expenseDate: _df.format(_date),
        partyName: _party.text.trim(),
        amount: amt,
        category: _category,
        remark: _remark.text.trim(),
        billFilePath: _billPath,
        billOriginalName: _billName,
        ocrText: _ocrText,
        user: {"empCode": Session.empCode, "userName": Session.userName},
      );
      _party.clear(); _amount.clear(); _remark.clear();
      _billPath = null; _billName = null; _ocrText = null; _localImagePath = null;
      _show("Expense saved.", ok: true);
      _loadList();
    } catch (e) {
      _show(e.toString());
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  Future<void> _loadList() async {
    try {
      final d = await Api.assetExpenses(_assetInfo!["assetCode"].toString());
      setState(() {
        _list = ((d["expenses"] as List?) ?? []).map((e) => (e as Map).cast<String, dynamic>()).toList();
        _listTotal = (d["total"] as num?)?.toDouble() ?? 0;
      });
    } catch (_) {}
  }

  Widget _label(String t) => Padding(
      padding: const EdgeInsets.only(top: 12, bottom: 5),
      child: Text(t, style: const TextStyle(color: AppColors.muted, fontWeight: FontWeight.w600)));

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text("Add expense")),
      body: ListView(padding: const EdgeInsets.all(16), children: [
        _card(Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          _label("Asset code"),
          Row(children: [
            Expanded(child: TextField(controller: _asset, decoration: const InputDecoration(hintText: "Scan or type asset code"))),
            const SizedBox(width: 8),
            FilledButton(onPressed: _loadAsset, child: const Text("Load")),
          ]),
          if (_assetInfo != null)
            Padding(padding: const EdgeInsets.only(top: 8),
              child: Text("${_assetInfo!["assetDescription"] ?? ""}  ·  ${_assetInfo!["locCode"] ?? ""}",
                  style: const TextStyle(color: AppColors.muted))),
        ])),
        if (_assetInfo != null) ...[
          _card(Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
            if (_msg != null)
              Container(
                margin: const EdgeInsets.only(bottom: 10), padding: const EdgeInsets.all(10),
                decoration: BoxDecoration(color: _msgOk ? const Color(0xFFE8F6EE) : const Color(0xFFFDECEA), borderRadius: BorderRadius.circular(9)),
                child: Text(_msg!, style: TextStyle(color: _msgOk ? AppColors.ok : AppColors.issue)),
              ),
            Row(children: [
              Expanded(child: OutlinedButton.icon(onPressed: _ocrBusy ? null : () => _scanBill(ImageSource.camera), icon: const Icon(Icons.camera_alt), label: const Text("Camera"))),
              const SizedBox(width: 8),
              Expanded(child: OutlinedButton.icon(onPressed: _ocrBusy ? null : () => _scanBill(ImageSource.gallery), icon: const Icon(Icons.photo), label: const Text("Gallery"))),
            ]),
            if (_ocrBusy) const Padding(padding: EdgeInsets.only(top: 10), child: LinearProgressIndicator()),
            if (_localImagePath != null)
              const Padding(padding: EdgeInsets.only(top: 8), child: Text("Bill attached", style: TextStyle(color: AppColors.muted, fontSize: 12))),
            _label("Party name (auto-recognised, editable)"),
            TextField(controller: _party, decoration: const InputDecoration(hintText: "Vendor / supplier")),
            Row(children: [
              Expanded(child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                _label("Amount"), TextField(controller: _amount, keyboardType: const TextInputType.numberWithOptions(decimal: true), decoration: const InputDecoration(hintText: "0.00")),
              ])),
              const SizedBox(width: 10),
              Expanded(child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                _label("Date"),
                InkWell(onTap: _pickDate, child: InputDecorator(decoration: const InputDecoration(), child: Text(_df.format(_date)))),
              ])),
            ]),
            _label("Category"),
            DropdownButtonFormField<String>(
              initialValue: _category,
              items: _cats.map((c) => DropdownMenuItem(value: c, child: Text(c.isEmpty ? "—" : c))).toList(),
              onChanged: (v) => setState(() => _category = v ?? ""),
            ),
            _label("Remark"),
            TextField(controller: _remark, maxLines: 2),
            const SizedBox(height: 14),
            FilledButton(
              onPressed: _busy ? null : _save,
              child: _busy ? const SizedBox(height: 20, width: 20, child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white)) : const Text("Save expense"),
            ),
          ])),
          _card(Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
            Row(mainAxisAlignment: MainAxisAlignment.spaceBetween, children: [
              const Text("Expenses", style: TextStyle(fontWeight: FontWeight.w700)),
              Text("Total ${_inr.format(_listTotal)}", style: const TextStyle(fontWeight: FontWeight.w700, color: AppColors.teal)),
            ]),
            const SizedBox(height: 6),
            if (_list.isEmpty) const Text("No expenses yet.", style: TextStyle(color: AppColors.muted)),
            ..._list.map((e) => Padding(
              padding: const EdgeInsets.symmetric(vertical: 7),
              child: Row(mainAxisAlignment: MainAxisAlignment.spaceBetween, children: [
                Expanded(child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                  Text("${(e["ExpenseDate"] ?? "").toString().split("T").first} — ${e["PartyName"] ?? "—"}"),
                  Text("${e["Category"] ?? ""}", style: const TextStyle(color: AppColors.muted, fontSize: 12)),
                ])),
                Text(_inr.format((e["Amount"] as num?)?.toDouble() ?? 0), style: const TextStyle(fontWeight: FontWeight.w700)),
                IconButton(icon: const Icon(Icons.delete_outline, size: 20), onPressed: () async {
                  await Api.deleteExpense(e["ExpenseId"] as int); _loadList();
                }),
              ]),
            )),
          ])),
        ],
      ]),
    );
  }

  Widget _card(Widget child) => Card(
      elevation: 0,
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(14), side: const BorderSide(color: Color(0xFFE3E8EF))),
      child: Padding(padding: const EdgeInsets.all(16), child: child));
}
