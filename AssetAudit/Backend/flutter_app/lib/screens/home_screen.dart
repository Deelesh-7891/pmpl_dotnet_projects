import "package:flutter/material.dart";
import "../api.dart";
import "../session.dart";
import "../theme.dart";
import "scan_screen.dart";
import "verify_screen.dart";
import "login_screen.dart";
import "admin_screen.dart";
import "expense_capture_screen.dart";
import "expense_dashboard_screen.dart";

class HomeScreen extends StatefulWidget {
  const HomeScreen({super.key});
  @override
  State<HomeScreen> createState() => _HomeScreenState();
}

class _HomeScreenState extends State<HomeScreen> {
  final _manual = TextEditingController();
  String? _cycleText;
  Color _cycleColor = AppColors.brand;

  @override
  void initState() {
    super.initState();
    _loadCycle();
  }

  Future<void> _loadCycle() async {
    try {
      final c = await Api.currentCycle();
      if (c == null) {
        setState(() { _cycleText = "No verification cycle defined for this month."; _cycleColor = AppColors.warn; });
        return;
      }
      final win = "${(c["StartDate"] ?? "").toString().split("T").first} → ${(c["EndDate"] ?? "").toString().split("T").first}";
      String t; Color col;
      if (c["IsOpen"] == true) { t = "${c["CycleName"]} window is OPEN ($win)."; col = AppColors.ok; }
      else if (c["IsClosed"] == true) { t = "${c["CycleName"]} window CLOSED ($win). Late entries still logged."; col = AppColors.warn; }
      else { t = "${c["CycleName"]} window not yet open ($win)."; col = AppColors.brand; }
      setState(() { _cycleText = t; _cycleColor = col; });
    } catch (e) {
      setState(() { _cycleText = "Could not load cycle."; _cycleColor = AppColors.issue; });
    }
  }

  Future<void> _scan() async {
    final code = await Navigator.push<String>(
        context, MaterialPageRoute(builder: (_) => const ScanScreen()));
    if (code != null && code.isNotEmpty) _openVerify(code);
  }

  void _openManual() {
    final c = _manual.text.trim();
    if (c.isNotEmpty) _openVerify(c);
  }

  Future<void> _openVerify(String code) async {
    final done = await Navigator.push<bool>(
        context, MaterialPageRoute(builder: (_) => VerifyScreen(assetCode: code)));
    if (done == true) _manual.clear();
  }

  void _logout() {
    Session.clear();
    Navigator.pushAndRemoveUntil(
        context, MaterialPageRoute(builder: (_) => const LoginScreen()), (_) => false);
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text("Asset Verification"),
        actions: [
          if (Session.isAdmin)
            IconButton(
              tooltip: "Admin",
              icon: const Icon(Icons.dashboard_outlined),
              onPressed: () => Navigator.push(context, MaterialPageRoute(builder: (_) => const AdminScreen())),
            ),
          IconButton(tooltip: "Log out", icon: const Icon(Icons.logout), onPressed: _logout),
        ],
      ),
      body: ListView(
        padding: const EdgeInsets.all(18),
        children: [
          Text("Hi, ${Session.userName}", style: const TextStyle(fontSize: 20, fontWeight: FontWeight.w700)),
          if (Session.locName.isNotEmpty)
            Text(Session.locName, style: const TextStyle(color: AppColors.muted)),
          const SizedBox(height: 14),
          if (_cycleText != null)
            Container(
              padding: const EdgeInsets.all(12),
              decoration: BoxDecoration(
                color: _cycleColor.withOpacity(0.10),
                borderRadius: BorderRadius.circular(10),
              ),
              child: Text(_cycleText!, style: TextStyle(color: _cycleColor, fontWeight: FontWeight.w600)),
            ),
          const SizedBox(height: 18),
          _card(Column(children: [
            FilledButton.icon(
              onPressed: _scan,
              icon: const Icon(Icons.qr_code_scanner),
              label: const Text("Scan asset QR"),
            ),
            const SizedBox(height: 14),
            const Text("or enter the code manually", style: TextStyle(color: AppColors.muted)),
            const SizedBox(height: 10),
            Row(children: [
              Expanded(child: TextField(controller: _manual, decoration: const InputDecoration(hintText: "Asset code"))),
              const SizedBox(width: 10),
              FilledButton(onPressed: _openManual, child: const Text("Go")),
            ]),
          ])),
          const SizedBox(height: 8),
          _card(ListTile(
            contentPadding: EdgeInsets.zero,
            leading: const Icon(Icons.receipt_long_outlined, color: AppColors.brand),
            title: const Text("Add expense"),
            subtitle: const Text("Scan a bill, record an asset expense"),
            trailing: const Icon(Icons.chevron_right),
            onTap: () => Navigator.push(context, MaterialPageRoute(builder: (_) => const ExpenseCaptureScreen())),
          )),
          const SizedBox(height: 8),
          _card(ListTile(
            contentPadding: EdgeInsets.zero,
            leading: const Icon(Icons.pie_chart_outline, color: AppColors.brand),
            title: const Text("Expense dashboard"),
            subtitle: const Text("Asset-wise spend by age bucket"),
            trailing: const Icon(Icons.chevron_right),
            onTap: () => Navigator.push(context, MaterialPageRoute(builder: (_) => const ExpenseDashboardScreen())),
          )),
          if (Session.isAdmin) ...[
            const SizedBox(height: 8),
            _card(ListTile(
              contentPadding: EdgeInsets.zero,
              leading: const Icon(Icons.dashboard_outlined, color: AppColors.brand),
              title: const Text("Admin dashboard"),
              subtitle: const Text("Cycle window, compliance, issues"),
              trailing: const Icon(Icons.chevron_right),
              onTap: () => Navigator.push(context, MaterialPageRoute(builder: (_) => const AdminScreen())),
            )),
          ],
        ],
      ),
    );
  }

  Widget _card(Widget child) => Card(
        elevation: 0,
        shape: RoundedRectangleBorder(
            borderRadius: BorderRadius.circular(14),
            side: const BorderSide(color: Color(0xFFE3E8EF))),
        child: Padding(padding: const EdgeInsets.all(16), child: child),
      );
}
