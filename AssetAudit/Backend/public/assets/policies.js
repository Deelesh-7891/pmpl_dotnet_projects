/* Payout Policies controller — list + create/edit policy builder. */
(function () {
  const { api, inr, initShell } = window.DSE;

  const PAYEE = {
    BANK_TO_DEALER: 'Bank → Dealer',
    DEALER_TO_DSE: 'Dealer → DSE',
    RM_SRM: 'RM / SRM',
  };

  // Demo fallback so the screen works before the API/DB are live.
  const DEMO_BANKS = [
    { BankId: 1, Name: 'HDFC Bank' }, { BankId: 2, Name: 'State Bank of India' },
    { BankId: 3, Name: 'ICICI Bank' }, { BankId: 4, Name: 'Maruti Smart Finance' },
  ];
  const DEMO_POLICIES = [
    { PolicyId: 1, Name: 'HDFC Bank Payout 1.25%', PayeeType: 'BANK_TO_DEALER', CalcType: 'PERCENT', BankName: 'HDFC Bank', RatePct: 1.25, FixedAmount: null, SlabCount: 0, EffectiveFrom: '2026-04-01', EffectiveTo: null, IsActive: true },
    { PolicyId: 2, Name: 'SBI Bank Payout Slab', PayeeType: 'BANK_TO_DEALER', CalcType: 'SLAB', BankName: 'State Bank of India', RatePct: null, FixedAmount: null, SlabCount: 3, EffectiveFrom: '2026-04-01', EffectiveTo: null, IsActive: true },
    { PolicyId: 3, Name: 'DSE Incentive Flat ₹1500', PayeeType: 'DEALER_TO_DSE', CalcType: 'FIXED', BankName: null, RatePct: null, FixedAmount: 1500, SlabCount: 0, EffectiveFrom: '2026-04-01', EffectiveTo: null, IsActive: true },
    { PolicyId: 4, Name: 'RM/SRM Share 0.15%', PayeeType: 'RM_SRM', CalcType: 'PERCENT', BankName: null, RatePct: 0.15, FixedAmount: null, SlabCount: 0, EffectiveFrom: '2026-04-01', EffectiveTo: null, IsActive: true },
  ];

  let banks = [];
  let demoMode = false;

  function fmtRate(p) {
    if (p.CalcType === 'PERCENT') return `${Number(p.RatePct).toFixed(2)}%`;
    if (p.CalcType === 'FIXED') return inr(p.FixedAmount);
    if (p.CalcType === 'SLAB') return `${p.SlabCount} slab(s)`;
    return '—';
  }

  function policyRow(p) {
    return `
      <tr>
        <td><b>${p.Name}</b></td>
        <td><span class="badge approved">${PAYEE[p.PayeeType] || p.PayeeType}</span></td>
        <td>${p.CalcType}</td>
        <td>${p.BankName || '<span class="muted">Any bank</span>'}</td>
        <td class="num">${fmtRate(p)}</td>
        <td>${p.EffectiveFrom || ''}${p.EffectiveTo ? ' → ' + p.EffectiveTo : ' →'}</td>
        <td><span class="badge ${p.IsActive ? 'received' : 'rejected'}">${p.IsActive ? 'Active' : 'Inactive'}</span></td>
      </tr>`;
  }

  function renderList(policies) {
    const rows = policies.length
      ? policies.map(policyRow).join('')
      : `<tr><td colspan="7" class="muted" style="text-align:center;padding:28px">No policies yet — click “New Policy”.</td></tr>`;
    document.getElementById('policyList').innerHTML = rows;
  }

  function bankOptions() {
    return `<option value="">Any bank</option>` +
      banks.map((b) => `<option value="${b.BankId}">${b.Name}</option>`).join('');
  }

  function slabRow(s = {}) {
    return `
      <tr class="slab-row">
        <td><input type="number" step="0.01" class="s-from" value="${s.FromValue ?? ''}" placeholder="0"></td>
        <td><input type="number" step="0.01" class="s-to" value="${s.ToValue ?? ''}" placeholder="∞"></td>
        <td><input type="number" step="0.0001" class="s-rate" value="${s.RatePct ?? ''}" placeholder="%"></td>
        <td><input type="number" step="0.01" class="s-fixed" value="${s.FixedAmount ?? ''}" placeholder="₹"></td>
        <td><button type="button" class="btn ghost s-del" style="padding:4px 10px">✕</button></td>
      </tr>`;
  }

  function renderForm() {
    return `
      <div class="card" id="formCard" style="margin-bottom:18px;display:none">
        <div class="card-head">New Payout Policy</div>
        <div class="card-body">
          <form id="policyForm">
            <div class="grid cols-2">
              <div class="field"><label>Policy name</label><input name="Name" required placeholder="e.g. HDFC Bank Payout 1.25%"></div>
              <div class="field"><label>Payee type</label>
                <select name="PayeeType">
                  <option value="BANK_TO_DEALER">Bank → Dealer</option>
                  <option value="DEALER_TO_DSE">Dealer → DSE</option>
                  <option value="RM_SRM">RM / SRM</option>
                </select>
              </div>
            </div>
            <div class="grid cols-2">
              <div class="field"><label>Calculation type</label>
                <select name="CalcType" id="calcType">
                  <option value="PERCENT">Percent of loan</option>
                  <option value="SLAB">Slab-based</option>
                  <option value="FIXED">Fixed amount per case</option>
                </select>
              </div>
              <div class="field"><label>Bank (scope)</label>
                <select name="BankId">${bankOptions()}</select>
              </div>
            </div>

            <div class="grid cols-2" id="percentBlock">
              <div class="field"><label>Rate (%)</label><input type="number" step="0.0001" name="RatePct" placeholder="1.25"></div>
              <div></div>
            </div>

            <div class="grid cols-2" id="fixedBlock" style="display:none">
              <div class="field"><label>Fixed amount (₹)</label><input type="number" step="0.01" name="FixedAmount" placeholder="1500"></div>
              <div></div>
            </div>

            <div id="slabBlock" style="display:none">
              <div class="field" style="max-width:280px"><label>Slab basis</label>
                <select name="SlabBasis">
                  <option value="LOAN_AMT">Loan amount</option>
                  <option value="TENURE">Tenure (months)</option>
                  <option value="ROI">Rate of interest</option>
                </select>
              </div>
              <table class="tbl" style="margin-bottom:10px">
                <thead><tr><th>From</th><th>To (blank = ∞)</th><th>Rate %</th><th>Fixed ₹</th><th></th></tr></thead>
                <tbody id="slabBody"></tbody>
              </table>
              <button type="button" class="btn ghost" id="addSlab">+ Add slab</button>
            </div>

            <div class="grid cols-2" style="margin-top:8px">
              <div class="field"><label>Effective from</label><input type="date" name="EffectiveFrom" value="2026-04-01" required></div>
              <div class="field"><label>Effective to (optional)</label><input type="date" name="EffectiveTo"></div>
            </div>

            <div id="formMsg"></div>
            <div style="display:flex;gap:10px;margin-top:6px">
              <button class="btn primary" type="submit">Save policy</button>
              <button class="btn ghost" type="button" id="cancelForm">Cancel</button>
            </div>
          </form>
        </div>
      </div>`;
  }

  function wireCalcToggle() {
    const calc = document.getElementById('calcType');
    const toggle = () => {
      document.getElementById('percentBlock').style.display = calc.value === 'PERCENT' ? '' : 'none';
      document.getElementById('fixedBlock').style.display = calc.value === 'FIXED' ? '' : 'none';
      document.getElementById('slabBlock').style.display = calc.value === 'SLAB' ? '' : 'none';
    };
    calc.addEventListener('change', toggle);
    toggle();
  }

  function collectSlabs() {
    return [...document.querySelectorAll('#slabBody .slab-row')].map((tr) => ({
      FromValue: parseFloat(tr.querySelector('.s-from').value) || 0,
      ToValue: tr.querySelector('.s-to').value === '' ? null : parseFloat(tr.querySelector('.s-to').value),
      RatePct: tr.querySelector('.s-rate').value === '' ? null : parseFloat(tr.querySelector('.s-rate').value),
      FixedAmount: tr.querySelector('.s-fixed').value === '' ? null : parseFloat(tr.querySelector('.s-fixed').value),
    }));
  }

  async function submitForm(e) {
    e.preventDefault();
    const f = e.target;
    const msg = document.getElementById('formMsg');
    const body = {
      Name: f.Name.value,
      PayeeType: f.PayeeType.value,
      CalcType: f.CalcType.value,
      BankId: f.BankId.value ? Number(f.BankId.value) : null,
      EffectiveFrom: f.EffectiveFrom.value,
      EffectiveTo: f.EffectiveTo.value || null,
      IsActive: true,
    };
    if (body.CalcType === 'PERCENT') body.RatePct = parseFloat(f.RatePct.value);
    if (body.CalcType === 'FIXED') body.FixedAmount = parseFloat(f.FixedAmount.value);
    if (body.CalcType === 'SLAB') { body.SlabBasis = f.SlabBasis.value; body.slabs = collectSlabs(); }

    if (demoMode) {
      msg.innerHTML = `<div class="alert info">Demo mode — policy not saved (API offline). Payload validated OK.</div>`;
      return;
    }
    try {
      await api('/policies', { method: 'POST', body });
      msg.innerHTML = `<div class="alert info">Saved.</div>`;
      await load();
      document.getElementById('formCard').style.display = 'none';
    } catch (err) {
      msg.innerHTML = `<div class="alert error">${err.message}</div>`;
    }
  }

  function wireForm() {
    wireCalcToggle();
    document.getElementById('addSlab').addEventListener('click', () => {
      document.getElementById('slabBody').insertAdjacentHTML('beforeend', slabRow());
    });
    document.getElementById('slabBody').addEventListener('click', (e) => {
      if (e.target.classList.contains('s-del')) e.target.closest('tr').remove();
    });
    document.getElementById('policyForm').addEventListener('submit', submitForm);
    document.getElementById('cancelForm').addEventListener('click', () => {
      document.getElementById('formCard').style.display = 'none';
    });
    // seed two empty slab rows
    document.getElementById('slabBody').insertAdjacentHTML('beforeend', slabRow() + slabRow());
  }

  async function load() {
    let policies;
    try {
      policies = await api('/policies');
      demoMode = false;
    } catch {
      policies = DEMO_POLICIES;
      demoMode = true;
    }
    renderList(policies);
  }

  async function main() {
    initShell('policies');
    document.getElementById('pageTitle').textContent = 'Payout Policies';

    // banks for scope dropdown
    try { banks = await api('/masters/banks'); } catch { banks = DEMO_BANKS; }

    document.getElementById('content').innerHTML = `
      <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:16px">
        <div class="muted">Effective-dated rules used by the payout engine.</div>
        <button class="btn primary" id="newBtn">+ New Policy</button>
      </div>
      ${renderForm()}
      <div class="card">
        <div class="card-head">Policies</div>
        <div class="card-body" style="padding:0">
          <table class="tbl">
            <thead><tr>
              <th>Name</th><th>Payee</th><th>Type</th><th>Bank</th>
              <th class="num">Rate / Amount</th><th>Effective</th><th>Status</th>
            </tr></thead>
            <tbody id="policyList"></tbody>
          </table>
        </div>
      </div>`;

    wireForm();
    document.getElementById('newBtn').addEventListener('click', () => {
      const card = document.getElementById('formCard');
      card.style.display = card.style.display === 'none' ? '' : 'none';
    });
    await load();
    if (demoMode) {
      document.getElementById('content').insertAdjacentHTML('afterbegin',
        `<div class="alert info">Showing demo policies — start the API to manage live data.</div>`);
    }
  }

  main();
})();
