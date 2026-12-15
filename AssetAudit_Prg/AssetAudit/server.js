// ============================================================
//  Asset Verification (Audit) module - Express + SQL Server
//  Connects to ASSET_DB (same DB used by PMPLTkt_Mgmt).
//  Maintenance teams scan an asset QR (AssetCode), acknowledge
//  that it is functioning, and optionally raise a ticket.
// ============================================================

require("dotenv").config();
const express = require("express");
const cors = require("cors");
const path = require("path");
const sql = require("mssql");

const app = express();
app.use(cors({ origin: "*" }));
app.use(express.json());
app.use(express.static(path.join(__dirname, "public")));

// ---------- DB ----------
const dbConfig = {
  user: process.env.DB_USER,
  password: process.env.DB_PASSWORD,
  server: process.env.DB_SERVER, // e.g. 192.168.2.222
  port: parseInt(process.env.DB_PORT) || 1433,
  database: process.env.DB_DATABASE || "ASSET_DB",
  options: {
    encrypt: process.env.DB_ENCRYPT === "true",
    trustServerCertificate: true,
  },
  pool: { max: 10, min: 0, idleTimeoutMillis: 30000 },
};

const poolPromise = new sql.ConnectionPool(dbConfig)
  .connect()
  .then((pool) => {
    console.log("Connected to ASSET_DB");
    return pool;
  })
  .catch((err) => {
    console.error("DB connection failed:", err.message);
    throw err;
  });

// small helper — includes the real error detail so the UI can show it
const fail = (res, err, msg = "Server error") => {
  const detail = (err && err.message) ? err.message : String(err);
  console.error(msg + ":", detail);
  res.status(500).json({ success: false, error: msg + ": " + detail });
};

// ============================================================
//  AUTH  - validate maintenance user against DigitalLoginUsers
//  (same source SignIn.aspx uses). Returns a lightweight token
//  = EmpCode; frontend sends it back on each call.
// ============================================================
app.post("/api/login", async (req, res) => {
  const { empCode, password } = req.body;
  if (!empCode || !password)
    return res.status(400).json({ success: false, error: "EmpCode and password required" });

  try {
    const pool = await poolPromise;
    // Select all columns from the user table (avoids guessing exact column
    // names) and only the confirmed DMS_Code from the location table.
    const r = await pool
      .request()
      .input("emp", sql.NVarChar(50), empCode.trim())
      .input("pass", sql.NVarChar(100), password.trim())
      .query(`
        SELECT TOP 1 u.*
        FROM UserLogins u
        WHERE LTRIM(RTRIM(u.EmpCode)) = LTRIM(RTRIM(@emp))
          AND LTRIM(RTRIM(u.Pass))    = LTRIM(RTRIM(@pass))
      `);

    if (r.recordset.length === 0)
      return res.status(401).json({ success: false, error: "Invalid EmpCode or password" });

    const u = r.recordset[0];
    const empCodeVal = u.EmpCode || empCode.trim();
    const userType = u.UserType || u.UserRole || "";
    res.json({
      success: true,
      token: empCodeVal, // simple internal token
      user: {
        empCode: empCodeVal,
        userName: u.UserName || u.UserNAME || u.Name || empCodeVal,
        userType,
        locCode: u.LocDMS || u.DMS_Code || u.LocCode || u.LocationId || null,
        locName: u.Locdesc || u.LocationName || null,
        isAdmin: String(userType).toUpperCase() === "ADMIN" ||
                 String(empCodeVal).toUpperCase() === "ADMIN",
      },
    });
  } catch (err) {
    fail(res, err, "Login failed");
  }
});

// ============================================================
//  CURRENT CYCLE  - active window + whether today is inside it
// ============================================================
app.get("/api/cycle/current", async (req, res) => {
  try {
    const pool = await poolPromise;
    const r = await pool.request().query(`
      SELECT TOP 1 CycleId, CycleName, MonthNo, YearNo,
             StartDate, EndDate,
             CAST(CASE WHEN CAST(GETDATE() AS DATE) BETWEEN StartDate AND EndDate
                       THEN 1 ELSE 0 END AS BIT) AS IsOpen,
             CAST(CASE WHEN CAST(GETDATE() AS DATE) > EndDate
                       THEN 1 ELSE 0 END AS BIT) AS IsClosed
      FROM AssetAuditCycle
      WHERE IsActive = 1
        AND MonthNo = MONTH(GETDATE()) AND YearNo = YEAR(GETDATE())
      ORDER BY CycleId DESC
    `);

    if (r.recordset.length === 0)
      return res.json({ success: true, cycle: null, message: "No cycle defined for this month" });

    res.json({ success: true, cycle: r.recordset[0] });
  } catch (err) {
    fail(res, err, "Could not load current cycle");
  }
});

// ============================================================
//  ASSET LOOKUP  - after a QR scan (value = AssetCode)
//  Returns asset details + whether already verified this cycle
// ============================================================
app.get("/api/asset/:assetCode", async (req, res) => {
  const code = (req.params.assetCode || "").trim();
  try {
    const pool = await poolPromise;

    const a = await pool
      .request()
      .input("code", sql.NVarChar(50), code)
      .query(`SELECT TOP 1 * FROM AssetMasterNew
              WHERE LTRIM(RTRIM(AssetCode)) = LTRIM(RTRIM(@code))`);

    if (a.recordset.length === 0)
      return res.status(404).json({ success: false, error: "Asset not found: " + code });

    const asset = a.recordset[0];

    // current cycle
    const c = await pool.request().query(`
      SELECT TOP 1 CycleId, CycleName FROM AssetAuditCycle
      WHERE IsActive = 1 AND MonthNo = MONTH(GETDATE()) AND YearNo = YEAR(GETDATE())
      ORDER BY CycleId DESC
    `);
    const cycle = c.recordset[0] || null;

    // already verified this cycle?
    let lastVerification = null;
    if (cycle) {
      const v = await pool
        .request()
        .input("cid", sql.Int, cycle.CycleId)
        .input("code", sql.NVarChar(50), asset.AssetCode)
        .query(`SELECT TOP 1 Status, Remark, VerifiedByName, VerifiedDateTime
                FROM AssetAuditLog
                WHERE CycleId = @cid AND LTRIM(RTRIM(AssetCode)) = LTRIM(RTRIM(@code))
                ORDER BY AuditId DESC`);
      lastVerification = v.recordset[0] || null;
    }

    res.json({
      success: true,
      asset: {
        assetCode: asset.AssetCode,
        assetDescription: asset.AssetDescription || asset.AssetName || "",
        locCode: asset.LocCode,
        raw: asset,
      },
      cycle,
      alreadyVerified: !!lastVerification,
      lastVerification,
    });
  } catch (err) {
    fail(res, err, "Asset lookup failed");
  }
});

// ============================================================
//  VERIFY  - record an acknowledgement.
//  body: { assetCode, status: 'OK'|'ISSUE', remark, raiseTicket,
//          user: { empCode, userName, locCode } }
//  On ISSUE + raiseTicket -> also inserts ComplaintDetails so the
//  issue appears in the existing Complaint_Tracker.
// ============================================================
app.post("/api/verify", async (req, res) => {
  const { assetCode, status, remark, raiseTicket, user } = req.body || {};
  const st = (status || "").toUpperCase();

  if (!assetCode) return res.status(400).json({ success: false, error: "assetCode required" });
  if (st !== "OK" && st !== "ISSUE")
    return res.status(400).json({ success: false, error: "status must be OK or ISSUE" });
  if (st === "ISSUE" && !(remark || "").trim())
    return res.status(400).json({ success: false, error: "Remark is required when an issue is found" });

  const u = user || {};
  let pool, tx;
  try {
    pool = await poolPromise;

    // resolve active cycle
    const c = await pool.request().query(`
      SELECT TOP 1 CycleId, StartDate, EndDate FROM AssetAuditCycle
      WHERE IsActive = 1 AND MonthNo = MONTH(GETDATE()) AND YearNo = YEAR(GETDATE())
      ORDER BY CycleId DESC
    `);
    if (c.recordset.length === 0)
      return res.status(400).json({ success: false, error: "No active verification cycle for this month" });
    const cycleId = c.recordset[0].CycleId;

    // asset (for LocCode)
    const a = await pool
      .request()
      .input("code", sql.NVarChar(50), assetCode.trim())
      .query(`SELECT TOP 1 AssetCode, LocCode FROM AssetMasterNew
              WHERE LTRIM(RTRIM(AssetCode)) = LTRIM(RTRIM(@code))`);
    if (a.recordset.length === 0)
      return res.status(404).json({ success: false, error: "Asset not found" });
    const asset = a.recordset[0];

    tx = new sql.Transaction(pool);
    await tx.begin();

    let complaintIssueId = null;

    // optionally raise a ticket (mirrors SubmitTkt.aspx insert)
    if (st === "ISSUE" && raiseTicket) {
      const ins = await new sql.Request(tx)
        .input("LocCode", sql.NVarChar(50), asset.LocCode)
        .input("AssetCode", sql.NVarChar(50), asset.AssetCode)
        .input("UserName", sql.NVarChar(100), u.userName || u.empCode || "AUDIT")
        .input("Issuedescription", sql.NVarChar(sql.MAX), remark.trim())
        .input("EmpCode", sql.NVarChar(50), u.empCode || "")
        .query(`
          INSERT INTO ComplaintDetails
            (IssueDate, LocCode, AssetCode, UserName, ContactNo, Issuedescription,
             ConcernDepartment, IsActive, IsDelete, CreatedOn, EmpCode, ComStatus)
          OUTPUT INSERTED.IssueId
          VALUES
            (GETDATE(), @LocCode, @AssetCode, @UserName, '', @Issuedescription,
             'Maintenance', 1, 0, GETDATE(), @EmpCode, 'Pending')
        `);
      complaintIssueId = ins.recordset && ins.recordset[0] ? ins.recordset[0].IssueId : null;
    }

    // write the audit log
    // const log = await new sql.Request(tx)
      // .input("CycleId", sql.Int, cycleId)
      // .input("AssetCode", sql.NVarChar(50), asset.AssetCode)
      // .input("LocCode", sql.NVarChar(50), asset.LocCode)
      // .input("Status", sql.NVarChar(10), st)
      // .input("Remark", sql.NVarChar(500), (remark || "").trim() || null)
      // .input("VerifiedByEmp", sql.NVarChar(50), u.empCode || null)
      // .input("VerifiedByName", sql.NVarChar(100), u.userName || null)
      // .input("VerifiedByLoc", sql.NVarChar(50), u.locCode || null)
      // .input("ComplaintIssueId", sql.Int, complaintIssueId)
      // .query(`
        // INSERT INTO AssetAuditLog
          // (CycleId, AssetCode, LocCode, Status, Remark,
           // VerifiedByEmp, VerifiedByName, VerifiedByLoc, VerifiedDateTime, ComplaintIssueId)
        // OUTPUT INSERTED.AuditId
        // VALUES
          // (@CycleId, @AssetCode, @LocCode, @Status, @Remark,
           // @VerifiedByEmp, @VerifiedByName, @VerifiedByLoc, GETDATE(), @ComplaintIssueId)
      // `);
// ===========================
// Prepare safe values
// ===========================

const verifiedByEmp =
    u.empCode == null ? null : String(u.empCode);

const verifiedByName =
    u.userName == null ? null : String(u.userName).trim();

const verifiedByLoc =
    u.locCode == null ? null : String(u.locCode);

const assetLoc =
    asset.LocCode == null ? null : String(asset.LocCode);

const assetCodeValue =
    asset.AssetCode == null ? null : String(asset.AssetCode);

const remarkValue =
    remark && remark.trim() !== "" ? remark.trim() : null;

console.log({
    verifiedByEmp,
    verifiedByName,
    verifiedByLoc,
    assetLoc,
    assetCodeValue
});

const request = new sql.Request(tx);

request.input("CycleId", sql.Int, cycleId);
request.input("AssetCode", sql.NVarChar(50), assetCodeValue);
request.input("LocCode", sql.NVarChar(50), assetLoc);
request.input("Status", sql.NVarChar(10), st);
request.input("Remark", sql.NVarChar(500), remarkValue);
request.input("VerifiedByEmp", sql.NVarChar(50), verifiedByEmp);
request.input("VerifiedByName", sql.NVarChar(100), verifiedByName);
request.input("VerifiedByLoc", sql.NVarChar(50), verifiedByLoc);
request.input("ComplaintIssueId", sql.Int, complaintIssueId);

const log = await request.query(`
INSERT INTO AssetAuditLog
(
CycleId,
AssetCode,
LocCode,
Status,
Remark,
VerifiedByEmp,
VerifiedByName,
VerifiedByLoc,
VerifiedDateTime,
ComplaintIssueId
)
OUTPUT INSERTED.AuditId
VALUES
(
@CycleId,
@AssetCode,
@LocCode,
@Status,
@Remark,
@VerifiedByEmp,
@VerifiedByName,
@VerifiedByLoc,
GETDATE(),
@ComplaintIssueId
)
`);
    await tx.commit();

    res.json({
      success: true,
      auditId: log.recordset[0].AuditId,
      ticketRaised: complaintIssueId != null,
      complaintIssueId,
    });
  }catch (err) {
    if (tx) {
        try {
            await tx.rollback();
        } catch (_) {}
    }

    console.log("========== FULL ERROR ==========");
    console.dir(err, { depth: null });

    if (err.originalError) {
        console.log("Original Error:");
        console.dir(err.originalError, { depth: null });
    }

    if (err.precedingErrors) {
        console.log("Preceding Errors:");
        console.dir(err.precedingErrors, { depth: null });
    }

    fail(res, err, "Verification failed");
}
});

// ============================================================
//  ADMIN - list cycles
// ============================================================
app.get("/api/admin/cycles", async (req, res) => {
  try {
    const pool = await poolPromise;
    const r = await pool.request().query(`
      SELECT CycleId, CycleName, MonthNo, YearNo, StartDate, EndDate, IsActive, CreatedBy, CreatedOn
      FROM AssetAuditCycle ORDER BY YearNo DESC, MonthNo DESC
    `);
    res.json({ success: true, cycles: r.recordset });
  } catch (err) {
    fail(res, err, "Could not load cycles");
  }
});

// ============================================================
//  ADMIN - create or update a cycle's window
//  body: { month, year, startDate, endDate, createdBy }
//  Upserts on (month, year).
// ============================================================
app.post("/api/admin/cycle", async (req, res) => {
  const { month, year, startDate, endDate, createdBy } = req.body || {};
  if (!month || !year || !startDate || !endDate)
    return res.status(400).json({ success: false, error: "month, year, startDate, endDate required" });
  if (new Date(startDate) > new Date(endDate))
    return res.status(400).json({ success: false, error: "startDate cannot be after endDate" });

  try {
    const pool = await poolPromise;
    const name =
      ["JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC"][month - 1] +
      "-" + year;

    await pool
      .request()
      .input("name", sql.NVarChar(50), name)
      .input("m", sql.Int, month)
      .input("y", sql.Int, year)
      .input("sd", sql.Date, startDate)
      .input("ed", sql.Date, endDate)
      .input("by", sql.NVarChar(100), createdBy || "admin")
      .query(`
        MERGE AssetAuditCycle AS t
        USING (SELECT @m AS MonthNo, @y AS YearNo) AS s
          ON t.MonthNo = s.MonthNo AND t.YearNo = s.YearNo
        WHEN MATCHED THEN
          UPDATE SET StartDate = @sd, EndDate = @ed, CycleName = @name, IsActive = 1
        WHEN NOT MATCHED THEN
          INSERT (CycleName, MonthNo, YearNo, StartDate, EndDate, IsActive, CreatedBy)
          VALUES (@name, @m, @y, @sd, @ed, 1, @by);
      `);

    res.json({ success: true, cycleName: name });
  } catch (err) {
    fail(res, err, "Could not save cycle");
  }
});

// ============================================================
//  ADMIN - compliance dashboard for a cycle
//  Per location: total assets vs verified vs pending/overdue.
// ============================================================
app.get("/api/admin/compliance", async (req, res) => {
  const cycleId = parseInt(req.query.cycleId);
  if (!cycleId) return res.status(400).json({ success: false, error: "cycleId required" });

  try {
    const pool = await poolPromise;

    // is the window closed? (drives overdue vs pending wording)
    const cyc = await pool
      .request()
      .input("cid", sql.Int, cycleId)
      .query(`SELECT CycleId, CycleName, StartDate, EndDate,
                     CAST(CASE WHEN CAST(GETDATE() AS DATE) > EndDate THEN 1 ELSE 0 END AS BIT) AS IsClosed
              FROM AssetAuditCycle WHERE CycleId = @cid`);
    if (cyc.recordset.length === 0)
      return res.status(404).json({ success: false, error: "Cycle not found" });

    // per-location totals vs distinct verified assets this cycle
    const byLoc = await pool
      .request()
      .input("cid", sql.Int, cycleId)
      .query(`
        SELECT
          am.LocCode,
          COUNT(*) AS TotalAssets,
          SUM(CASE WHEN v.AssetCode IS NOT NULL THEN 1 ELSE 0 END) AS Verified,
          SUM(CASE WHEN v.AssetCode IS NULL THEN 1 ELSE 0 END) AS Pending,
          SUM(CASE WHEN v.Status = 'ISSUE' THEN 1 ELSE 0 END) AS IssuesFound
        FROM AssetMasterNew am
        LEFT JOIN (
            SELECT AssetCode,
                   MAX(CASE WHEN Status = 'ISSUE' THEN 'ISSUE' ELSE 'OK' END) AS Status
            FROM AssetAuditLog
            WHERE CycleId = @cid
            GROUP BY AssetCode
        ) v ON LTRIM(RTRIM(am.AssetCode)) = LTRIM(RTRIM(v.AssetCode))
        WHERE am.AssetId <> 0
        GROUP BY am.LocCode
        ORDER BY am.LocCode
      `);

    const totals = byLoc.recordset.reduce(
      (acc, r) => {
        acc.totalAssets += r.TotalAssets;
        acc.verified += r.Verified;
        acc.pending += r.Pending;
        acc.issuesFound += r.IssuesFound;
        return acc;
      },
      { totalAssets: 0, verified: 0, pending: 0, issuesFound: 0 }
    );

    res.json({
      success: true,
      cycle: cyc.recordset[0],
      totals,
      byLocation: byLoc.recordset,
    });
  } catch (err) {
    fail(res, err, "Could not load compliance");
  }
});

// ============================================================
//  ADMIN - list issues found in a cycle (with ticket links)
// ============================================================
app.get("/api/admin/issues", async (req, res) => {
  const cycleId = parseInt(req.query.cycleId);
  if (!cycleId) return res.status(400).json({ success: false, error: "cycleId required" });
  try {
    const pool = await poolPromise;
    const r = await pool
      .request()
      .input("cid", sql.Int, cycleId)
      .query(`
        SELECT AuditId, AssetCode, LocCode, Remark,
               VerifiedByName, VerifiedDateTime, ComplaintIssueId
        FROM AssetAuditLog
        WHERE CycleId = @cid AND Status = 'ISSUE'
        ORDER BY VerifiedDateTime DESC
      `);
    res.json({ success: true, issues: r.recordset });
  } catch (err) {
    fail(res, err, "Could not load issues");
  }
});

// health
app.get("/api/health", (req, res) => res.json({ success: true, status: "up" }));

const PORT = parseInt(process.env.PORT) || 5500;
app.listen(PORT, () => console.log(`Asset Audit server running on http://localhost:${PORT}`));
   
