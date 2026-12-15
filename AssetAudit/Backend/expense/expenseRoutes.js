// ============================================================
//  Asset expense routes  (registered from server.js)
//  module.exports(app, { sql, poolPromise, billsDir })
//  - Bill images saved to disk (billsDir/YYYY), path stored in DB.
//  - OCR via ./ocr.js (tesseract) auto-suggests party/amount/date.
//  Discrete age buckets used by the dashboard:
//    0-30d, 31-90d, 91-180d, 181-365d, 1-2y, 2-5y, 5-10y, 10y+
// ============================================================
const fs = require("fs");
const path = require("path");
const crypto = require("crypto");
const multer = require("multer");
const { runOcr, parseBill } = require("./ocr");

module.exports = function (app, { sql, poolPromise, billsDir }) {
  // ---- multer disk storage (bills/YYYY/uuid.ext) ----
  const storage = multer.diskStorage({
    destination: (req, file, cb) => {
      const year = String(new Date().getFullYear());
      const dir = path.join(billsDir, year);
      fs.mkdirSync(dir, { recursive: true });
      cb(null, dir);
    },
    filename: (req, file, cb) => {
      const ext = (path.extname(file.originalname) || ".jpg").toLowerCase();
      cb(null, crypto.randomUUID() + ext);
    },
  });
  const upload = multer({
    storage,
    limits: { fileSize: 10 * 1024 * 1024 },
    fileFilter: (req, file, cb) =>
      cb(null, /^image\//.test(file.mimetype) || file.mimetype === "application/pdf"),
  });

  const webPath = (absPath) =>
    "/bills/" + path.relative(billsDir, absPath).split(path.sep).join("/");

  const fail = (res, err, msg) => {
    console.error((msg || "Expense error") + ":", err.message || err);
    res.status(500).json({ success: false, error: (msg || "Error") + ": " + (err.message || err) });
  };

  // ---------- Upload a bill + OCR ----------
  // Returns the stored path and OCR guesses; the client then confirms & saves.
  app.post("/api/expense/ocr", upload.single("bill"), async (req, res) => {
    try {
      if (!req.file) return res.status(400).json({ success: false, error: "No bill image uploaded" });
      let ocrText = "";
      let guess = { party: null, amount: null, date: null };
      // OCR both images and scanned PDFs; never fail the upload if OCR errors.
      try {
        ocrText = await runOcr(req.file.path);
        guess = parseBill(ocrText);
      } catch (e) {
        console.error("OCR failed:", e.message);
      }
      res.json({
        success: true,
        billFilePath: webPath(req.file.path),
        billOriginalName: req.file.originalname,
        ocrText,
        guess,
      });
    } catch (err) {
      fail(res, err, "Bill upload/OCR failed");
    }
  });

  // ---------- Upload a bill only (no OCR) ----------
  // Used by the mobile app, which runs OCR on-device (ML Kit).
  app.post("/api/expense/upload", upload.single("bill"), async (req, res) => {
    try {
      if (!req.file) return res.status(400).json({ success: false, error: "No bill image uploaded" });
      res.json({
        success: true,
        billFilePath: webPath(req.file.path),
        billOriginalName: req.file.originalname,
      });
    } catch (err) {
      fail(res, err, "Bill upload failed");
    }
  });

  // ---------- Save an expense ----------
  app.post("/api/expense", async (req, res) => {
    const b = req.body || {};
    if (!b.assetCode) return res.status(400).json({ success: false, error: "assetCode required" });
    if (!b.expenseDate) return res.status(400).json({ success: false, error: "expenseDate required" });
    const amount = Number(b.amount);
    if (isNaN(amount) || amount < 0) return res.status(400).json({ success: false, error: "Valid amount required" });

    try {
      const pool = await poolPromise;
      // asset must exist; pull its LocCode
      const a = await pool.request()
        .input("code", sql.NVarChar(50), String(b.assetCode).trim())
        .query(`SELECT TOP 1 AssetCode, LocCode FROM AssetMasterNew
                WHERE LTRIM(RTRIM(AssetCode)) = LTRIM(RTRIM(@code))`);
      if (a.recordset.length === 0)
        return res.status(404).json({ success: false, error: "Asset not found" });
      const asset = a.recordset[0];
      const u = b.user || {};

      const r = await pool.request()
        .input("AssetCode", sql.NVarChar(50), asset.AssetCode)
        .input("LocCode", sql.NVarChar(50), asset.LocCode)
        .input("ExpenseDate", sql.Date, new Date(b.expenseDate))
        .input("PartyName", sql.NVarChar(200), (b.partyName || "").toString().slice(0, 200) || null)
        .input("Amount", sql.Decimal(18, 2), amount)
        .input("Category", sql.NVarChar(100), (b.category || "").toString().slice(0, 100) || null)
        .input("Remark", sql.NVarChar(500), (b.remark || "").toString().slice(0, 500) || null)
        .input("BillFilePath", sql.NVarChar(400), b.billFilePath || null)
        .input("BillOriginalName", sql.NVarChar(200), b.billOriginalName || null)
        .input("OcrText", sql.NVarChar(sql.MAX), b.ocrText || null)
        .input("CreatedByEmp", sql.NVarChar(50), u.empCode || null)
        .input("CreatedByName", sql.NVarChar(100), u.userName || null)
        .query(`
          INSERT INTO AssetExpense
            (AssetCode, LocCode, ExpenseDate, PartyName, Amount, Category, Remark,
             BillFilePath, BillOriginalName, OcrText, CreatedByEmp, CreatedByName, CreatedOn, IsDelete)
          OUTPUT INSERTED.ExpenseId
          VALUES
            (@AssetCode, @LocCode, @ExpenseDate, @PartyName, @Amount, @Category, @Remark,
             @BillFilePath, @BillOriginalName, @OcrText, @CreatedByEmp, @CreatedByName, GETDATE(), 0)
        `);
      res.json({ success: true, expenseId: r.recordset[0].ExpenseId });
    } catch (err) {
      fail(res, err, "Save expense failed");
    }
  });

  // ---------- List expenses for an asset ----------
  app.get("/api/expense/asset/:assetCode", async (req, res) => {
    try {
      const pool = await poolPromise;
      const r = await pool.request()
        .input("code", sql.NVarChar(50), req.params.assetCode.trim())
        .query(`
          SELECT ExpenseId, AssetCode, LocCode, ExpenseDate, PartyName, Amount,
                 Category, Remark, BillFilePath, BillOriginalName, CreatedByName, CreatedOn
          FROM AssetExpense
          WHERE IsDelete = 0 AND LTRIM(RTRIM(AssetCode)) = LTRIM(RTRIM(@code))
          ORDER BY ExpenseDate DESC, ExpenseId DESC
        `);
      const total = r.recordset.reduce((a, x) => a + Number(x.Amount || 0), 0);
      res.json({ success: true, expenses: r.recordset, total });
    } catch (err) {
      fail(res, err, "Could not load expenses");
    }
  });

  // ---------- Soft delete ----------
  app.delete("/api/expense/:id", async (req, res) => {
    try {
      const pool = await poolPromise;
      await pool.request()
        .input("id", sql.Int, parseInt(req.params.id))
        .query(`UPDATE AssetExpense SET IsDelete = 1 WHERE ExpenseId = @id`);
      res.json({ success: true });
    } catch (err) {
      fail(res, err, "Delete failed");
    }
  });

  // ---------- Dashboard: asset-wise discrete age buckets ----------
  app.get("/api/expense/dashboard", async (req, res) => {
    const locCode = (req.query.locCode || "").toString().trim();
    const assetCode = (req.query.assetCode || "").toString().trim();
    try {
      const pool = await poolPromise;
      const rq = pool.request();
      let where = "e.IsDelete = 0";
      // locCode supports a comma-separated list: "MLV" or "MLV,BSI,KTL"
      const locs = locCode.split(",").map((x) => x.trim()).filter(Boolean);
      if (locs.length) {
        const names = locs.map((l, i) => { rq.input("loc" + i, sql.NVarChar(50), l); return "@loc" + i; });
        where += ` AND LTRIM(RTRIM(e.LocCode)) IN (${names.join(",")})`;
      }
      if (assetCode) { rq.input("ac", sql.NVarChar(50), assetCode); where += " AND e.AssetCode = @ac"; }

      const r = await rq.query(`
        SELECT
          e.AssetCode,
          MAX(am.AssetDescription) AS AssetDescription,
          MAX(e.LocCode) AS LocCode,
          SUM(CASE WHEN e.d <= 30                    THEN e.Amount ELSE 0 END) AS b30,
          SUM(CASE WHEN e.d BETWEEN 31 AND 90        THEN e.Amount ELSE 0 END) AS b90,
          SUM(CASE WHEN e.d BETWEEN 91 AND 180       THEN e.Amount ELSE 0 END) AS b180,
          SUM(CASE WHEN e.d BETWEEN 181 AND 365      THEN e.Amount ELSE 0 END) AS b365,
          SUM(CASE WHEN e.d BETWEEN 366 AND 730      THEN e.Amount ELSE 0 END) AS y1_2,
          SUM(CASE WHEN e.d BETWEEN 731 AND 1825     THEN e.Amount ELSE 0 END) AS y2_5,
          SUM(CASE WHEN e.d BETWEEN 1826 AND 3650    THEN e.Amount ELSE 0 END) AS y5_10,
          SUM(CASE WHEN e.d > 3650                   THEN e.Amount ELSE 0 END) AS y10p,
          SUM(e.Amount) AS total,
          COUNT(*) AS entries
        FROM (
          SELECT *, DATEDIFF(DAY, ExpenseDate, GETDATE()) AS d
          FROM AssetExpense WHERE IsDelete = 0
        ) e
        LEFT JOIN AssetMasterNew am ON LTRIM(RTRIM(am.AssetCode)) = LTRIM(RTRIM(e.AssetCode))
        WHERE ${where}
        GROUP BY e.AssetCode
        ORDER BY total DESC
      `);

      const keys = ["b30", "b90", "b180", "b365", "y1_2", "y2_5", "y5_10", "y10p", "total"];
      const totals = {};
      keys.forEach((k) => (totals[k] = 0));
      let entries = 0;
      for (const row of r.recordset) {
        keys.forEach((k) => (totals[k] += Number(row[k] || 0)));
        entries += Number(row.entries || 0);
      }
      res.json({
        success: true,
        buckets: [
          { key: "b30", label: "0–30d" }, { key: "b90", label: "31–90d" },
          { key: "b180", label: "91–180d" }, { key: "b365", label: "181–365d" },
          { key: "y1_2", label: "1–2y" }, { key: "y2_5", label: "2–5y" },
          { key: "y5_10", label: "5–10y" }, { key: "y10p", label: "10y+" },
        ],
        rows: r.recordset,
        totals,
        entries,
      });
    } catch (err) {
      fail(res, err, "Could not load expense dashboard");
    }
  });
};
