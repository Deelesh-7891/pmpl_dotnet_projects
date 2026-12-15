/* Bank Payout Dues: case-level BANK_TO_DEALER entries with status filter. */
(function () {
  const { api, inr, initShell } = window.DSE;

  const DEMO = [
    { EntryId: 1, CaseNo: 'PM-26-0001', CustomerName: 'Ramesh Chand', BankName: 'HDFC Bank', LoanAmount: 650000, ComputedAmount: 8125, ReceivedAmount: 8125, Status: 'RECEIVED', DisbursedDate: '2026-07-05' },
    { EntryId: 2, CaseNo: 'PM-26-0004', CustomerName: 'Kavita Rao', BankName: 'HDFC Bank', LoanAmount: 480000, ComputedAmount: 6000, ReceivedAmount: 0, Status: 'DUE', DisbursedDate: '2026-07-15' },
    { EntryId: 3, CaseNo: 'PM-26-0009', CustomerName: 'Imran Sheikh', BankName: 'HDFC Bank', LoanAmount: 920000, ComputedAmount: 11500, ReceivedAmount: 6000, Status: 'PARTIAL', DisbursedDate: '2026-06-02' },
    { EntryId: 4, CaseNo: 'PM-26-0012', CustomerName: 'Neha Bansal', BankName: 'State Bank of India', LoanAmount: 710000, ComputedAmount: 7810, ReceivedAmount: 0, Status: 'PENDING_AT_FINANCIER', DisbursedDate: '2026-05-20' },
  ];

  const STATUS_LABEL = { DUE: 'Due', PARTIAL: 'Partial', RECEIVED: 'Received', PENDING_AT_FINANCIER: 'Pending at Financier', CANCELLED: 'Cancelled' };
  const STATUS_CLASS = { DUE: 'due', PARTIAL: 'due', RECEIVED: 'received', PENDING_AT_FINANCIER: 'rejected', CANCELLED: 'rejected' };

  function row(e) {
    return `
      <tr>
        <td class="num">${e.CaseNo}</td>
        <td>${e.CustomerName}</td>
        <td>${e.BankName}</td>
        <td class="num">${inr(e.LoanAmount)}</td>
        <td class="num strong">${inr(e.ComputedAmount)}</td>
        <td class="num">${inr(e.ReceivedAmount)}</td>
        <td><span class="badge ${STATUS_CLASS[e.Status] || ''}">${STATUS_LABEL[e.Status] || e.Status}</span></td>
      </tr>`;
  }

  function summarize(entries) {
    const booked = entries.reduce((s, e) => s + Number(e.ComputedAmount), 0);
    const received = entries.reduce((s, e) => s + Number(e.ReceivedAmount), 0);
    return { booked, received, outstanding: booked - received };
  }

  function render(entries, demo) {
    document.getElementById('pageTitle').textContent = 'Bank Payout Dues';
    const s = summarize(entries);
    const cards = [
      { label: 'Total Booked', value: s.booked, cls: 'a-blue', ic: '🏦' },
      { label: 'Received', value: s.received, cls: 'a-green', ic: '✓' },
      { label: 'Outstanding', value: s.outstanding, cls: 'a-amber', ic: '⏳' },
    ].map((c) => `
      <div class="card stat">
        <div class="stat-row"><div><div class="label">${c.label}</div><div class="value">${inr(c.value)}</div></div>
        <div class="accent ${c.cls}">${c.ic}</div></div>
      </div>`).join('');

    const rows = entries.length ? entries.map(row).join('') : `<tr><td colspan="7" class="muted" style="text-align:center;padding:28px">No entries.</td></tr>`;

    document.getElementById('content').innerHTML = `
      ${demo ? '<div class="alert info">Showing demo data — start the API to see live bank payout entries.</div>' : ''}
      <div class="grid cols-4" style="margin-bottom:18px">${cards}</div>
      <div class="filters">
        <div class="field"><label>Status</label>
          <select id="statusFilter" class="inp">
            <option value="">All</option>
            <option value="DUE">Due</option>
            <option value="PARTIAL">Partial</option>
            <option value="RECEIVED">Received</option>
            <option value="PENDING_AT_FINANCIER">Pending at Financier</option>
          </select>
        </div>
      </div>
      <div class="card">
        <div class="card-head">Bank Payout Entries</div>
        <div class="card-body" style="padding:0">
          <table class="tbl">
            <thead><tr><th>Case</th><th>Customer</th><th>Bank</th><th class="num">Loan</th><th class="num">Payout</th><th class="num">Received</th><th>Status</th></tr></thead>
            <tbody id="rows">${rows}</tbody>
          </table>
        </div>
      </div>`;

    document.getElementById('statusFilter').addEventListener('change', (e) => {
      const v = e.target.value;
      const filtered = v ? entries.filter((x) => x.Status === v) : entries;
      document.getElementById('rows').innerHTML = filtered.length ? filtered.map(row).join('') : `<tr><td colspan="7" class="muted" style="text-align:center;padding:28px">No entries.</td></tr>`;
    });
  }

  (async function () {
    initShell('bank');
    try {
      const entries = await api('/payouts/entries?payeeType=BANK_TO_DEALER');
      render(entries, false);
    } catch {
      render(DEMO, true);
    }
  })();
})();
