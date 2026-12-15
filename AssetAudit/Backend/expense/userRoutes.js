// ============================================================
//  User management + location mapping (admin only)
//  Reads/writes UserLogins, UserLocationAccess (same tables the
//  rest of the app / legacy PMPLTkt_Mgmt system use).
//  module.exports(app, { sql, poolPromise })
// ============================================================
module.exports = function (app, { sql, poolPromise }) {
  const fail = (res, err, msg) => {
    console.error((msg || "User error") + ":", err.message || err);
    res.status(500).json({ success: false, error: (msg || "Error") + ": " + (err.message || err) });
  };

  // Every route here is admin-only. Caller identifies themselves via
  // x-emp-code header (or ?emp=), same convention as the rest of the app.
  async function requireAdmin(req, res, next) {
    const emp = String(req.get("x-emp-code") || req.query.emp || req.body?.emp || "").trim();
    if (!emp) return res.status(401).json({ success: false, error: "Missing caller identity" });
    try {
      const pool = await poolPromise;
      const r = await pool.request()
        .input("emp", sql.NVarChar(50), emp)
        .query(`SELECT TOP 1 UserType FROM UserLogins WHERE LTRIM(RTRIM(EmpCode)) = LTRIM(RTRIM(@emp))`);
      const userType = r.recordset.length ? String(r.recordset[0].UserType || "") : "";
      if (userType.toUpperCase() !== "ADMIN" && emp.toUpperCase() !== "ADMIN")
        return res.status(403).json({ success: false, error: "Admin access required" });
      next();
    } catch (err) {
      fail(res, err, "Admin check failed");
    }
  }

  app.use("/api/users", requireAdmin);

  // ---------- List users (search + paging) ----------
  app.get("/api/users/list", async (req, res) => {
    const search = (req.query.search || "").toString().trim();
    const limit = Math.min(parseInt(req.query.limit) || 50, 500);
    const offset = parseInt(req.query.offset) || 0;
    try {
      const pool = await poolPromise;
      const rq = pool.request();
      let where = "1=1";
      if (search) {
        rq.input("s", sql.NVarChar(100), "%" + search + "%");
        where += " AND (UserName LIKE @s OR EmpCode LIKE @s OR EmailId LIKE @s OR ContactNo LIKE @s)";
      }
      rq.input("lim", sql.Int, limit);
      rq.input("off", sql.Int, offset);
      const r = await rq.query(`
        SELECT EmpCode, UserName, UserType, LocationId, DepartmentId, DesignationId,
               ContactNo, EmailId, IsActive
        FROM UserLogins
        WHERE ${where}
        ORDER BY UserName
        OFFSET @off ROWS FETCH NEXT @lim ROWS ONLY;
        SELECT COUNT(*) AS total FROM UserLogins WHERE ${where};
      `);
      res.json({ success: true, users: r.recordsets[0], total: r.recordsets[1][0].total, limit, offset });
    } catch (err) {
      fail(res, err, "Could not list users");
    }
  });

  // ---------- Add user ----------
  app.post("/api/users/add", async (req, res) => {
    const b = req.body || {};
    const empCode = (b.empCode || "").toString().trim();
    const userName = (b.userName || "").toString().trim();
    if (!empCode || !userName)
      return res.status(400).json({ success: false, error: "EmpCode and name are required" });

    try {
      const pool = await poolPromise;
      const dup = await pool.request()
        .input("emp", sql.NVarChar(50), empCode)
        .query(`SELECT TOP 1 EmpCode FROM UserLogins WHERE LTRIM(RTRIM(EmpCode)) = LTRIM(RTRIM(@emp))`);
      if (dup.recordset.length > 0)
        return res.status(409).json({ success: false, error: "A user with this EmpCode already exists" });

      await pool.request()
        .input("userName", sql.NVarChar(100), userName)
        .input("userId", sql.NVarChar(50), empCode)
        .input("userType", sql.NVarChar(20), (b.userType || "EMP").toString().trim().toUpperCase())
        .input("locationId", sql.Int, b.locationId ? parseInt(b.locationId) : null)
        .input("deptId", sql.Int, b.departmentId ? parseInt(b.departmentId) : null)
        .input("desigId", sql.Int, b.designationId ? parseInt(b.designationId) : null)
        .input("empCode", sql.NVarChar(50), empCode)
        .input("contact", sql.NVarChar(20), (b.contactNo || "").toString().trim() || null)
        .input("email", sql.NVarChar(150), (b.emailId || "").toString().trim() || null)
        .query(`
          INSERT INTO UserLogins
            (UserName, UserId, Pass, UserType, LocationId, IsActive, DepartmentId, DesignationId, EmpCode, ContactNo, EmailId)
          VALUES
            (@userName, @userId, NULL, @userType, @locationId, 1, @deptId, @desigId, @empCode, @contact, @email)
        `);

      // Seed an empty credential row so the new user is forced through
      // "set password" on first login (same convention as seed_users.sql).
      await pool.request()
        .input("emp", sql.NVarChar(100), empCode)
        .query(`
          IF NOT EXISTS (SELECT 1 FROM UserPasswords WHERE Scope='EMP' AND LoginId=@emp)
          INSERT INTO UserPasswords (Scope, LoginId, PasswordHash, Algo, IsActive, CreatedOn)
          VALUES ('EMP', @emp, '', 'PBKDF2-SHA256', 1, GETDATE());
        `);

      res.json({ success: true, empCode });
    } catch (err) {
      fail(res, err, "Could not add user");
    }
  });

  // ---------- Update user ----------
  app.post("/api/users/update", async (req, res) => {
    const b = req.body || {};
    const empCode = (b.empCode || "").toString().trim();
    if (!empCode) return res.status(400).json({ success: false, error: "empCode is required" });

    try {
      const pool = await poolPromise;
      const exists = await pool.request()
        .input("emp", sql.NVarChar(50), empCode)
        .query(`SELECT TOP 1 EmpCode FROM UserLogins WHERE LTRIM(RTRIM(EmpCode)) = LTRIM(RTRIM(@emp))`);
      if (exists.recordset.length === 0)
        return res.status(404).json({ success: false, error: "Unknown EmpCode" });

      await pool.request()
        .input("emp", sql.NVarChar(50), empCode)
        .input("userName", sql.NVarChar(100), (b.userName || "").toString().trim())
        .input("userType", sql.NVarChar(20), (b.userType || "EMP").toString().trim().toUpperCase())
        .input("locationId", sql.Int, b.locationId ? parseInt(b.locationId) : null)
        .input("deptId", sql.Int, b.departmentId ? parseInt(b.departmentId) : null)
        .input("desigId", sql.Int, b.designationId ? parseInt(b.designationId) : null)
        .input("contact", sql.NVarChar(20), (b.contactNo || "").toString().trim() || null)
        .input("email", sql.NVarChar(150), (b.emailId || "").toString().trim() || null)
        .query(`
          UPDATE UserLogins
             SET UserName = @userName,
                 UserType = @userType,
                 LocationId = @locationId,
                 DepartmentId = @deptId,
                 DesignationId = @desigId,
                 ContactNo = @contact,
                 EmailId = @email
           WHERE LTRIM(RTRIM(EmpCode)) = LTRIM(RTRIM(@emp))
        `);
      res.json({ success: true });
    } catch (err) {
      fail(res, err, "Could not update user");
    }
  });

  // ---------- Soft delete / reactivate ----------
  app.post("/api/users/delete", async (req, res) => {
    const empCode = (req.body?.empCode || "").toString().trim();
    if (!empCode) return res.status(400).json({ success: false, error: "empCode is required" });
    try {
      const pool = await poolPromise;
      await pool.request()
        .input("emp", sql.NVarChar(50), empCode)
        .query(`UPDATE UserLogins SET IsActive = 0 WHERE LTRIM(RTRIM(EmpCode)) = LTRIM(RTRIM(@emp))`);
      res.json({ success: true });
    } catch (err) {
      fail(res, err, "Could not deactivate user");
    }
  });

  app.post("/api/users/reactivate", async (req, res) => {
    const empCode = (req.body?.empCode || "").toString().trim();
    if (!empCode) return res.status(400).json({ success: false, error: "empCode is required" });
    try {
      const pool = await poolPromise;
      await pool.request()
        .input("emp", sql.NVarChar(50), empCode)
        .query(`UPDATE UserLogins SET IsActive = 1 WHERE LTRIM(RTRIM(EmpCode)) = LTRIM(RTRIM(@emp))`);
      res.json({ success: true });
    } catch (err) {
      fail(res, err, "Could not reactivate user");
    }
  });

  // ---------- All known locations (unscoped — admin sees everything) ----------
  app.get("/api/users/locations-all", async (req, res) => {
    try {
      const pool = await poolPromise;
      const r = await pool.request().query(`
        SELECT DISTINCT LTRIM(RTRIM(LocCode)) AS LocCode, MAX(Locdesc) AS LocName
        FROM AssetMasterNew
        WHERE LocCode IS NOT NULL AND LTRIM(RTRIM(LocCode)) <> ''
        GROUP BY LTRIM(RTRIM(LocCode))
        ORDER BY LTRIM(RTRIM(LocCode))
      `);
      res.json({ success: true, locations: r.recordset });
    } catch (err) {
      fail(res, err, "Could not load locations");
    }
  });

  // ---------- Get a user's location access ----------
  app.get("/api/users/:empCode/locations", async (req, res) => {
    try {
      const pool = await poolPromise;
      const r = await pool.request()
        .input("emp", sql.NVarChar(50), req.params.empCode.trim())
        .query(`SELECT LocCode FROM UserLocationAccess
                WHERE LTRIM(RTRIM(EmpCode)) = LTRIM(RTRIM(@emp)) ORDER BY LocCode`);
      res.json({ success: true, locCodes: r.recordset.map((x) => x.LocCode) });
    } catch (err) {
      fail(res, err, "Could not load user's locations");
    }
  });

  // ---------- Replace a user's location access ----------
  // body: { locCodes: ["GGN","MLV"] }  — empty array = unrestricted (all locations)
  app.post("/api/users/:empCode/locations", async (req, res) => {
    const empCode = req.params.empCode.trim();
    const locCodes = Array.isArray(req.body?.locCodes)
      ? req.body.locCodes.map((x) => String(x).trim()).filter(Boolean)
      : [];
    try {
      const pool = await poolPromise;
      const tx = new sql.Transaction(pool);
      await tx.begin();
      try {
        await new sql.Request(tx)
          .input("emp", sql.NVarChar(50), empCode)
          .query(`DELETE FROM UserLocationAccess WHERE LTRIM(RTRIM(EmpCode)) = LTRIM(RTRIM(@emp))`);
        for (const loc of locCodes) {
          await new sql.Request(tx)
            .input("emp", sql.NVarChar(50), empCode)
            .input("loc", sql.NVarChar(50), loc)
            .query(`INSERT INTO UserLocationAccess (EmpCode, LocCode) VALUES (@emp, @loc)`);
        }
        await tx.commit();
      } catch (err) {
        await tx.rollback();
        throw err;
      }
      res.json({ success: true, locCodes });
    } catch (err) {
      fail(res, err, "Could not save location access");
    }
  });
};
