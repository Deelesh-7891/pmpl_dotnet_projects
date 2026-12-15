import "package:flutter/material.dart";
import "../api.dart";
import "../session.dart";
import "../theme.dart";

class VerifyScreen extends StatefulWidget {
  final String assetCode;
  const VerifyScreen({super.key, required this.assetCode});
  @override
  State<VerifyScreen> createState() => _VerifyScreenState();
}

class _VerifyScreenState extends State<VerifyScreen> {
  bool _loading = true;
  String? _loadError;
  Map<String, dynamic>? _asset;
  String? _cycleName;
  bool _alreadyVerified = false;
  Map<String, dynamic>? _lastVerification;

  String? _status; // OK | ISSUE
  final _remark = TextEditingController();
  bool _raiseTicket = false;
  bool _submitting = false;
  String? _submitError;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    setState(() { _loading = true; _loadError = null; });
    try {
      final d = await Api.lookupAsset(widget.assetCode);
      final a = (d["asset"] as Map).cast<String, dynamic>();
      final cyc = (d["cycle"] as Map?)?.cast<String, dynamic>();
      setState(() {
        _asset = a;
        _cycleName = cyc?["CycleName"]?.toString();
        _alreadyVerified = d["alreadyVerified"] == true;
        _lastVerification = (d["lastVerification"] as Map?)?.cast<String, dynamic>();
        _loading = false;
      });
    } on ApiException catch (e) {
      setState(() { _loadError = e.message; _loading = false; });
    } catch (e) {
      setState(() { _loadError = e.toString(); _loading = false; });
    }
  }

  bool get _canSubmit {
    if (_status == null) return false;
    if (_status == "ISSUE" && _remark.text.trim().isEmpty) return false;
    return true;
  }

  Future<void> _submit() async {
    FocusScope.of(context).unfocus();
    setState(() { _submitting = true; _submitError = null; });
    try {
      final res = await Api.verify(
        assetCode: (_asset!["assetCode"]).toString(),
        status: _status!,
        remark: _remark.text.trim(),
        raiseTicket: _status == "ISSUE" && _raiseTicket,
        user: {
          "empCode": Session.empCode,
          "userName": Session.userName,
          "locCode": Session.user?["locCode"],
        },
      );
      if (!mounted) return;
      final ticketRaised = res["ticketRaised"] == true;
      final issueId = res["complaintIssueId"];
      await showDialog(
        context: context,
        builder: (_) => AlertDialog(
          icon: Icon(_status == "OK" ? Icons.check_circle : Icons.warning_amber_rounded,
              color: _status == "OK" ? AppColors.ok : AppColors.issue, size: 40),
          title: Text(_status == "OK" ? "Asset OK" : "Issue logged"),
          content: Text(_status == "OK"
              ? "Verification saved."
              : (ticketRaised ? "Ticket #$issueId raised in Complaint Tracker." : "Issue recorded in audit log.")),
          actions: [
            FilledButton(onPressed: () => Navigator.pop(context), child: const Text("Done")),
          ],
        ),
      );
      if (mounted) Navigator.pop(context, true);
    } on ApiException catch (e) {
      setState(() => _submitError = e.message);
    } catch (e) {
      setState(() => _submitError = e.toString());
    } finally {
      if (mounted) setState(() => _submitting = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text("Verify asset")),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _loadError != null
              ? _errorView()
              : _content(),
    );
  }

  Widget _errorView() => Center(
        child: Padding(
          padding: const EdgeInsets.all(24),
          child: Column(mainAxisSize: MainAxisSize.min, children: [
            const Icon(Icons.error_outline, color: AppColors.issue, size: 40),
            const SizedBox(height: 12),
            Text(_loadError!, textAlign: TextAlign.center),
            const SizedBox(height: 16),
            FilledButton(onPressed: () => Navigator.pop(context), child: const Text("Back")),
          ]),
        ),
      );

  Widget _content() {
    return ListView(
      padding: const EdgeInsets.all(18),
      children: [
        if (_submitError != null) ...[
          _banner(_submitError!, AppColors.issue, const Color(0xFFFDECEA)),
          const SizedBox(height: 12),
        ],
        if (_alreadyVerified && _lastVerification != null) ...[
          _banner(
            "Already verified this cycle as ${_lastVerification!["Status"]} by ${_lastVerification!["VerifiedByName"] ?? "-"}. Submitting again adds a new record.",
            AppColors.warn, const Color(0xFFFFF7E6)),
          const SizedBox(height: 12),
        ],
        _card(Column(children: [
          _row("Asset Code", (_asset!["assetCode"]).toString()),
          _row("Description", (_asset!["assetDescription"] ?? "").toString()),
          _row("Location", (_asset!["locCode"] ?? "").toString()),
          _row("Cycle", _cycleName ?? "-"),
        ])),
        const SizedBox(height: 8),
        _card(Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          const Text("Is this asset functioning properly?",
              style: TextStyle(color: AppColors.muted, fontWeight: FontWeight.w600)),
          const SizedBox(height: 10),
          Row(children: [
            Expanded(child: _choice("✓ OK", "OK", AppColors.ok)),
            const SizedBox(width: 12),
            Expanded(child: _choice("⚠ Issue", "ISSUE", AppColors.issue)),
          ]),
          if (_status == "ISSUE") ...[
            const SizedBox(height: 14),
            const Text("Remark *", style: TextStyle(color: AppColors.muted, fontWeight: FontWeight.w600)),
            const SizedBox(height: 6),
            TextField(
              controller: _remark,
              maxLines: 3,
              onChanged: (_) => setState(() {}),
              decoration: const InputDecoration(hintText: "Describe the issue found..."),
            ),
            CheckboxListTile(
              contentPadding: EdgeInsets.zero,
              controlAffinity: ListTileControlAffinity.leading,
              value: _raiseTicket,
              onChanged: (v) => setState(() => _raiseTicket = v ?? false),
              title: const Text("Also raise a ticket (Complaint Tracker)"),
            ),
          ],
          const SizedBox(height: 12),
          FilledButton(
            onPressed: (_canSubmit && !_submitting) ? _submit : null,
            child: _submitting
                ? const SizedBox(height: 20, width: 20, child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white))
                : const Text("Submit verification"),
          ),
          const SizedBox(height: 8),
          OutlinedButton(onPressed: () => Navigator.pop(context, false), child: const Text("Cancel")),
        ])),
      ],
    );
  }

  Widget _choice(String label, String value, Color color) {
    final sel = _status == value;
    return InkWell(
      onTap: () => setState(() => _status = value),
      borderRadius: BorderRadius.circular(10),
      child: Container(
        padding: const EdgeInsets.symmetric(vertical: 16),
        alignment: Alignment.center,
        decoration: BoxDecoration(
          color: sel ? color.withOpacity(0.12) : Colors.white,
          border: Border.all(color: sel ? color : const Color(0xFFE3E8EF), width: 2),
          borderRadius: BorderRadius.circular(10),
        ),
        child: Text(label,
            style: TextStyle(fontSize: 16, fontWeight: FontWeight.w600, color: sel ? color : Colors.black87)),
      ),
    );
  }

  Widget _row(String k, String v) => Padding(
        padding: const EdgeInsets.symmetric(vertical: 7),
        child: Row(mainAxisAlignment: MainAxisAlignment.spaceBetween, children: [
          Text(k, style: const TextStyle(color: AppColors.muted, fontWeight: FontWeight.w600)),
          Flexible(child: Text(v, textAlign: TextAlign.right)),
        ]),
      );

  Widget _banner(String t, Color color, Color bg) => Container(
        width: double.infinity,
        padding: const EdgeInsets.all(11),
        decoration: BoxDecoration(color: bg, borderRadius: BorderRadius.circular(10)),
        child: Text(t, style: TextStyle(color: color)),
      );

  Widget _card(Widget child) => Card(
        elevation: 0,
        shape: RoundedRectangleBorder(
            borderRadius: BorderRadius.circular(14),
            side: const BorderSide(color: Color(0xFFE3E8EF))),
        child: Padding(padding: const EdgeInsets.all(16), child: child),
      );
}
