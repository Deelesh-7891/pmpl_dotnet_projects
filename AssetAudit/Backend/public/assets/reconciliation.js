/* Reconciliation: upload a bank statement, then match/auto-match lines to
   BANK_TO_DEALER payout entries. */
(function () {
  const { api, inr, initShell, Auth, API_BASE } = window.DSE;

  const DEMO_LINES = [
    { LineId: 1, BankName: 'HDFC Bank', TxnDate: '2026-07-05', Amount: 8125, Reference: 'UTR HDFC0072841', MatchStatus: 'MATCHED' },
    { LineId: 2, BankName: 'HDFC Bank', TxnDate: '2026-07-18', Amount: 6000, Reference: 'UTR HDFC0073110', MatchStatus: 'UNMATCHED' },
  ];
  const DEMO_ENTRIES = [
    { EntryId: 3, CaseNo: 'PM-26-0009', CustomerName: 'Imran Sheikh', BankName: 'HDFC Bank', ComputedAmount: 11500, ReceivedAmount: 6000, Status: 'PARTIAL' },
    { EntryId: 4, CaseNo: 'PM-26-0004', CustomerName: 'Kavita Rao', BankName: 'HDFC Bank', ComputedAmount: 6000, ReceivedAmount: 0, Status: 'DUE' },
  ];

  let demoMode = false;
  let selectedLine = null;

  function lineRow(l) {
    return `
      <tr class="pick-line" data-id="${l.LineId}" style="cursor:pointer">
        <td class="num">${l.Reference || l.LineId}</td>
        <td>${l.BankName}</td>
        <td>${(l.TxnDate || '').slice(0, 10)}</td>
        <td class="num">${inr(l.Amount)}</td>
        <td><span class="badge ${l.MatchStatus === 'MATCHED' ? 'received' : l.MatchStatus === 'PARTIAL' ? 'approved' : 'due'}">${l.MatchStatus}</span></td>
      </tr>`;
  }

  function entryRow(e) {
    const outstanding = Number(e.ComputedAmount) - Number(e.ReceivedAmount);
    return `
      <tr>
        <td class="num">${e.CaseNo}</td>
        <td>${e.CustomerName}</td>
        <td>${e.BankName}</td>
        <td class="num">${inr(outstanding)}</td>
        <td><span class="badge due">${e.Status}</span></td>
        <td class="num">${demoMode ? '<span class="muted" style="font-size:11px">Demo</span>' : `<button class="btn primary sm match-btn" data-id="${e.EntryId}" data-outstanding="${outstanding}" style="padding:4px 10px" ${selectedLine ? '' : 'disabled'}>Match</button>`}</td>
      </tr>`;
  }

  async function uploadStatement(file) {
    const form = new FormData();
    form.append('file', file);
    const res = await fetch(`${API_BASE}/reconciliation/upload`, {
      method: 'POST', headers: { Authorization: `Bearer ${Auth.token}` }, body: form,
    });
    const data = await res.json();
    if (!res.ok) throw new Error(data.error || 'Upload failed');
    return data;
  }

  async function loadData() {
    try {
      const [lines, entries] = await Promise.all([api('/reconciliation/lines'), api('/reconciliation/entries')]);
      demoMode = false;
      return { lines, entries };
    } catch {
      demoMode = true;
      return { lines: DEMO_LINES, entries: DEMO_ENTRIES };
    }
  }

  async function render() {
    const { lines, entries } = await loadData();

    document.getElementById('content').innerHTML = `
      ${demoMode ? '<div class="alert info">Showing demo data — start the API to reconcile real statements.</div>' : ''}
      <div class="filters" style="margin-bottom:16px">
        <label class="btn ghost" style="cursor:pointer">Upload Bank Statement<input type="file" id="uploadInput" accept=".xlsx,.xls,.csv" style="display:none"></label>
        <button class="btn primary" id="autoMatchBtn">Auto-match (same bank + exact amount)</button>
        <div id="reconMsg" style="margin-left:12px"></div>
      </div>
      <div class="grid cols-2" style="align-items:start">
        <div class="card">
          <div class="card-head">Bank Statement Lines <span style="font-weight:500;color:var(--muted);font-size:12px">Click a row to select it, then Match against an entry</span></div>
          <div class="card-body" style="padding:0">
            <table class="tbl">
              <thead><tr><th>Reference</th><th>Bank</th><th>Date</th><th class="num">Amount</th><th>Status</th></tr></thead>
              <tbody id="lineRows">${lines.length ? lines.map(lineRow).join('') : `<tr><td colspan="5" class="muted" style="text-align:center;padding:24px">No statement lines yet.</td></tr>`}</tbody>
            </table>
          </div>
        </div>
        <div class="card">
          <div class="card-head">Outstanding Bank Payout Entries</div>
          <div class="card-body" style="padding:0">
            <table class="tbl">
              <thead><tr><th>Case</th><th>Customer</th><th>Bank</th><th class="num">Outstanding</th><th>Status</th><th class="num">Action</th></tr></thead>
              <tbody id="entryRows">${entries.length ? entries.map(entryRow).join('') : `<tr><td colspan="6" class="muted" style="text-align:center;padding:24px">Nothing outstanding.</td></tr>`}</tbody>
            </table>
          </div>
        </div>
      </div>`;

    document.getElementById('uploadInput').addEventListener('change', async (e) => {
      const file = e.target.files[0];
      if (!file) return;
      const msg = document.getElementById('reconMsg');
      if (demoMode) { msg.innerHTML = `<div class="alert info">Demo mode — start the API to upload a real statement.</div>`; return; }
      msg.innerHTML = `<div class="alert info">Uploading…</div>`;
      try {
        const result = await uploadStatement(file);
        msg.innerHTML = `<div class="alert info">${result.rowsOk}/${result.rowsTotal} lines imported.</div>`;
        selectedLine = null;
        await render();
      } catch (err) {
        msg.innerHTML = `<div class="alert error">${err.message}</div>`;
      }
    });

    document.getElementById('autoMatchBtn').addEventListener('click', async () => {
      const msg = document.getElementById('reconMsg');
      if (demoMode) { msg.innerHTML = `<div class="alert info">Demo mode — start the API to auto-match.</div>`; return; }
      try {
        const r = await api('/reconciliation/auto-match', { method: 'POST' });
        msg.innerHTML = `<div class="alert info">Matched ${r.matched} of ${r.linesScanned} unmatched line(s).</div>`;
        await render();
      } catch (err) {
        msg.innerHTML = `<div class="alert error">${err.message}</div>`;
      }
    });

    document.getElementById('lineRows').addEventListener('click', (e) => {
      const tr = e.target.closest('.pick-line');
      if (!tr) return;
      selectedLine = Number(tr.dataset.id);
      document.querySelectorAll('.pick-line').forEach((r) => r.style.background = '');
      tr.style.background = 'var(--primary-soft, #e6efff)';
      document.querySelectorAll('.match-btn').forEach((b) => (b.disabled = false));
    });

    document.getElementById('entryRows').addEventListener('click', async (e) => {
      const btn = e.target.closest('.match-btn');
      if (!btn || !selectedLine) return;
      try {
        await api('/reconciliation/match', { method: 'POST', body: { lineId: selectedLine, entryId: Number(btn.dataset.id), amount: Number(btn.dataset.outstanding) } });
        selectedLine = null;
        await render();
      } catch (err) {
        alert(err.message);
      }
    });
  }

  (async function () {
    initShell('reconciliation');
    document.getElementById('pageTitle').textContent = 'Reconciliation';
    await render();
  })();
})();
