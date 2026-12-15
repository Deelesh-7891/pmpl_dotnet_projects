import "package:flutter/material.dart";
import "../api.dart";
import "../config.dart";
import "../theme.dart";

class SetPasswordScreen extends StatefulWidget {
  final String empCode;
  const SetPasswordScreen({super.key, this.empCode = ""});
  @override
  State<SetPasswordScreen> createState() => _SetPasswordScreenState();
}

class _SetPasswordScreenState extends State<SetPasswordScreen> {
  late final TextEditingController _emp =
      TextEditingController(text: widget.empCode);
  final _current = TextEditingController();
  final _new = TextEditingController();
  final _confirm = TextEditingController();
  bool _busy = false;
  String? _msg;
  Color _msgColor = AppColors.issue;
  Color _msgBg = const Color(0xFFFDECEA);

  void _show(String m, {bool ok = false}) {
    setState(() {
      _msg = m;
      _msgColor = ok ? AppColors.ok : AppColors.issue;
      _msgBg = ok ? const Color(0xFFE8F6EE) : const Color(0xFFFDECEA);
    });
  }

  Future<void> _save() async {
    FocusScope.of(context).unfocus();
    final emp = _emp.text.trim();
    if (emp.isEmpty) return _show("Enter your Employee Code.");
    if (_new.text.length < Config.minPasswordLength) {
      return _show("New password must be at least ${Config.minPasswordLength} characters.");
    }
    if (_new.text != _confirm.text) return _show("New password and confirmation do not match.");
    setState(() => _busy = true);
    try {
      final created = await Api.setPassword(emp, _new.text, currentPassword: _current.text);
      _show(created ? "Password created. You can now sign in." : "Password changed. You can now sign in.", ok: true);
    } on ApiException catch (e) {
      _show(e.message);
    } catch (e) {
      _show(e.toString());
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  Widget _label(String t) => Padding(
        padding: const EdgeInsets.only(top: 14, bottom: 6),
        child: Text(t, style: const TextStyle(color: AppColors.muted, fontWeight: FontWeight.w600)),
      );

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text("Set / Change Password")),
      body: SingleChildScrollView(
        padding: const EdgeInsets.all(18),
        child: Card(
          elevation: 0,
          shape: RoundedRectangleBorder(
              borderRadius: BorderRadius.circular(14),
              side: const BorderSide(color: Color(0xFFE3E8EF))),
          child: Padding(
            padding: const EdgeInsets.all(18),
            child: Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
              Container(
                padding: const EdgeInsets.all(11),
                decoration: BoxDecoration(color: const Color(0xFFE8F1FF), borderRadius: BorderRadius.circular(10)),
                child: const Text("First time here? Leave Current password blank to create your password."),
              ),
              if (_msg != null) ...[
                const SizedBox(height: 12),
                Container(
                  width: double.infinity,
                  padding: const EdgeInsets.all(11),
                  decoration: BoxDecoration(color: _msgBg, borderRadius: BorderRadius.circular(10)),
                  child: Text(_msg!, style: TextStyle(color: _msgColor)),
                ),
              ],
              _label("Employee Code"),
              TextField(controller: _emp, decoration: const InputDecoration(hintText: "e.g. 2542")),
              _label("Current password (blank for first-time setup)"),
              TextField(controller: _current, obscureText: true),
              _label("New password *"),
              TextField(controller: _new, obscureText: true),
              _label("Confirm new password *"),
              TextField(controller: _confirm, obscureText: true, onSubmitted: (_) => _save()),
              const SizedBox(height: 18),
              FilledButton(
                onPressed: _busy ? null : _save,
                child: _busy
                    ? const SizedBox(height: 20, width: 20, child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white))
                    : const Text("Save password"),
              ),
            ]),
          ),
        ),
      ),
    );
  }
}
