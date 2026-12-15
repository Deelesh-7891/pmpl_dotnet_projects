/* Credit Notes: manual review queue for cases cancelled after invoicing. */
(function () {
  const { api, inr, initShell } = window.DSE;

  const DEMO_QUEUE = [
    { CaseId: 9, CaseNo: 'PM-26-0009', CustomerName: 'Imran Sheikh', ChkStatus: 'Cancel', EntryId: 33, ComputedAmount: 11500, InvoiceNo: '31001/25-26/0077', PeriodMonth: '2026-06-01' },
  ];
  const DEMO_NOTES = [
    { CreditNoteId: 1, CaseId: 9, CaseNo: 'PM-26-0009', InvoiceNo: '31001/25-26/0077', Amount: 11500, Status: 'PENDING' },
  ];
  let demoMode = false;

  function row(q) {
    return `
      <tr>
        <td class="num">${q.CaseNo}</td>
        <td>${q.CustomerName}</td>
        <td class="num">${q.InvoiceNo}</td>
        <td>${(q.PeriodMonth || '').slice(0, 7)}</td>
        <td class="num strong">${inr(q.ComputedAmount)}</td>
        <td class="num">${demoMode
          ? '<span class="muted" style="font-size:11.5px">Demo — disabled</span>'
          : `<button class="btn primary sm cn-btn" data-case="${q.CaseId}" data-entry="${q.EntryId}" style="padding:4px 10px">Raise Credit Note</button>`}</td>
      </tr>`;
  }

  function noteRow(n) {
    return `
      <tr>
        <td class="num">${n.CreditNoteId}</td>
        <td class="num">${n.CaseNo || n.CaseId}</td>
        <td class="num strong">${inr(n.Amount)}</td>
        <td><span class="badge ${n.Status === 'APPROVED' ? 'received' : n.Status === 'REJECTED' ? 'rejected' : 'due'}">${n.Status}</span></td>
        <td class="num">${n.Status === 'PENDING' && !demoMode
          ? `<button class="btn g sm appr-btn" data-id="${n.CreditNoteId}" style="background:var(--good);color:#fff;border-color:var(--good);padding:4px 10px">Approve</button>
             <button class="btn sm rej-btn" data-id="${n.CreditNoteId}" style="padding:4px 10px">Reject</button>`
          : ''}</td>
      </tr>`;
  }

  async function loadQueue() {
    try { return { data: await api('/credit-notes/queue'), demo: false }; }
    catch { return { data: DEMO_QUEUE, demo: true }; }
  }

  async function loadNotes() {
    try { return await api('/credit-notes'); }
    catch { return DEMO_NOTES; }
  }

  async function render() {
    const { data: queue, demo } = await loadQueue();
    demoMode = demo;
    const notes = demo ? DEMO_NOTES : await loadNotes();

    document.getElementById('content').innerHTML = `
      ${demo ? '<div class="alert info">Showing demo data — start the API to manage real credit notes.</div>' : ''}
      <div class="card" style="margin-bottom:18px">
        <div class="card-head">Review Queue <span style="font-weight:500;color:var(--muted);font-size:12px">Cases cancelled after their bank payout was invoiced</span></div>
        <div class="card-body" style="padding:0">
          <table class="tbl">
            <thead><tr><th>Case</th><th>Customer</th><th>Invoice</th><th>Period</th><th class="num">Amount</th><th class="num">Action</th></tr></thead>
            <tbody id="queueRows">${queue.length ? queue.map(row).join('') : `<tr><td colspan="6" class="muted" style="text-align:center;padding:28px">Nothing pending review.</td></tr>`}</tbody>
          </table>
        </div>
      </div>
      <div class="card">
        <div class="card-head">Credit Notes</div>
        <div class="card-body" style="padding:0">
          <table class="tbl">
            <thead><tr><th>#</th><th>Case</th><th class="num">Amount</th><th>Status</th><th class="num">Action</th></tr></thead>
            <tbody id="noteRows">${notes.length ? notes.map(noteRow).join('') : `<tr><td colspan="5" class="muted" style="text-align:center;padding:20px">No credit notes yet.</td></tr>`}</tbody>
          </table>
        </div>
      </div>`;

    document.getElementById('queueRows').addEventListener('click', async (e) => {
      const btn = e.target.closest('.cn-btn');
      if (!btn) return;
      try {
        await api('/credit-notes', { method: 'POST', body: { caseId: Number(btn.dataset.case), entryId: Number(btn.dataset.entry), reason: 'Case cancelled after invoicing' } });
        await render();
      } catch (err) { alert(err.message); }
    });

    document.getElementById('noteRows').addEventListener('click', async (e) => {
      const approveBtn = e.target.closest('.appr-btn');
      const rejectBtn = e.target.closest('.rej-btn');
      const btn = approveBtn || rejectBtn;
      if (!btn) return;
      try {
        await api(`/credit-notes/${btn.dataset.id}/${approveBtn ? 'approve' : 'reject'}`, { method: 'POST' });
        await render();
      } catch (err) { alert(err.message); }
    });
  }

  (async function () {
    initShell('creditnotes');
    document.getElementById('pageTitle').textContent = 'Credit Notes';
    await render();
  })();
})();
