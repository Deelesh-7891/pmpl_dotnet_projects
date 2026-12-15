// ============================================================
//  Asset master routes (list / add / locations)
//  module.exports(app, { sql, poolPromise })
//  Reads/writes AssetMasterNew (same table the rest of the app uses).
// ============================================================
module.exports = function (app, { sql, poolPromise, scopeLocs, scopeParam, rightsFor }) {
  // Fallbacks keep this file working if it is loaded by an older server.js.
  scopeLocs  = scopeLocs  || (async (req) => (req.query.loc || req.query.locCode || "")
                    .toString().split(",").map((x) => x.trim()).filter(Boolean));
  scopeParam = scopeParam || ((l) => (l.length ? l.join(",") : " __none__"));
  rightsFor  = rightsFor  || (async () => null);
  const fail = (res, err, msg) => {
    console.error((msg || "Asset error") + ":", err.message || err);
    res.status(500).json({ success: false, error: (msg || "Error") + ": " + (err.message || err) });
  };

  // "MLV,BSI,KTL" -> parameterized IN clause. Returns "" if no locations.
  // Adds inputs loc0, loc1, ... to the request.
  function locFilter(rq, locParam, column = "LocCode") {
    const locs = (locParam || "").toString().split(",").map((x) => x.trim()).filter(Boolean);
    if (!locs.length) return "";
    const names = locs.map((l, i) => { rq.input("loc" + i, sql.NVarChar(50), l); return "@loc" + i; });
    return ` AND LTRIM(RTRIM(${column})) IN (${names.join(",")})`;
  }

  // ---------- List (search + location filter + paging) ----------
  app.get("/api/assets/list", async (req, res) => {
    const search = (req.query.search || "").toString().trim();
    const loc = scopeParam(await scopeLocs(req));   // server-enforced scope
    const limit = Math.min(parseInt(req.query.limit) || 50, 500);
    const offset = parseInt(req.query.offset) || 0;
    try {
      const pool = await poolPromise;
      const rq = pool.request();
      let where = "AssetId <> 0";
      if (search) {
        rq.input("s", sql.NVarChar(100), "%" + search + "%");
        where += " AND (AssetCode LIKE @s OR AssetDescription LIKE @s)";
      }
      where += locFilter(rq, loc);   // supports "MLV" or "MLV,BSI,KTL"
      rq.input("lim", sql.Int, limit);
      rq.input("off", sql.Int, offset);

      const r = await rq.query(`
        SELECT AssetCode, AssetDescription, LocCode
        FROM AssetMasterNew
        WHERE ${where}
        ORDER BY AssetCode
        OFFSET @off ROWS FETCH NEXT @lim ROWS ONLY;
        SELECT COUNT(*) AS total FROM AssetMasterNew WHERE ${where};
      `);
      res.json({
        success: true,
        assets: r.recordsets[0],
        total: r.recordsets[1][0].total,
        limit, offset,
      });
    } catch (err) {
      fail(res, err, "Could not list assets");
    }
  });

  // ---------- Distinct locations ----------
  app.get("/api/assets/locations", async (req, res) => {
    try {
      const pool = await poolPromise;
      const r = await pool.request().query(`
        SELECT DISTINCT LocCode FROM AssetMasterNew
        WHERE AssetId <> 0 AND LocCode IS NOT NULL AND LTRIM(RTRIM(LocCode)) <> ''
        ORDER BY LocCode
      `);
      let locations = r.recordset.map((x) => x.LocCode);
      // Only offer locations this user is entitled to.
      const rights = await rightsFor(
        String((req.query.emp || req.query.empCode || req.get("x-emp-code") || "")).trim()
      );
      if (rights) {
        const allow = new Set(rights.map((x) => x.toUpperCase()));
        locations = locations.filter((l) => allow.has(String(l).trim().toUpperCase()));
      }
      res.json({ success: true, locations });
    } catch (err) {
      fail(res, err, "Could not load locations");
    }
  });

  // ---------- Location code -> description map ----------
  // Tries known sources in order; returns {} if none exist, so the UI
  // gracefully falls back to showing the code.
  app.get("/api/assets/locmap", async (req, res) => {
    const pool = await poolPromise;
    const sources = [
      `SELECT DISTINCT LTRIM(RTRIM(LocCode)) AS Code, MAX(Locdesc) AS Name
         FROM AssetMasterNew WHERE LocCode IS NOT NULL GROUP BY LTRIM(RTRIM(LocCode))`,
      `SELECT DISTINCT LTRIM(RTRIM(LocCode)) AS Code, MAX(LocDesc) AS Name
         FROM AssetMasterNew WHERE LocCode IS NOT NULL GROUP BY LTRIM(RTRIM(LocCode))`,
      `SELECT LTRIM(RTRIM(DMS_Code)) AS Code, Locdesc AS Name FROM LocAddressDetail`,
      `SELECT LTRIM(RTRIM(LocCode)) AS Code, LocationName AS Name FROM Location`,
    ];
    for (const q of sources) {
      try {
        const r = await pool.request().query(q);
        const map = {};
        for (const row of r.recordset) {
          if (row.Code && row.Name && String(row.Name).trim()) map[row.Code] = String(row.Name).trim();
        }
        if (Object.keys(map).length) return res.json({ success: true, map });
      } catch (_) { /* source not present — try next */ }
    }
    res.json({ success: true, map: {} });
  });

  // ---------- Add a new asset ----------
  app.post("/api/assets/add", async (req, res) => {
    const b = req.body || {};
    const code = (b.assetCode || "").toString().trim();
    const desc = (b.assetDescription || "").toString().trim();
    const loc = (b.locCode || "").toString().trim();
    if (!code) return res.status(400).json({ success: false, error: "Asset code is required" });

    try {
      const pool = await poolPromise;
      // duplicate check
      const dup = await pool.request()
        .input("code", sql.NVarChar(50), code)
        .query(`SELECT TOP 1 AssetCode FROM AssetMasterNew
                WHERE LTRIM(RTRIM(AssetCode)) = LTRIM(RTRIM(@code))`);
      if (dup.recordset.length > 0)
        return res.status(409).json({ success: false, error: "An asset with this code already exists" });

      // AssetId is assumed IDENTITY; we insert the business columns only.
      await pool.request()
        .input("code", sql.NVarChar(50), code)
        .input("desc", sql.NVarChar(200), desc || null)
        .input("loc", sql.NVarChar(50), loc || null)
        .query(`
          INSERT INTO AssetMasterNew (AssetCode, AssetDescription, LocCode)
          VALUES (@code, @desc, @loc)
        `);
      res.json({ success: true, assetCode: code });
    } catch (err) {
      fail(res, err, "Could not add asset");
    }
  });

  // ---------- shared: code -> location name map (server side) ----------
  async function loadLocNames() {
    const pool = await poolPromise;
    const sources = [
      `SELECT DISTINCT LTRIM(RTRIM(LocCode)) AS Code, MAX(Locdesc) AS Name
         FROM AssetMasterNew WHERE LocCode IS NOT NULL GROUP BY LTRIM(RTRIM(LocCode))`,
      `SELECT DISTINCT LTRIM(RTRIM(LocCode)) AS Code, MAX(LocDesc) AS Name
         FROM AssetMasterNew WHERE LocCode IS NOT NULL GROUP BY LTRIM(RTRIM(LocCode))`,
      `SELECT LTRIM(RTRIM(DMS_Code)) AS Code, Locdesc AS Name FROM LocAddressDetail`,
    ];
    for (const q of sources) {
      try {
        const r = await pool.request().query(q);
        const map = {};
        for (const row of r.recordset)
          if (row.Code && row.Name && String(row.Name).trim()) map[row.Code] = String(row.Name).trim();
        if (Object.keys(map).length) return map;
      } catch (_) {}
    }
    return {};
  }
  const nameOf = (map, code) => (code && map[String(code).trim()]) || code || "-";

  // helper: fetch one asset (for label text)
  async function getAsset(code) {
    const pool = await poolPromise;
    const r = await pool.request()
      .input("code", sql.NVarChar(50), code)
      .query(`SELECT TOP 1 AssetCode, AssetDescription, LocCode FROM AssetMasterNew
              WHERE LTRIM(RTRIM(AssetCode)) = LTRIM(RTRIM(@code))`);
    return r.recordset[0] || { AssetCode: code, AssetDescription: "", LocCode: "" };
  }

  // ---------- QR as PNG (server-generated, no CDN needed) ----------
  app.get("/api/assets/qr/:code.png", async (req, res) => {
    try {
      const QR = require("qrcode");
      const size = Math.min(parseInt(req.query.size) || 320, 1000);
      const buf = await QR.toBuffer(req.params.code, { width: size, margin: 1, errorCorrectionLevel: "M" });
      res.setHeader("Content-Type", "image/png");
      if (req.query.dl) res.setHeader("Content-Disposition", `attachment; filename="${req.params.code}.png"`);
      res.send(buf);
    } catch (err) {
      fail(res, err, "QR PNG failed");
    }
  });

  // ---------- Excel export of the asset list (+ verification status) ----------
  app.get("/api/assets/export.xlsx", async (req, res) => {
    try {
      const ExcelJS = require("exceljs");
      const pool = await poolPromise;
      const rq = pool.request();
      let where = "am.AssetId <> 0";
      const search = (req.query.search || "").toString().trim();
      const loc = scopeParam(await scopeLocs(req));   // server-enforced scope
      if (search) { rq.input("s", sql.NVarChar(100), "%" + search + "%"); where += " AND (am.AssetCode LIKE @s OR am.AssetDescription LIKE @s)"; }
      where += locFilter(rq, loc, "am.LocCode");

      // month to report on (defaults to current)
      const month = parseInt(req.query.month) || (new Date().getMonth() + 1);
      const year = parseInt(req.query.year) || new Date().getFullYear();
      rq.input("m", sql.Int, month);
      rq.input("y", sql.Int, year);

      const r = await rq.query(`
        SELECT am.AssetCode, am.AssetDescription, am.LocCode,
               v.Status, v.VerifiedByName, v.VerifiedDateTime, v.Remark
        FROM AssetMasterNew am
        LEFT JOIN (
          SELECT l.AssetCode,
                 MAX(CASE WHEN l.Status='ISSUE' THEN 'ISSUE' ELSE 'OK' END) AS Status,
                 MAX(l.VerifiedByName) AS VerifiedByName,
                 MAX(l.VerifiedDateTime) AS VerifiedDateTime,
                 MAX(l.Remark) AS Remark
          FROM AssetAuditLog l
          INNER JOIN AssetAuditCycle c ON c.CycleId = l.CycleId
          WHERE c.MonthNo = @m AND c.YearNo = @y
          GROUP BY l.AssetCode
        ) v ON LTRIM(RTRIM(v.AssetCode)) = LTRIM(RTRIM(am.AssetCode))
        WHERE ${where}
        ORDER BY am.LocCode, am.AssetCode
      `);

      const locMap = await loadLocNames();
      const wb = new ExcelJS.Workbook();
      wb.creator = "Prem Motors — Asset Care";
      const ws = wb.addWorksheet("Assets");
      const MON = ["JAN","FEB","MAR","APR","MAY","JUN","JUL","AUG","SEP","OCT","NOV","DEC"];

      ws.mergeCells("A1:G1");
      ws.getCell("A1").value = `Asset Register — ${MON[month - 1]}-${year}`;
      ws.getCell("A1").font = { size: 14, bold: true, color: { argb: "FF0F2440" } };
      ws.getCell("A1").alignment = { horizontal: "center" };
      ws.addRow([]);

      const header = ["Asset Code", "Description", "Location", "Verification", "Verified By", "Verified On", "Remark"];
      const hr = ws.addRow(header);
      hr.eachCell((c) => {
        c.font = { bold: true, color: { argb: "FFFFFFFF" } };
        c.fill = { type: "pattern", pattern: "solid", fgColor: { argb: "FF028090" } };
        c.alignment = { vertical: "middle" };
      });

      for (const a of r.recordset) {
        const status = a.Status ? (a.Status === "ISSUE" ? "Issue" : "Verified") : "Pending";
        const row = ws.addRow([
          a.AssetCode,
          a.AssetDescription || "",
          nameOf(locMap, a.LocCode),
          status,
          a.VerifiedByName || "",
          a.VerifiedDateTime ? new Date(a.VerifiedDateTime) : "",
          a.Remark || "",
        ]);
        const c = row.getCell(4);
        if (status === "Verified") c.font = { color: { argb: "FF10663A" }, bold: true };
        else if (status === "Issue") c.font = { color: { argb: "FFC0392B" }, bold: true };
        else c.font = { color: { argb: "FFB9770E" } };
        row.getCell(6).numFmt = "dd-mmm-yyyy hh:mm";
      }

      ws.columns = [
        { width: 18 }, { width: 34 }, { width: 26 }, { width: 14 },
        { width: 20 }, { width: 20 }, { width: 40 },
      ];
      ws.autoFilter = { from: { row: 3, column: 1 }, to: { row: 3, column: 7 } };
      ws.views = [{ state: "frozen", ySplit: 3 }];

      res.setHeader("Content-Type", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
      res.setHeader("Content-Disposition", `attachment; filename="assets-${MON[month - 1]}-${year}.xlsx"`);
      await wb.xlsx.write(res);
      res.end();
    } catch (err) {
      fail(res, err, "Excel export failed");
    }
  });

  // ---------- Single label as PDF ----------
  app.get("/api/assets/qr/:code.pdf", async (req, res) => {
    try {
      const QR = require("qrcode");
      const PDFDocument = require("pdfkit");
      const a = await getAsset(req.params.code);
      const locMap = await loadLocNames();
      const qr = await QR.toBuffer(a.AssetCode, { width: 500, margin: 1, errorCorrectionLevel: "M" });
      const doc = new PDFDocument({ size: [226, 300], margin: 0 });
      res.setHeader("Content-Type", "application/pdf");
      res.setHeader("Content-Disposition", `attachment; filename="${a.AssetCode}.pdf"`);
      doc.pipe(res);
      doc.image(qr, (226 - 170) / 2, 22, { width: 170 });
      doc.fillColor("#0f2440").fontSize(17).text(a.AssetCode, 0, 205, { width: 226, align: "center" });
      doc.fillColor("#555555").fontSize(10).text((a.AssetDescription || "").slice(0, 40), 0, 230, { width: 226, align: "center" });
      doc.text(nameOf(locMap, a.LocCode), 0, 248, { width: 226, align: "center" });
      doc.fillColor("#028090").fontSize(9).text("PREM MOTORS", 0, 268, { width: 226, align: "center" });
      doc.end();
    } catch (err) {
      fail(res, err, "QR PDF failed");
    }
  });

  // ---------- Bulk label sheet as PDF (A4 grid) ----------
  app.get("/api/assets/qr-sheet.pdf", async (req, res) => {
    try {
      const QR = require("qrcode");
      const PDFDocument = require("pdfkit");
      const pool = await poolPromise;
      const rq = pool.request();
      let where = "AssetId <> 0";
      const search = (req.query.search || "").toString().trim();
      const loc = scopeParam(await scopeLocs(req));   // server-enforced scope
      if (search) { rq.input("s", sql.NVarChar(100), "%" + search + "%"); where += " AND (AssetCode LIKE @s OR AssetDescription LIKE @s)"; }
      where += locFilter(rq, loc);   // supports "MLV" or "MLV,BSI,KTL"
      const r = await rq.query(`SELECT TOP 300 AssetCode, AssetDescription, LocCode FROM AssetMasterNew WHERE ${where} ORDER BY AssetCode`);
      const assets = r.recordset;
      const locMap = await loadLocNames();

      // Labels per page: 1, 2, 4 or 6 (default 6). Fewer per page = bigger QR.
      const allowed = { 1: [1, 1], 2: [1, 2], 4: [2, 2], 6: [2, 3] };
      const perPage = allowed[parseInt(req.query.perPage)] ? parseInt(req.query.perPage) : 6;
      const [cols, rows] = allowed[perPage];

      const M = 28;                                   // page margin (pt)
      const doc = new PDFDocument({ size: "A4", margin: M });
      res.setHeader("Content-Type", "application/pdf");
      res.setHeader("Content-Disposition", `attachment; filename="asset-qr-labels-${perPage}up.pdf"`);
      doc.pipe(res);

      const PW = 595.28, PH = 841.89;                 // A4 in points
      const cw = (PW - M * 2) / cols;
      const ch = (PH - M * 2) / rows;

      // scale text/QR to the cell
      const qrSize = Math.min(cw, ch) * (perPage === 1 ? 0.62 : 0.66);
      const codeSize = Math.max(11, Math.min(30, qrSize * 0.13));
      const descSize = Math.max(8, codeSize * 0.55);

      for (let i = 0; i < assets.length; i++) {
        const pos = i % (cols * rows);
        if (i > 0 && pos === 0) doc.addPage();
        const cx = M + (pos % cols) * cw;
        const cy = M + Math.floor(pos / cols) * ch;
        const a = assets[i];

        // cut guide
        doc.save().lineWidth(0.5).dash(3, { space: 3 }).strokeColor("#cccccc")
           .rect(cx + 4, cy + 4, cw - 8, ch - 8).stroke().undash().restore();

        const qr = await QR.toBuffer(a.AssetCode, { width: 900, margin: 1, errorCorrectionLevel: "M" });
        const blockH = qrSize + codeSize * 1.5 + descSize * 2.6;
        const top = cy + (ch - blockH) / 2;

        doc.image(qr, cx + (cw - qrSize) / 2, top, { width: qrSize });
        doc.fillColor("#0f2440").fontSize(codeSize)
           .text(a.AssetCode, cx, top + qrSize + codeSize * 0.5, { width: cw, align: "center" });
        doc.fillColor("#444444").fontSize(descSize)
           .text((a.AssetDescription || "").slice(0, perPage === 1 ? 60 : 34),
                 cx, top + qrSize + codeSize * 1.9, { width: cw, align: "center" });
        doc.fillColor("#028090").fontSize(descSize * 0.95)
           .text(nameOf(locMap, a.LocCode).slice(0, perPage === 1 ? 60 : 30),
                 cx, top + qrSize + codeSize * 1.9 + descSize * 1.35, { width: cw, align: "center" });
      }
      doc.end();
    } catch (err) {
      fail(res, err, "QR sheet failed");
    }
  });
};
