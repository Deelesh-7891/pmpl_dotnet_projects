/* Shared front-end helpers for the DSE Payout web admin. */
const API_BASE = (() => {
  const dir = location.pathname.replace(/\/[^/]*$/, "");
  if (["localhost", "127.0.0.1"].includes(location.hostname) && location.port === "4010") {
    return "http://localhost:4010/api";   // Live Server dev workflow
  }
  return location.origin + dir + "/api";  // Node-served locally (4010) or in production (premerp.in/bankpayout)
})();

const Auth = {
  get token() { return localStorage.getItem('token'); },
  get user() { try { return JSON.parse(localStorage.getItem('user') || 'null'); } catch { return null; } },
  set(token, user) { localStorage.setItem('token', token); localStorage.setItem('user', JSON.stringify(user)); },
  clear() { localStorage.removeItem('token'); localStorage.removeItem('user'); },
  require() { if (!this.token) location.href = 'index.html'; },
};

async function api(path, { method = 'GET', body, auth = true } = {}) {
  const headers = { 'Content-Type': 'application/json' };
  if (auth && Auth.token) headers.Authorization = `Bearer ${Auth.token}`;
  const res = await fetch(`${API_BASE}${path}`, {
    method, headers, body: body ? JSON.stringify(body) : undefined,
  });
  const data = res.headers.get('content-type')?.includes('json') ? await res.json() : null;
  if (!res.ok) {
    const err = new Error((data && data.error) || `Request failed (${res.status})`);
    err.status = res.status;
    throw err; // callers decide: demo fallback, or handleAuthError() for real expiry
  }
  return data;
}

/**
 * Redirect to login only for a genuine expired session on a real API.
 * Call this in a page's catch when you want strict auth (not demo fallback).
 */
function handleAuthError(err) {
  if (err && err.status === 401) { Auth.clear(); location.href = 'index.html'; return true; }
  return false;
}

/** Format number as Indian Rupees. */
function inr(n) {
  const v = Number(n || 0);
  return '₹' + v.toLocaleString('en-IN', { maximumFractionDigits: 0 });
}

function initShell(activePage) {
  Auth.require();
  const u = Auth.user || {};
  const nav = [
    { section: 'Overview' },
    { id: 'dashboard', label: 'Dashboard', ic: '▤', href: 'dashboard.html' },
    { section: 'Payouts' },
    { id: 'bank', label: 'Bank Payout Dues', ic: '🏦', href: 'bank-payouts.html' },
    { id: 'dse', label: 'DSE Payouts', ic: '👤', href: 'dse-payouts.html' },
    { id: 'reconciliation', label: 'Reconciliation', ic: '⇄', href: 'reconciliation.html' },
    { id: 'invoices', label: 'GST Invoices', ic: '🧾', href: 'invoices.html' },
    { id: 'creditnotes', label: 'Credit Notes', ic: '↩', href: 'credit-notes.html' },
    { id: 'billcancel', label: 'Bill Cancellations', ic: '🚫', href: 'bill-cancellations.html' },
    { section: 'Data' },
    { id: 'cases', label: 'Financed Cases', ic: '🗎', href: 'cases.html' },
    { id: 'dms', label: 'DMS', ic: '🗂', href: 'dms.html' },
    { id: 'policies', label: 'Payout Policies', ic: '⚙', href: 'policies.html' },
    { id: 'scheme-grid', label: 'Monthly Scheme Grid', ic: '▦', href: 'scheme-grid.html' },
    { id: 'masters', label: 'Masters', ic: '≣', href: 'masters.html' },
    { section: 'Insights' },
    { id: 'reports', label: 'Reports', ic: '📊', href: 'reports.html' },
  ];
  const navHtml = nav.map((n) =>
    n.section
      ? `<div class="section">${n.section}</div>`
      : `<a href="${n.href}" class="${n.id === activePage ? 'active' : ''}"><span class="ic">${n.ic}</span>${n.label}</a>`
  ).join('');

  const initials = (u.fullName || u.username || 'U').split(' ').map(s => s[0]).join('').slice(0,2).toUpperCase();

  document.getElementById('shell').innerHTML = `
    <div class="layout">
      <aside class="sidebar">
        <div class="brand">Prem<span>Payout</span></div>
        <nav>${navHtml}</nav>
      </aside>
      <div class="main">
        <div class="topbar">
          <div class="page-title" id="pageTitle"></div>
          <div class="user">
            <span>${u.fullName || u.username || ''} <small class="muted">(${u.appRole || ''})</small></span>
            <div class="avatar">${initials}</div>
            <a href="#" id="logoutBtn" class="muted" title="Logout">⎋</a>
          </div>
        </div>
        <div class="content" id="content"></div>
      </div>
    </div>`;
  document.getElementById('logoutBtn').onclick = (e) => { e.preventDefault(); Auth.clear(); location.href = 'index.html'; };
}

window.DSE = { API_BASE, Auth, api, inr, initShell, handleAuthError };
