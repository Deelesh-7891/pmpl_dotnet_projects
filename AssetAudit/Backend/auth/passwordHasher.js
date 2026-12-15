// ============================================================
//  PBKDF2-SHA256 password hasher (Node side)
//  Stored format (single string, easy to keep in one column):
//     PBKDF2$sha256$<iterations>$<saltBase64>$<hashBase64>
//
//  MUST stay byte-for-byte compatible with the C# PasswordHasher
//  (App_Code/PasswordHasher.cs) so a password set in either app
//  verifies in the other:
//    - UTF-8 password bytes
//    - HMAC-SHA256
//    - 16-byte random salt, 32-byte derived key
//    - default 100000 iterations
// ============================================================
const crypto = require("crypto");

const ITERATIONS = 100000;
const SALT_BYTES = 16;
const KEY_BYTES = 32;
const DIGEST = "sha256";

/** Hash a plaintext password -> storable string. */
function hashPassword(password, iterations = ITERATIONS) {
  if (password == null || password === "")
    throw new Error("Password is required");
  const salt = crypto.randomBytes(SALT_BYTES);
  const hash = crypto.pbkdf2Sync(
    Buffer.from(String(password), "utf8"),
    salt,
    iterations,
    KEY_BYTES,
    DIGEST
  );
  return `PBKDF2$sha256$${iterations}$${salt.toString("base64")}$${hash.toString("base64")}`;
}

/** Verify a plaintext password against a stored hash string. */
function verifyPassword(password, stored) {
  try {
    if (!stored || password == null) return false;
    const parts = String(stored).split("$");
    // PBKDF2 $ sha256 $ iter $ salt $ hash  -> 5 parts
    if (parts.length !== 5 || parts[0] !== "PBKDF2") return false;
    const iterations = parseInt(parts[2], 10);
    const salt = Buffer.from(parts[3], "base64");
    const expected = Buffer.from(parts[4], "base64");
    const actual = crypto.pbkdf2Sync(
      Buffer.from(String(password), "utf8"),
      salt,
      iterations,
      expected.length,
      DIGEST
    );
    return expected.length === actual.length &&
           crypto.timingSafeEqual(expected, actual);
  } catch (_) {
    return false;
  }
}

module.exports = { hashPassword, verifyPassword, ITERATIONS };
