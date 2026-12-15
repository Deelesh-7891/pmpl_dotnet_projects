/// Holds the logged-in user for the app session (in memory).
class Session {
  static Map<String, dynamic>? user;

  static bool get isLoggedIn => user != null;
  static bool get isAdmin => user?["isAdmin"] == true;
  static String get userName => (user?["userName"] ?? "").toString();
  static String get empCode => (user?["empCode"] ?? "").toString();
  static String get locName => (user?["locName"] ?? "").toString();

  static void clear() => user = null;
}
