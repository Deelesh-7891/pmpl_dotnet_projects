/* Dashboard controller. */
(function () {
  const { api, inr, initShell } = window.DSE;

  // Demo fallback so the shell renders before the API/DB are configured.
  const DEMO = {
    totals: [
      { PayeeType: 'BANK_TO_DEALER', TotalComputed: 4820000, TotalSettled: 3510000, Outstanding: 1310000 },
      { PayeeType: 'DEALER_TO_DSE',  TotalComputed: 612000,  TotalSettled: 388000,  Outstanding: 224000 },
      { PayeeType: 'RM_SRM',         TotalComputed: 289000,  TotalSettled: 150000,  Outstanding: 139000 },
    ],
    byBank: [
      { BankName: 'HDFC Bank', Payout: 1980000, Received: 1560000, Outstanding: 420000 },
      { BankName: 'State Bank of India', Payout: 1420000, Received: 980000, Outstanding: 440000 },
      { BankName: 'ICICI Bank', Payout: 890000, Received: 640000, Outstanding: 250000 },
      { BankName: 'Maruti Smart Finance', Payout: 530000, Received: 330000, Outstanding: 200000 },
    ],
  };

  function total(t, type, field) {
    const row = t.find((x) => x.PayeeType === type) || {};
    return Number(row[field] || 0);
  }

  function billCancelBanner(count, demo) {
    if (count <= 0) return '';
    return `
      <a href="bill-cancellations.html" class="card" style="display:flex;align-items:center;gap:12px;padding:13px 18px;margin-bottom:16px;text-decoration:none;color:inherit;border-color:var(--warning)">
        <span class="accent a-amber" style="width:34px;height:34px;font-size:15px">🚫</span>
        <div>
          <b>${count} cancelled bill${count === 1 ? '' : 's'} not processed</b>
          <span class="muted" style="margin-left:6px">picked from MSIL, awaiting review${demo ? ' (demo)' : ''} — click to review</span>
        </div>
      </a>`;
  }

  function render(data, demo) {
    document.getElementById('pageTitle').textContent = 'Dashboard';
    const t = data.totals;
    const cards = [
      { label: 'Bank Payout Due',  value: total(t,'BANK_TO_DEALER','Outstanding'), sub: 'Outstanding from banks', cls: 'a-blue', ic: '🏦' },
      { label: 'Bank Payout Received', value: total(t,'BANK_TO_DEALER','TotalSettled'), sub: 'Reconciled credits', cls: 'a-green', ic: '✓' },
      { label: 'DSE Payout Pending', value: total(t,'DEALER_TO_DSE','Outstanding'), sub: 'Awaiting approval/pay', cls: 'a-amber', ic: '👤' },
      { label: 'RM/SRM Pending', value: total(t,'RM_SRM','Outstanding'), sub: 'Manager share due', cls: 'a-red', ic: '★' },
    ];
    const statCards = cards.map((c) => `
      <div class="card stat">
        <div class="stat-row">
          <div>
            <div class="label">${c.label}</div>
            <div class="value">${inr(c.value)}</div>
            <div class="sub">${c.sub}</div>
          </div>
          <div class="accent ${c.cls}">${c.ic}</div>
        </div>
      </div>`).join('');

    const bankRows = data.byBank.map((b) => `
      <tr>
        <td>${b.BankName}</td>
        <td class="num">${inr(b.Payout)}</td>
        <td class="num">${inr(b.Received)}</td>
        <td class="num"><b>${inr(b.Outstanding)}</b></td>
        <td><span class="badge ${b.Outstanding > 0 ? 'due' : 'received'}">${b.Outstanding > 0 ? 'Pending' : 'Settled'}</span></td>
      </tr>`).join('');

    document.getElementById('content').innerHTML = `
      ${demo ? '<div class="alert info">Showing demo data — start the API (<code>npm run dev</code>) and load the schema to see live figures.</div>' : ''}
      ${billCancelBanner(data.billsNotProcessed, demo)}
      <div class="grid cols-4" style="margin-bottom:18px">${statCards}</div>
      <div class="card">
        <div class="card-head">Bank-wise Payout Dues
          <a href="bank-payouts.html" class="btn ghost" style="padding:5px 12px">View all</a>
        </div>
        <div class="card-body" style="padding:0">
          <table class="tbl">
            <thead><tr>
              <th>Bank</th><th class="num">Total Payout</th><th class="num">Received</th>
              <th class="num">Outstanding</th><th>Status</th>
            </tr></thead>
            <tbody>${bankRows}</tbody>
          </table>
        </div>
      </div>`;
  }

  (async function () {
    initShell('dashboard');
    try {
      const data = await api('/payouts/summary');
      let billsNotProcessed = 0;
      try { billsNotProcessed = (await api('/bill-cancellations/summary')).notProcessed; } catch { /* optional */ }
      render({ totals: data.totals || [], byBank: data.byBank || [], billsNotProcessed }, false);
    } catch (err) {
      render({ ...DEMO, billsNotProcessed: 2 }, true);
    }
  })();
})();
