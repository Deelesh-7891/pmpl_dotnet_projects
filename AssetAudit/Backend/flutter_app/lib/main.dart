import "package:flutter/material.dart";
import "theme.dart";
import "screens/login_screen.dart";

void main() {
  runApp(const AssetAuditApp());
}

class AssetAuditApp extends StatelessWidget {
  const AssetAuditApp({super.key});
  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: "Asset Verification",
      debugShowCheckedModeBanner: false,
      theme: buildTheme(),
      home: const LoginScreen(),
    );
  }
}
