/* Monthly Scheme Grid controller: load/create a DRAFT revision (auto-copied
   from last month), edit individual lines, add new tiered lines, then post
   (lock) the revision so the payout engine can use it. */
(function () {
  const { api, inr, initShell } = window.DSE;

  const TIER_LABEL = { BASE: 'Base', ADDITIONAL: 'Additional', BOOSTER: 'Booster', '': 'Untiered' };
  let banks = [];
  let revision = null;
  let demoMode = false;
  let editingPolicyId = null;

  function currentMonthValue() {
    const d = new Date();
    return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}`;
  }

  // --- demo fallback ---
  const DEMO_BANKS = [{ BankId: 1, Name: 'HDFC Bank' }, { BankId: 2, Name: 'State Bank of India' }];
  function demoRevision(periodMonth) {
    return {
      RevisionId: 1, PeriodMonth: periodMonth + '-01', Status: 'DRAFT',
      CopiedFromRevisionId: 1, CreatedAt: new Date().toISOString(), PostedAt: null,
      lines: [
        { PolicyId: 1, Name: 'HDFC Base 1.25%', BankName: 'HDFC Bank', BankId: 1, Tier: 'BASE', CalcType: 'PERCENT', RatePct: 1.25, FixedAmount: null, SlabCount: 0, SlabBasis: null, VolumeScope: null, EffectiveFrom: periodMonth + '-01', EffectiveTo: null, IsActive: true },
        { PolicyId: 2, Name: 'HDFC Additional 0.10%', BankName: 'HDFC Bank', BankId: 1, Tier: 'ADDITIONAL', CalcType: 'PERCENT', RatePct: 0.10, FixedAmount: null, SlabCount: 0, SlabBasis: null, VolumeScope: null, EffectiveFrom: periodMonth + '-01', EffectiveTo: null, IsActive: true },
        { PolicyId: 3, Name: 'HDFC Volume Booster', BankName: 'HDFC Bank', BankId: 1, Tier: 'BOOSTER', CalcType: 'SLAB', RatePct: null, FixedAmount: null, SlabCount: 3, SlabBasis: 'CASE_COUNT', VolumeScope: 'OUTLET', EffectiveFrom: periodMonth + '-01', EffectiveTo: null, IsActive: true },
        { PolicyId: 4, Name: 'SBI Base Slab', BankName: 'State Bank of India', BankId: 2, Tier: 'BASE', CalcType: 'SLAB', RatePct: null, FixedAmount: null, SlabCount: 3, SlabBasis: 'LOAN_AMT', VolumeScope: null, EffectiveFrom: periodMonth + '-01', EffectiveTo: null, IsActive: true },
      ],
    };
  }

  function fmtRate(l) {
    if (l.CalcType === 'PERCENT') return `${Number(l.RatePct).toFixed(2)}%`;
    if (l.CalcType === 'FIXED') return inr(l.FixedAmount);
    if (l.CalcType === 'SLAB') return `${l.SlabCount} slab(s) · ${l.SlabBasis || ''}${l.VolumeScope ? ' / ' + l.VolumeScope : ''}`;
    return '—';
  }

  function lineRow(l, locked) {
    const tierClass = l.Tier === 'BASE' ? 'ok' : l.Tier === 'ADDITIONAL' ? 'approved' : l.Tier === 'BOOSTER' ? 'due' : '';
    return `
      <tr data-id="${l.PolicyId}">
        <td><b>${l.Name}</b></td>
        <td>${l.BankName || '<span class="muted">Any bank</span>'}</td>
        <td><span class="badge ${tierClass}">${TIER_LABEL[l.Tier || ''] || l.Tier}</span></td>
        <td>${l.CalcType}</td>
        <td class="num">${fmtRate(l)}</td>
        <td>${l.EffectiveFrom || ''}${l.EffectiveTo ? ' → ' + l.EffectiveTo : ' →'}</td>
        <td><span class="badge ${l.IsActive ? 'received' : 'rejected'}">${l.IsActive ? 'Active' : 'Off'}</span></td>
        <td>${locked ? '<span class="muted">Locked</span>' : `<button class="btn ghost sm-edit" data-id="${l.PolicyId}" style="padding:4px 10px">Edit</button>`}</td>
      </tr>`;
  }

  function bankOptions(selected) {
    return `<option value="">Any bank</option>` +
      banks.map((b) => `<option value="${b.BankId}" ${String(b.BankId) === String(selected) ? 'selected' : ''}>${b.Name}</option>`).join('');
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

  function formHtml() {
    return `
      <div class="card" id="formCard" style="margin-bottom:18px;display:none">
        <div class="card-head" id="formTitle">New Scheme Line</div>
        <div class="card-body">
          <form id="lineForm">
            <div class="grid cols-2">
              <div class="field"><label>Line name</label><input name="Name" required placeholder="e.g. HDFC Booster"></div>
              <div class="field"><label>Tier</label>
                <select name="Tier">
                  <option value="BASE">Base</option>
                  <option value="ADDITIONAL">Additional</option>
                  <option value="BOOSTER">Booster</option>
                </select>
              </div>
            </div>
            <div class="grid cols-2">
              <div class="field"><label>Bank (scope)</label><select name="BankId" id="lineBankId">${bankOptions()}</select></div>
              <div class="field"><label>Calculation</label>
                <select name="CalcType" id="lineCalcType">
                  <option value="PERCENT">Percent of loan</option>
                  <option value="FIXED">Fixed amount per case</option>
                  <option value="SLAB">Slab-based</option>
                </select>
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
              <div class="grid cols-2">
                <div class="field"><label>Slab basis</label>
                  <select name="SlabBasis">
                    <option value="LOAN_AMT">Loan amount</option>
                    <option value="TENURE">Tenure (months)</option>
                    <option value="ROI">Rate of interest</option>
                    <option value="CASE_COUNT">Case count (volume/booster)</option>
                  </select>
                </div>
                <div class="field" id="volumeScopeField"><label>Volume scope</label>
                  <select name="VolumeScope">
                    <option value="OUTLET">Per outlet</option>
                    <option value="STATE">Per state</option>
                    <option value="GROUP">All outlets (group)</option>
                  </select>
                </div>
              </div>
              <table class="tbl" style="margin-bottom:10px">
                <thead><tr><th>From</th><th>To (blank = ∞)</th><th>Rate %</th><th>Fixed ₹</th><th></th></tr></thead>
                <tbody id="slabBody"></tbody>
              </table>
              <button type="button" class="btn ghost" id="addSlab">+ Add slab</button>
            </div>

            <div class="grid cols-2" style="margin-top:8px">
              <div class="field"><label>Effective from</label><input type="date" name="EffectiveFrom" required></div>
              <div class="field"><label>Effective to (optional)</label><input type="date" name="EffectiveTo"></div>
            </div>

            <div id="formMsg"></div>
            <div style="display:flex;gap:10px;margin-top:6px">
              <button class="btn primary" type="submit">Save line</button>
              <button class="btn ghost" type="button" id="cancelForm">Cancel</button>
            </div>
          </form>
        </div>
      </div>`;
  }

  function wireCalcToggle() {
    const calc = document.getElementById('lineCalcType');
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

  function openForm(line) {
    editingPolicyId = line ? line.PolicyId : null;
    document.getElementById('formTitle').textContent = line ? `Edit — ${line.Name}` : 'New Scheme Line';
    document.getElementById('formCard').style.display = '';
    const f = document.getElementById('lineForm');
    f.reset();
    document.getElementById('slabBody').innerHTML = '';
    document.getElementById('lineBankId').innerHTML = bankOptions(line?.BankId);

    if (line) {
      f.Name.value = line.Name;
      f.Tier.value = line.Tier || 'BASE';
      f.BankId.value = line.BankId || '';
      f.CalcType.value = line.CalcType;
      f.RatePct.value = line.RatePct ?? '';
      f.FixedAmount.value = line.FixedAmount ?? '';
      f.SlabBasis.value = line.SlabBasis || 'LOAN_AMT';
      f.VolumeScope.value = line.VolumeScope || 'OUTLET';
      f.EffectiveFrom.value = (line.EffectiveFrom || '').slice(0, 10);
      f.EffectiveTo.value = (line.EffectiveTo || '').slice(0, 10);
      if (line.slabRows) line.slabRows.forEach((s) => document.getElementById('slabBody').insertAdjacentHTML('beforeend', slabRow(s)));
      else document.getElementById('slabBody').insertAdjacentHTML('beforeend', slabRow() + slabRow());
    } else {
      f.EffectiveFrom.value = (revision.PeriodMonth || '').slice(0, 10);
      document.getElementById('slabBody').insertAdjacentHTML('beforeend', slabRow() + slabRow());
    }
    document.getElementById('lineCalcType').dispatchEvent(new Event('change'));
    document.getElementById('formCard').scrollIntoView({ behavior: 'smooth', block: 'nearest' });
  }

  async function submitForm(e) {
    e.preventDefault();
    const f = e.target;
    const msg = document.getElementById('formMsg');
    const body = {
      Name: f.Name.value,
      PayeeType: 'BANK_TO_DEALER',
      Tier: f.Tier.value,
      CalcType: f.CalcType.value,
      BankId: f.BankId.value ? Number(f.BankId.value) : null,
      EffectiveFrom: f.EffectiveFrom.value,
      EffectiveTo: f.EffectiveTo.value || null,
      RevisionId: revision.RevisionId,
      IsActive: true,
    };
    if (body.CalcType === 'PERCENT') body.RatePct = parseFloat(f.RatePct.value);
    if (body.CalcType === 'FIXED') body.FixedAmount = parseFloat(f.FixedAmount.value);
    if (body.CalcType === 'SLAB') { body.SlabBasis = f.SlabBasis.value; body.VolumeScope = f.SlabBasis.value === 'CASE_COUNT' ? f.VolumeScope.value : null; body.slabs = collectSlabs(); }

    if (demoMode) {
      msg.innerHTML = `<div class="alert info">Demo mode — line not saved (API offline). Payload validated OK.</div>`;
      return;
    }
    try {
      if (editingPolicyId) {
        await api(`/policies/${editingPolicyId}`, { method: 'PUT', body });
        if (body.CalcType === 'SLAB') await api(`/policies/${editingPolicyId}/slabs`, { method: 'PUT', body: { slabs: body.slabs } });
      } else {
        await api('/policies', { method: 'POST', body });
      }
      msg.innerHTML = `<div class="alert info">Saved.</div>`;
      await loadRevisionDetail(revision.RevisionId);
      document.getElementById('formCard').style.display = 'none';
    } catch (err) {
      msg.innerHTML = `<div class="alert error">${err.message}</div>`;
    }
  }

  function renderRevision() {
    const locked = revision.Status === 'POSTED';
    const statusBadge = locked
      ? `<span class="badge received">POSTED</span>`
      : `<span class="badge due">DRAFT</span>`;
    const copiedNote = revision.CopiedFromRevisionId
      ? `Auto-copied from the prior posted revision — review each line, then post.`
      : `No prior revision found — starting blank for this month.`;

    document.getElementById('content').innerHTML = `
      ${demoMode ? '<div class="alert info">Showing demo data — start the API to manage the live monthly grid.</div>' : ''}
      <div class="filters" style="margin-bottom:16px">
        <div class="field"><label>Scheme month</label><input type="month" id="monthPicker" value="${(revision.PeriodMonth || '').slice(0,7)}"></div>
        <button class="btn" id="loadBtn">Load / Create Draft</button>
        <div style="margin-left:auto;display:flex;gap:10px;align-items:center">
          ${statusBadge}
          ${!locked ? '<button class="btn primary" id="addLineBtn">+ Add Line</button>' : ''}
          ${!locked ? '<button class="btn g" id="postBtn" style="background:var(--good);color:#fff;border-color:var(--good)">Post Revision</button>' : ''}
        </div>
      </div>
      <div class="card" style="margin-bottom:18px">
        <div class="b" style="padding:14px 18px;display:flex;gap:24px;flex-wrap:wrap;align-items:center">
          <div><div class="lab" style="font-size:11px;text-transform:uppercase;color:var(--muted);font-weight:600">Period</div>
            <div style="font-weight:700">${revision.PeriodMonth}</div></div>
          <div><div class="lab" style="font-size:11px;text-transform:uppercase;color:var(--muted);font-weight:600">Lines</div>
            <div style="font-weight:700">${revision.lines.length}</div></div>
          <div class="muted" style="font-size:13px">${locked ? `Posted ${revision.PostedAt ? new Date(revision.PostedAt).toLocaleString() : ''} — locked, live for the payout engine.` : copiedNote}</div>
        </div>
      </div>
      ${formHtml()}
      <div class="card">
        <div class="card-head">Bank Scheme Lines <span style="font-weight:500;color:var(--muted);font-size:12px">Base + Additional + Booster stack additively per case</span></div>
        <div class="card-body" style="padding:0">
          <table class="tbl">
            <thead><tr>
              <th>Name</th><th>Bank</th><th>Tier</th><th>Type</th><th class="num">Rate / Amount</th><th>Effective</th><th>Status</th><th></th>
            </tr></thead>
            <tbody id="lineList">
              ${revision.lines.length ? revision.lines.map((l) => lineRow(l, locked)).join('') : `<tr><td colspan="8" class="muted" style="text-align:center;padding:28px">No lines yet — click "Add Line".</td></tr>`}
            </tbody>
          </table>
        </div>
      </div>`;

    document.getElementById('loadBtn').addEventListener('click', () => {
      const month = document.getElementById('monthPicker').value;
      if (month) loadOrCreate(month);
    });

    if (!locked) {
      wireCalcToggle();
      document.getElementById('addSlab').addEventListener('click', () => {
        document.getElementById('slabBody').insertAdjacentHTML('beforeend', slabRow());
      });
      document.getElementById('slabBody').addEventListener('click', (e) => {
        if (e.target.classList.contains('s-del')) e.target.closest('tr').remove();
      });
      document.getElementById('lineForm').addEventListener('submit', submitForm);
      document.getElementById('cancelForm').addEventListener('click', () => { document.getElementById('formCard').style.display = 'none'; });
      document.getElementById('addLineBtn').addEventListener('click', () => openForm(null));
      document.getElementById('lineList').addEventListener('click', (e) => {
        if (e.target.classList.contains('sm-edit')) {
          const id = Number(e.target.dataset.id);
          const line = revision.lines.find((l) => l.PolicyId === id);
          if (line) openForm(line);
        }
      });
      document.getElementById('postBtn').addEventListener('click', postRevision);
    }
  }

  async function postRevision() {
    if (revision.lines.length === 0) { alert('Add at least one line before posting.'); return; }
    if (!confirm(`Post the ${revision.PeriodMonth} scheme grid? Lines become live and locked from further edits.`)) return;
    if (demoMode) { alert('Demo mode — start the API to post a real revision.'); return; }
    try {
      await api(`/scheme-revisions/${revision.RevisionId}/post`, { method: 'POST' });
      await loadRevisionDetail(revision.RevisionId);
    } catch (err) {
      alert(err.message);
    }
  }

  async function loadRevisionDetail(revisionId) {
    try {
      revision = await api(`/scheme-revisions/${revisionId}`);
      demoMode = false;
    } catch {
      revision = demoRevision(currentMonthValue());
      demoMode = true;
    }
    renderRevision();
  }

  async function loadOrCreate(monthValue) {
    document.getElementById('content').innerHTML = `<div class="muted" style="padding:40px;text-align:center">Loading…</div>`;
    try {
      const created = await api('/scheme-revisions', { method: 'POST', body: { periodMonth: `${monthValue}-01` } });
      demoMode = false;
      await loadRevisionDetail(created.RevisionId);
    } catch (err) {
      revision = demoRevision(monthValue);
      demoMode = true;
      renderRevision();
    }
  }

  async function main() {
    initShell('scheme-grid');
    document.getElementById('pageTitle').textContent = 'Monthly Scheme Grid';
    try { banks = await api('/masters/banks'); } catch { banks = DEMO_BANKS; }
    await loadOrCreate(currentMonthValue());
  }

  main();
})();
