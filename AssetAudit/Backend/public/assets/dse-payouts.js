/* DSE Payouts: maker/checker queue (submit -> approve/reject -> pay). */
(function () {
  const { api, inr, initShell, Auth } = window.DSE;

  const DEMO = [
    { EntryId: 11, CaseNo: 'PM-26-0001', PayeeName: 'Vikas Meena', BankName: 'HDFC', LoanAmount: 650000, ComputedAmount: 1500, Status: 'DUE' },
    { EntryId: 12, CaseNo: 'PM-26-0002', PayeeName: 'Pooja Singh', BankName: 'SBI', LoanAmount: 1150000, ComputedAmount: 1500, Status: 'DUE' },
    { EntryId: 13, CaseNo: 'PM-26-0003', PayeeName: 'Rahul Gupta', BankName: 'ICICI', LoanAmount: 720000, ComputedAmount: 1500, Status: 'APPROVED' },
    { EntryId: 14, CaseNo: 'PM-26-0005', PayeeName: 'Vikas Meena', BankName: 'HDFC', LoanAmount: 980000, ComputedAmount: 1500, Status: 'PAID' },
    { EntryId: 15, CaseNo: 'PM-26-0004', PayeeName: 'Vikas Meena', BankName: 'HDFC', LoanAmount: 480000, ComputedAmount: 1500, Status: 'REJECTED', RejectRemarks: 'Duplicate case — already paid under PM-26-0001.' },
  ];

  const STATUS_CLASS = { DUE: 'due', APPROVED: 'approved', PAID: 'received', REJECTED: 'rejected' };
  let demoMode = false;
  let role = '';

  function actionsFor(e) {
    if (demoMode) return `<span class="muted" style="font-size:11.5px">Demo — actions disabled</span>`;
    if (e.Status === 'DUE' && ['ADMIN', 'MANAGER'].includes(role)) {
      return `<button class="btn g sm act" data-act="approve" data-id="${e.EntryId}" style="background:var(--good);color:#fff;border-color:var(--good);padding:4px 10px">Approve</button>
              <button class="btn sm act" data-act="reject" data-id="${e.EntryId}" style="color:var(--danger,#dc2626);padding:4px 10px">Reject</button>`;
    }
    if (e.Status === 'APPROVED' && ['ADMIN', 'ACCOUNTS'].includes(role)) {
      return `<button class="btn primary sm act" data-act="pay" data-id="${e.EntryId}" style="padding:4px 10px">Mark Paid</button>`;
    }
    return '';
  }

  function row(e) {
    const remark = e.Status === 'REJECTED' && e.RejectRemarks
      ? `<div class="muted" style="font-size:11px;margin-top:3px;max-width:220px">“${e.RejectRemarks}”</div>` : '';
    return `
      <tr>
        <td><b>${e.PayeeName || '—'}</b></td>
        <td class="num">${e.CaseNo}</td>
        <td>${e.BankName || ''}</td>
        <td class="num">${inr(e.LoanAmount)}</td>
        <td class="num strong">${inr(e.ComputedAmount)}</td>
        <td><span class="badge ${STATUS_CLASS[e.Status] || ''}">${e.Status}</span>${remark}</td>
        <td class="num">${actionsFor(e)}</td>
      </tr>`;
  }

  function render(entries, demo) {
    demoMode = demo;
    document.getElementById('pageTitle').textContent = 'DSE Payouts';
    const due = entries.filter((e) => e.Status === 'DUE').reduce((s, e) => s + Number(e.ComputedAmount), 0);
    const approved = entries.filter((e) => e.Status === 'APPROVED').reduce((s, e) => s + Number(e.ComputedAmount), 0);
    const paid = entries.filter((e) => e.Status === 'PAID').reduce((s, e) => s + Number(e.ComputedAmount), 0);
    const cards = [
      { label: 'Awaiting Approval', value: due, cls: 'a-amber', ic: '⏳' },
      { label: 'Approved, Unpaid', value: approved, cls: 'a-blue', ic: '✓' },
      { label: 'Paid', value: paid, cls: 'a-green', ic: '₹' },
    ].map((c) => `
      <div class="card stat">
        <div class="stat-row"><div><div class="label">${c.label}</div><div class="value">${inr(c.value)}</div></div>
        <div class="accent ${c.cls}">${c.ic}</div></div>
      </div>`).join('');

    document.getElementById('content').innerHTML = `
      ${demo ? '<div class="alert info">Showing demo data — start the API to review real DSE payouts.</div>' : ''}
      <div class="grid cols-4" style="margin-bottom:18px">${cards}</div>
      <div class="card">
        <div class="card-head">Approval Queue</div>
        <div class="card-body" style="padding:0">
          <table class="tbl">
            <thead><tr><th>DSE</th><th>Case</th><th>Bank</th><th class="num">Loan</th><th class="num">Incentive</th><th>Status</th><th class="num">Action</th></tr></thead>
            <tbody id="rows">${entries.length ? entries.map(row).join('') : `<tr><td colspan="7" class="muted" style="text-align:center;padding:28px">Nothing to review.</td></tr>`}</tbody>
          </table>
        </div>
      </div>`;

    document.getElementById('rows').addEventListener('click', async (e) => {
      const btn = e.target.closest('.act');
      if (!btn) return;
      const id = btn.dataset.id;
      const act = btn.dataset.act;
      let body;
      if (act === 'reject') {
        const remarks = prompt('Reason for rejecting this DSE payout (required):');
        if (remarks === null) return; // cancelled
        if (!remarks.trim()) { alert('A remark is required to reject a payout.'); return; }
        body = { remarks: remarks.trim() };
      }
      try {
        await api(`/payouts/entries/${id}/${act}`, { method: 'POST', body });
        await load();
      } catch (err) {
        alert(err.message);
      }
    });
  }

  async function load() {
    try {
      const entries = await api('/payouts/entries?payeeType=DEALER_TO_DSE');
      render(entries, false);
    } catch {
      render(DEMO, true);
    }
  }

  (async function () {
    initShell('dse');
    role = (Auth.user || {}).appRole || '';
    await load();
  })();
})();
