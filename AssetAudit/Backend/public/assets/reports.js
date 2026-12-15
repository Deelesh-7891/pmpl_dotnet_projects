/* Reports: pick a report, set its date range/month, run, view as a table. */
(function () {
  const { api, inr, initShell } = window.DSE;

  const todayMonth = new Date().toISOString().slice(0, 7);
  const monthStart = todayMonth + '-01';
  const monthEnd = todayMonth + '-28';

  const REPORTS = [
    {
      id: 'total-payout', label: '1. Total Payout (date range)', params: ['from', 'to'],
      path: (p) => `/reports/total-payout?from=${p.from}&to=${p.to}`,
      demo: [{ Cases: 214, Booked: 2841500, Received: 2015300, Outstanding: 826200 }],
    },
    {
      id: 'scheme', label: '2. Scheme Report (date range)', params: ['from', 'to'],
      path: (p) => `/reports/scheme?from=${p.from}&to=${p.to}`,
      demo: [
        { Name: 'HDFC Base 1.25%', Tier: 'BASE', CalcType: 'PERCENT', Cases: 88, Booked: 968000, Received: 720000 },
        { Name: 'HDFC Volume Booster', Tier: 'BOOSTER', CalcType: 'SLAB', Cases: 22, Booked: 41000, Received: 30000 },
        { Name: 'SBI Base Slab', Tier: 'BASE', CalcType: 'SLAB', Cases: 64, Booked: 812000, Received: 640000 },
      ],
    },
    {
      id: 'scheme-location-summary', label: '3. Scheme + Location Summary (monthly)', params: ['month'],
      path: (p) => `/reports/scheme-location?month=${p.month}-01`,
      demo: [
        { BranchName: 'Prem Motors - Jaipur', SchemeName: 'HDFC Base 1.25%', Cases: 30, Booked: 330000, Received: 250000, Pending: 80000 },
        { BranchName: 'Prem Motors - Gurgaon', SchemeName: 'SBI Base Slab', Cases: 18, Booked: 228000, Received: 180000, Pending: 48000 },
      ],
    },
    {
      id: 'scheme-location-detail', label: '4. Scheme + Location Detail (monthly)', params: ['month'],
      path: (p) => `/reports/scheme-location?month=${p.month}-01&detail=1`,
      demo: [
        { CaseNo: 'PM-26-0001', CustomerName: 'Ramesh Chand', BranchName: 'Jaipur', SchemeName: 'HDFC Base', BankName: 'HDFC', LoanAmount: 650000, ComputedAmount: 8125, ReceivedAmount: 8125, Status: 'RECEIVED' },
      ],
    },
    {
      id: 'financier-location', label: '5. Financier + Location Payout (monthly, multi-select)', params: ['month'],
      path: (p) => `/reports/financier-location?month=${p.month}-01`,
      demo: [
        { BankName: 'HDFC Bank', BranchName: 'Jaipur', Cases: 30, Booked: 330000, Received: 250000 },
        { BankName: 'State Bank of India', BranchName: 'Gurgaon', Cases: 18, Booked: 228000, Received: 180000 },
      ],
    },
    {
      id: 'region-financier', label: '6. Region + Financier Payout (monthly)', params: ['month'],
      path: (p) => `/reports/region-financier?month=${p.month}-01`,
      demo: [{ Region: 'Rajasthan', BankName: 'HDFC Bank', Cases: 30, Booked: 330000, Received: 250000 }],
    },
    {
      id: 'aging', label: 'Suggested: Aging Buckets (outstanding bank payout)', params: [],
      path: () => `/reports/aging`,
      demo: [{ Bucket0to30: 210000, Bucket31to60: 96000, Bucket61to90: 40000, Bucket90Plus: 12000 }],
    },
    {
      id: 'gst-register', label: 'Suggested: GST Output Register (for GSTR-1)', params: ['from', 'to'],
      path: (p) => `/reports/gst-register?from=${p.from}&to=${p.to}`,
      demo: [{ InvoiceNo: '31001/25-26/0077', InvoiceDate: '2026-07-21', BranchName: 'Jaipur', BankName: 'ICICI', PlaceOfSupplyState: 'Delhi', TaxableValue: 41794.92, IgstAmount: 7523.08, TotalAmount: 49318 }],
    },
    {
      id: 'dse-incentive', label: 'Suggested: DSE Incentive Report (monthly)', params: ['month'],
      path: (p) => `/reports/dse-incentive?month=${p.month}-01`,
      demo: [{ EmpCode: 'DSE01', FullName: 'Vikas Meena', Cases: 12, Earned: 18000, Paid: 12000, Pending: 6000 }],
    },
  ];

  function paramFields(report) {
    if (report.params.includes('month')) {
      return `<div class="field"><label>Month</label><input type="month" name="month" class="inp" value="${todayMonth}"></div>`;
    }
    if (report.params.includes('from')) {
      return `
        <div class="field"><label>From</label><input type="date" name="from" class="inp" value="${monthStart}"></div>
        <div class="field"><label>To</label><input type="date" name="to" class="inp" value="${monthEnd}"></div>`;
    }
    return '';
  }

  function renderTable(rows) {
    if (!rows || rows.length === 0) return `<div class="muted" style="padding:28px;text-align:center">No data for this range.</div>`;
    const cols = Object.keys(rows[0]);
    const moneyCols = new Set(cols.filter((c) => /amount|booked|received|pending|outstanding|value|earned|paid|tax|bucket/i.test(c)));
    const head = cols.map((c) => `<th ${moneyCols.has(c) ? 'class="num"' : ''}>${c.replace(/([A-Z])/g, ' $1').trim()}</th>`).join('');
    const body = rows.map((r) => `<tr>${cols.map((c) => `<td ${moneyCols.has(c) ? 'class="num"' : ''}>${moneyCols.has(c) ? inr(r[c]) : (r[c] ?? '')}</td>`).join('')}</tr>`).join('');
    return `<table class="tbl"><thead><tr>${head}</tr></thead><tbody>${body}</tbody></table>`;
  }

  async function run(report) {
    const form = document.getElementById('paramsForm');
    const params = {};
    report.params.forEach((p) => (params[p] = form[p]?.value));
    const out = document.getElementById('output');
    out.innerHTML = `<div class="muted" style="padding:28px;text-align:center">Running…</div>`;
    try {
      const data = await api(report.path(params));
      const rows = Array.isArray(data) ? data : [data];
      out.innerHTML = renderTable(rows);
    } catch {
      out.innerHTML = `<div class="alert info" style="margin-bottom:10px">Showing demo data — start the API for live figures.</div>` + renderTable(report.demo);
    }
  }

  function render() {
    document.getElementById('pageTitle').textContent = 'Reports';
    document.getElementById('content').innerHTML = `
      <div class="card" style="margin-bottom:18px">
        <div class="card-body">
          <div class="filters">
            <div class="field" style="min-width:340px"><label>Report</label>
              <select id="reportPicker" class="inp">${REPORTS.map((r) => `<option value="${r.id}">${r.label}</option>`).join('')}</select>
            </div>
            <form id="paramsForm" style="display:flex;gap:10px;align-items:end"></form>
            <button class="btn primary" id="runBtn">Run</button>
          </div>
        </div>
      </div>
      <div class="card"><div class="card-body" id="output" style="padding:0"></div></div>`;

    const picker = document.getElementById('reportPicker');
    const refreshParams = () => {
      const report = REPORTS.find((r) => r.id === picker.value);
      document.getElementById('paramsForm').innerHTML = paramFields(report);
    };
    picker.addEventListener('change', refreshParams);
    document.getElementById('runBtn').addEventListener('click', () => run(REPORTS.find((r) => r.id === picker.value)));
    refreshParams();
    run(REPORTS[0]);
  }

  (function () {
    initShell('reports');
    render();
  })();
})();
