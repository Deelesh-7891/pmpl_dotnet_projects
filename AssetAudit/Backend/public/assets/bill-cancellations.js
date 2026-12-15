/* Bill Cancellations: cancelled bills picked from MSIL (VIN/VSL matched),
   with a review queue for anything that couldn't be auto-matched. */
(function () {
  const { api, inr, initShell } = window.DSE;

  const DEMO = [
    { BillCancelId: 1, Vin: 'MA3ZFDFSKTC417743', Vsl: '54/VSL/26000002', BillDate: '2026-08-01', CaseNo: 'PM-26-0031', CustomerName: 'Neeraj Lodhi', Action: 'CASE_CANCELLED', Processed: 1 },
    { BillCancelId: 2, Vin: 'MA3JMTB1STCE58442', Vsl: '5/VSL/26000002', BillDate: '2026-08-03', CaseNo: null, CustomerName: null, Action: 'NO_MATCH', Processed: 0 },
    { BillCancelId: 3, Vin: 'MBHHWB13STBC22805', Vsl: '125/VSL/26000001', BillDate: '2026-08-04', CaseNo: null, CustomerName: null, Action: 'NO_MATCH', Processed: 0 },
  ];

  const ACTION_LABEL = { CASE_CANCELLED: 'Case cancelled', QUEUED_CREDIT_NOTE: 'Queued for credit note', NO_MATCH: 'No matching case', PENDING: 'Pending' };
  const ACTION_CLASS = { CASE_CANCELLED: 'rejected', QUEUED_CREDIT_NOTE: 'approved', NO_MATCH: 'due', PENDING: 'due' };
  let demoMode = false;

  function row(b) {
    return `
      <tr>
        <td class="num">${b.Vin || ''}</td>
        <td class="num">${b.Vsl || ''}</td>
        <td>${(b.BillDate || '').slice(0, 10)}</td>
        <td>${b.CaseNo ? `${b.CaseNo} <span class="muted">(${b.CustomerName || ''})</span>` : '<span class="muted">Not found in our system</span>'}</td>
        <td><span class="badge ${ACTION_CLASS[b.Action] || ''}">${ACTION_LABEL[b.Action] || b.Action}</span></td>
        <td class="num">${!b.Processed
          ? (demoMode ? '<span class="muted" style="font-size:11px">Demo</span>' : `<button class="btn ghost sm mark-btn" data-id="${b.BillCancelId}" style="padding:4px 10px">Mark Not To Process</button>`)
          : '<span class="muted" style="font-size:11px">Done</span>'}</td>
      </tr>`;
  }

  async function load() {
    let summary, list;
    try {
      [summary, list] = await Promise.all([api('/bill-cancellations/summary'), api('/bill-cancellations')]);
      demoMode = false;
    } catch {
      summary = { notProcessed: DEMO.filter((d) => !d.Processed).length };
      list = DEMO;
      demoMode = true;
    }

    document.getElementById('content').innerHTML = `
      ${demoMode ? '<div class="alert info">Showing demo data — start the API and configure MSIL_DB_* in .env to pull real cancellations.</div>' : ''}
      <div class="card stat" style="margin-bottom:18px;max-width:340px">
        <div class="stat-row">
          <div><div class="label">Not Processed</div><div class="value">${summary.notProcessed}</div>
            <div class="sub">Cancelled bills awaiting review</div></div>
          <div class="accent a-amber">🚫</div>
        </div>
      </div>
      <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:14px">
        <div class="muted">Picked from MSIL (GD_FDI_Trans) — matched to cases by VIN/VSL</div>
        <button class="btn" id="syncBtn">${demoMode ? 'Sync (needs API)' : 'Run Sync Now'}</button>
      </div>
      <div class="card">
        <div class="card-body" style="padding:0">
          <table class="tbl">
            <thead><tr><th>VIN</th><th>VSL</th><th>Bill Date</th><th>Matched Case</th><th>Action Taken</th><th class="num">Review</th></tr></thead>
            <tbody id="rows">${list.length ? list.map(row).join('') : `<tr><td colspan="6" class="muted" style="text-align:center;padding:28px">No cancellations picked up yet.</td></tr>`}</tbody>
          </table>
        </div>
      </div>`;

    document.getElementById('syncBtn').addEventListener('click', async () => {
      if (demoMode) { alert('Start the API and set MSIL_DB_* in .env to run a real sync.'); return; }
      try { await api('/bill-cancellations/sync', { method: 'POST' }); await load(); }
      catch (err) { alert(err.message); }
    });

    document.getElementById('rows').addEventListener('click', async (e) => {
      const btn = e.target.closest('.mark-btn');
      if (!btn) return;
      try { await api(`/bill-cancellations/${btn.dataset.id}/mark-processed`, { method: 'POST' }); await load(); }
      catch (err) { alert(err.message); }
    });
  }

  (async function () {
    initShell('billcancel');
    document.getElementById('pageTitle').textContent = 'Bill Cancellations';
    await load();
  })();
})();
