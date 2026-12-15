import "dart:convert";
import "package:http/http.dart" as http;
import "config.dart";

/// Thrown for a handled API error. [code] carries backend codes like
/// "PASSWORD_NOT_SET" so the UI can branch.
class ApiException implements Exception {
  final String message;
  final String? code;
  final int? status;
  ApiException(this.message, {this.code, this.status});
  @override
  String toString() => message;
}

class Api {
  static const _timeout = Duration(seconds: 20);

  static Uri _u(String path, [Map<String, dynamic>? query]) {
    final base = Uri.parse(Config.apiBase);
    return base.replace(
      path: path,
      queryParameters:
          query?.map((k, v) => MapEntry(k, v == null ? "" : v.toString())),
    );
  }

  static Future<Map<String, dynamic>> _get(String path,
      [Map<String, dynamic>? query]) async {
    final res = await http.get(_u(path, query)).timeout(_timeout);
    return _handle(res);
  }

  static Future<Map<String, dynamic>> _post(
      String path, Map<String, dynamic> body) async {
    final res = await http
        .post(_u(path),
            headers: {"Content-Type": "application/json"},
            body: jsonEncode(body))
        .timeout(_timeout);
    return _handle(res);
  }

  static Map<String, dynamic> _handle(http.Response res) {
    Map<String, dynamic> data;
    try {
      data = jsonDecode(res.body) as Map<String, dynamic>;
    } catch (_) {
      throw ApiException(
          "Unexpected response (${res.statusCode}). Is the server URL correct?",
          status: res.statusCode);
    }
    if (data["success"] == true) return data;
    throw ApiException(
      (data["error"] ?? "Request failed").toString(),
      code: data["code"]?.toString(),
      status: res.statusCode,
    );
  }

  // ---------------- Auth ----------------
  static Future<Map<String, dynamic>> login(String empCode, String password) async {
    final d = await _post("/api/login", {"empCode": empCode, "password": password});
    return (d["user"] as Map).cast<String, dynamic>();
  }

  static Future<bool> setPassword(String empCode, String newPassword,
      {String currentPassword = ""}) async {
    final d = await _post("/api/set-password", {
      "empCode": empCode,
      "newPassword": newPassword,
      "currentPassword": currentPassword,
    });
    return d["created"] == true;
  }

  // ---------------- Cycle / asset / verify ----------------
  static Future<Map<String, dynamic>?> currentCycle() async {
    final d = await _get("/api/cycle/current");
    return (d["cycle"] as Map?)?.cast<String, dynamic>();
  }

  static Future<Map<String, dynamic>> lookupAsset(String assetCode) async {
    return await _get("/api/asset/${Uri.encodeComponent(assetCode)}");
  }

  static Future<Map<String, dynamic>> verify({
    required String assetCode,
    required String status, // "OK" | "ISSUE"
    required String remark,
    required bool raiseTicket,
    required Map<String, dynamic> user,
  }) async {
    return await _post("/api/verify", {
      "assetCode": assetCode,
      "status": status,
      "remark": remark,
      "raiseTicket": raiseTicket,
      "user": user,
    });
  }

  // ---------------- Admin ----------------
  static Future<List<Map<String, dynamic>>> cycles() async {
    final d = await _get("/api/admin/cycles");
    return ((d["cycles"] as List?) ?? [])
        .map((e) => (e as Map).cast<String, dynamic>())
        .toList();
  }

  static Future<String> saveCycle({
    required int month,
    required int year,
    required String startDate,
    required String endDate,
  }) async {
    final d = await _post("/api/admin/cycle", {
      "month": month,
      "year": year,
      "startDate": startDate,
      "endDate": endDate,
      "createdBy": "app-admin",
    });
    return (d["cycleName"] ?? "").toString();
  }

  static Future<Map<String, dynamic>> compliance(int cycleId) async {
    return await _get("/api/admin/compliance", {"cycleId": cycleId});
  }

  static Future<List<Map<String, dynamic>>> issues(int cycleId) async {
    final d = await _get("/api/admin/issues", {"cycleId": cycleId});
    return ((d["issues"] as List?) ?? [])
        .map((e) => (e as Map).cast<String, dynamic>())
        .toList();
  }

  // ---------------- Expenses ----------------
  /// Upload a bill image (multipart) -> returns { billFilePath, billOriginalName }.
  static Future<Map<String, dynamic>> uploadBill(String filePath) async {
    final req = http.MultipartRequest("POST", _u("/api/expense/upload"));
    req.files.add(await http.MultipartFile.fromPath("bill", filePath));
    final streamed = await req.send().timeout(const Duration(seconds: 40));
    final res = await http.Response.fromStream(streamed);
    return _handle(res);
  }

  static Future<int> saveExpense({
    required String assetCode,
    required String expenseDate, // yyyy-MM-dd
    required String partyName,
    required double amount,
    String category = "",
    String remark = "",
    String? billFilePath,
    String? billOriginalName,
    String? ocrText,
    required Map<String, dynamic> user,
  }) async {
    final d = await _post("/api/expense", {
      "assetCode": assetCode,
      "expenseDate": expenseDate,
      "partyName": partyName,
      "amount": amount,
      "category": category,
      "remark": remark,
      "billFilePath": billFilePath,
      "billOriginalName": billOriginalName,
      "ocrText": ocrText,
      "user": user,
    });
    return (d["expenseId"] ?? 0) as int;
  }

  static Future<Map<String, dynamic>> assetExpenses(String assetCode) async {
    return await _get("/api/expense/asset/${Uri.encodeComponent(assetCode)}");
  }

  static Future<bool> deleteExpense(int id) async {
    final res = await http.delete(_u("/api/expense/$id")).timeout(_timeout);
    final d = _handle(res);
    return d["success"] == true;
  }

  static Future<Map<String, dynamic>> expenseDashboard({String? locCode, String? assetCode}) async {
    final q = <String, dynamic>{};
    if (locCode != null && locCode.isNotEmpty) q["locCode"] = locCode;
    if (assetCode != null && assetCode.isNotEmpty) q["assetCode"] = assetCode;
    return await _get("/api/expense/dashboard", q.isEmpty ? null : q);
  }
}
