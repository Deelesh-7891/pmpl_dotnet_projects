/* DMS: read-only list from BankPayout_Dues. */
(function () {
  const { api, initShell } = window.DSE;

  const DEMO = [
    { trans_id: 1, trans_date: '2026-08-27', LOC_CD: 'PEERAGARHI-SAL', VIN: 'MA3ERLF1S00123456', VARIANT_CD: 'ALTO K10 CNG', cust_id: 'C1001', CUST_NAME: 'VIPUL KUMAR', EXECUTIVE: 'CHETAN KANDARI', TEAM_HEAD: 'RAKESH', FINC_NAME: 'HDFC BANK LIMITED', GE1: 'GE-001', Loan_Type: 'IN-HOUSE' },
    { trans_id: 2, trans_date: '2026-08-27', LOC_CD: 'PEERAGARHI-SAL', VIN: 'MA3ERLF1S00654321', VARIANT_CD: 'BALENO', cust_id: 'C1002', CUST_NAME: 'BABITA', EXECUTIVE: 'HARSH VARDHAN SINGH', TEAM_HEAD: 'RAKESH', FINC_NAME: 'MAHINDRA & MAHINDRA FINANCIAL SERVICES LTD.', GE1: 'GE-002', Loan_Type: 'MARKET' },
  ];

  let demoMode = false;
  let selectedLoc = '';
  let selectedFinc = '';

  function row(r) {
    return `
      <tr>
        <td class="num">${r.trans_id}</td>
        <td>${(r.trans_date || '').slice(0, 10)}</td>
        <td>${r.LOC_CD || ''}</td>
        <td>${r.VIN || ''}</td>
        <td>${r.VARIANT_CD || ''}</td>
        <td>${r.cust_id || ''}</td>
        <td>${r.CUST_NAME || ''}</td>
        <td>${r.EXECUTIVE || ''}</td>
        <td>${r.TEAM_HEAD || ''}</td>
        <td>${r.FINC_NAME || ''}</td>
        <td>${r.GE1 || ''}</td>
        <td>${r.Loan_Type || ''}</td>
      </tr>`;
  }

  async function loadRows() {
    try { return { data: await api('/dms'), demo: false }; }
    catch { return { data: DEMO, demo: true }; }
  }

  async function render() {
    const { data: allRows, demo } = await loadRows();
    demoMode = demo;

    const locOptions = Array.from(new Set(allRows.map((r) => r.LOC_CD).filter(Boolean))).sort();
    const fincOptions = Array.from(new Set(allRows.map((r) => r.FINC_NAME).filter(Boolean))).sort();

    const rows = allRows.filter((r) =>
      (!selectedLoc || r.LOC_CD === selectedLoc) &&
      (!selectedFinc || r.FINC_NAME === selectedFinc)
    );

    document.getElementById('content').innerHTML = `
      ${demo ? '<div class="alert info">Showing demo data — start the API to see live DMS records.</div>' : ''}
      <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:16px;flex-wrap:wrap;gap:10px">
        <div class="muted">${rows.length} record(s)${(selectedLoc || selectedFinc) ? ` of ${allRows.length}` : ''}</div>
        <div style="display:flex;gap:10px;align-items:center;flex-wrap:wrap">
          <select class="inp" id="locFilter" style="width:auto">
            <option value="">All locations</option>
            ${locOptions.map((v) => `<option value="${v}" ${v === selectedLoc ? 'selected' : ''}>${v}</option>`).join('')}
          </select>
          <select class="inp" id="fincFilter" style="width:auto">
            <option value="">All financiers</option>
            ${fincOptions.map((v) => `<option value="${v}" ${v === selectedFinc ? 'selected' : ''}>${v}</option>`).join('')}
          </select>
        </div>
      </div>
      <div class="card">
        <div class="card-body" style="padding:0;overflow-x:auto">
          <table class="tbl">
            <thead><tr>
              <th>Trans ID</th><th>Trans Date</th><th>Location</th><th>VIN</th><th>Variant</th>
              <th>Cust ID</th><th>Customer</th><th>Executive</th><th>Team Head</th>
              <th>Financier</th><th>GE1</th><th>Loan Type</th>
            </tr></thead>
            <tbody>${rows.length ? rows.map(row).join('') : `<tr><td colspan="12" class="muted" style="text-align:center;padding:28px">No records found.</td></tr>`}</tbody>
          </table>
        </div>
      </div>`;

    document.getElementById('locFilter').addEventListener('change', (e) => {
      selectedLoc = e.target.value;
      render();
    });
    document.getElementById('fincFilter').addEventListener('change', (e) => {
      selectedFinc = e.target.value;
      render();
    });
  }

  async function main() {
    initShell('dms');
    document.getElementById('pageTitle').textContent = 'DMS';
    await render();
  }

  main();
})();
