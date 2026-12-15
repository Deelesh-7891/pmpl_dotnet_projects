/// App configuration.
///
/// Set [apiBase] to where your Node backend (AssetAudit/server.js) is reachable
/// FROM THE DEVICE:
///   - Android emulator  -> http://10.0.2.2:4000   (10.0.2.2 = host machine)
///   - iOS simulator     -> http://localhost:4000
///   - Real phone on LAN -> http://<server-lan-ip>:4000  e.g. http://192.168.2.50:4000
///
/// For production, put the server behind HTTPS and use the https:// URL.
class Config {
  static const String apiBase = "http://10.0.2.2:4000";

  // Minimum password length (matches backend).
  static const int minPasswordLength = 6;
}
