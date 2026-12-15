import "package:flutter/material.dart";
import "../api.dart";
import "../session.dart";
import "../theme.dart";
import "set_password_screen.dart";
import "home_screen.dart";

class LoginScreen extends StatefulWidget {
  const LoginScreen({super.key});
  @override
  State<LoginScreen> createState() => _LoginScreenState();
}

class _LoginScreenState extends State<LoginScreen> {
  final _emp = TextEditingController();
  final _pwd = TextEditingController();
  bool _busy = false;
  String? _error;
  Widget? _action; // e.g. "Set your password" link

  Future<void> _login() async {
    FocusScope.of(context).unfocus();
    setState(() { _error = null; _action = null; _busy = true; });
    try {
      final user = await Api.login(_emp.text.trim(), _pwd.text);
      Session.user = user;
      if (!mounted) return;
      Navigator.pushReplacement(
          context, MaterialPageRoute(builder: (_) => const HomeScreen()));
    } on ApiException catch (e) {
      if (e.code == "PASSWORD_NOT_SET") {
        setState(() {
          _error = "Password not set for ${_emp.text.trim()}.";
          _action = TextButton(
            onPressed: () => _openSetPassword(_emp.text.trim()),
            child: const Text("Set your password"),
          );
        });
      } else {
        setState(() => _error = e.message);
      }
    } catch (e) {
      setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  void _openSetPassword(String emp) {
    Navigator.push(context,
        MaterialPageRoute(builder: (_) => SetPasswordScreen(empCode: emp)));
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text("Asset Verification")),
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
                padding: const EdgeInsets.all(12),
                decoration: BoxDecoration(
                    color: const Color(0xFFE8F1FF),
                    borderRadius: BorderRadius.circular(10)),
                child: const Text("Sign in with your maintenance Employee Code."),
              ),
              if (_error != null) ...[
                const SizedBox(height: 12),
                _Banner(_error!, color: AppColors.issue, bg: const Color(0xFFFDECEA)),
                if (_action != null) Align(alignment: Alignment.centerLeft, child: _action!),
              ],
              const SizedBox(height: 16),
              const Text("Employee Code", style: TextStyle(color: AppColors.muted, fontWeight: FontWeight.w600)),
              const SizedBox(height: 6),
              TextField(controller: _emp, textInputAction: TextInputAction.next,
                  decoration: const InputDecoration(hintText: "e.g. 2542")),
              const SizedBox(height: 14),
              const Text("Password", style: TextStyle(color: AppColors.muted, fontWeight: FontWeight.w600)),
              const SizedBox(height: 6),
              TextField(controller: _pwd, obscureText: true,
                  onSubmitted: (_) => _login(),
                  decoration: const InputDecoration(hintText: "Password")),
              const SizedBox(height: 18),
              FilledButton(
                onPressed: _busy ? null : _login,
                child: _busy
                    ? const SizedBox(height: 20, width: 20, child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white))
                    : const Text("Sign in"),
              ),
              const SizedBox(height: 8),
              Center(
                child: TextButton(
                  onPressed: () => _openSetPassword(_emp.text.trim()),
                  child: const Text("Set / change password"),
                ),
              ),
            ]),
          ),
        ),
      ),
    );
  }
}

class _Banner extends StatelessWidget {
  final String text;
  final Color color;
  final Color bg;
  const _Banner(this.text, {required this.color, required this.bg});
  @override
  Widget build(BuildContext context) {
    return Container(
      width: double.infinity,
      padding: const EdgeInsets.all(11),
      decoration: BoxDecoration(color: bg, borderRadius: BorderRadius.circular(10)),
      child: Text(text, style: TextStyle(color: color)),
    );
  }
}
