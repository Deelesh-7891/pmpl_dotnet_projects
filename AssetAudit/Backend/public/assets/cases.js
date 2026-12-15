/* Financed Cases: list, manual entry, and Excel/CSV upload. */
(function () {
  const { api, inr, initShell, Auth, API_BASE } = window.DSE;

  const DEMO = [
    { CaseId: 1, CaseNo: 'PM-26-0001', CustomerName: 'Ramesh Chand', BankName: 'HDFC Bank', BranchName: 'Prem Motors - Jaipur', DseName: 'Vikas Meena', LoanAmount: 650000, DisbursedDate: '2026-07-05', Status: 'COMPUTED' },
    { CaseId: 2, CaseNo: 'PM-26-0002', CustomerName: 'Sita Devi', BankName: 'State Bank of India', BranchName: 'Prem Motors - Jaipur', DseName: 'Pooja Singh', LoanAmount: 1150000, DisbursedDate: '2026-07-08', Status: 'COMPUTED' },
  ];

  let masters = {};
  let demoMode = false;
  let selectedBankId = '';
  let selectedBranchId = '';
  const selectedIds = new Set();

  function row(c) {
    const canCompute = c.Status === 'BOOKED' || c.Status === 'COMPUTED';
    const label = c.Status === 'COMPUTED' ? 'Recompute' : 'Compute';
    return `
      <tr>
        <td>${canCompute ? `<input type="checkbox" class="rowChk" data-id="${c.CaseId}" ${selectedIds.has(String(c.CaseId)) ? 'checked' : ''}>` : ''}</td>
        <td class="num">${c.CaseNo}</td>
        <td>${(c.DisbursedDate || '').slice(0, 10)}</td>
        <td>${c.CustomerName}</td>
        <td>${c.BankName || ''}</td>
        <td>${c.BranchName || ''}</td>
        <td>${c.DseName || ''}</td>
        <td class="num">${inr(c.LoanAmount)}</td>
        <td><span class="badge ${c.Status === 'CANCELLED' ? 'rejected' : c.Status === 'COMPUTED' ? 'received' : 'due'}">${c.Status}</span></td>
        <td>${canCompute ? `<button class="btn ghost btn-compute" data-id="${c.CaseId}" style="padding:5px 12px">${label}</button>` : ''}</td>
      </tr>`;
  }

  function opts(list, valueKey, labelKey, required) {
    return (required ? '' : '<option value="">—</option>') +
      (list || []).map((x) => `<option value="${x[valueKey]}">${x[labelKey]}</option>`).join('');
  }

  function entryFormHtml() {
    return `
      <div class="card" id="formCard" style="margin-bottom:18px;display:none">
        <div class="card-head">New Financed Case</div>
        <div class="card-body">
          <form id="caseForm">
            <div class="grid cols-2">
              <div class="field"><label>Case No.</label><input class="inp" name="CaseNo" required></div>
              <div class="field"><label>Customer Name</label><input class="inp" name="CustomerName" required></div>
            </div>
            <div class="grid cols-4">
              <div class="field"><label>Brand</label><select class="inp" name="BrandId" required>${opts(masters.brands, 'BrandId', 'Name', true)}</select></div>
              <div class="field"><label>Branch</label><select class="inp" name="BranchId" required>${opts(masters.branches, 'BranchId', 'Name', true)}</select></div>
              <div class="field"><label>Model</label><select class="inp" name="ModelId">${opts(masters.models, 'ModelId', 'Name')}</select></div>
              <div class="field"><label>Bank</label><select class="inp" name="BankId" required>${opts(masters.banks, 'BankId', 'Name', true)}</select></div>
            </div>
            <div class="grid cols-4">
              <div class="field"><label>Loan Amount (₹)</label><input class="inp" type="number" step="0.01" name="LoanAmount" required></div>
              <div class="field"><label>Tenure (months)</label><input class="inp" type="number" name="TenureMonths"></div>
              <div class="field"><label>ROI (%)</label><input class="inp" type="number" step="0.01" name="Roi"></div>
              <div class="field"><label>Disbursed Date</label><input class="inp" type="date" name="DisbursedDate" required></div>
            </div>
            <div class="grid cols-2">
              <div class="field"><label>DSE</label><select class="inp" name="DseId">${opts(masters.dse, 'EmployeeId', 'FullName')}</select></div>
              <div class="field"><label>RM</label><select class="inp" name="RmId">${opts(masters.rm, 'EmployeeId', 'FullName')}</select></div>
            </div>
            <div id="formMsg"></div>
            <div style="display:flex;gap:10px;margin-top:6px">
              <button class="btn primary" type="submit">Save &amp; Compute Payout</button>
              <button class="btn ghost" type="button" id="cancelForm">Cancel</button>
            </div>
          </form>
        </div>
      </div>`;
  }

  async function uploadFile(file) {
    const form = new FormData();
    form.append('file', file);
    const res = await fetch(`${API_BASE}/cases/upload`, {
      method: 'POST',
      headers: { Authorization: `Bearer ${Auth.token}` },
      body: form,
    });
    const data = await res.json();
    if (!res.ok) throw new Error(data.error || 'Upload failed');
    return data;
  }

  async function loadMasters() {
    const [brands, branches, banks, models, employees] = await Promise.all([
      api('/masters/brands').catch(() => []),
      api('/masters/branches').catch(() => []),
      api('/masters/banks').catch(() => []),
      api('/masters/models').catch(() => []),
      api('/masters/employees').catch(() => []),
    ]);
    masters = {
      brands, branches, banks, models,
      dse: employees.filter((e) => e.Role === 'DSE'),
      rm: employees.filter((e) => e.Role === 'RM' || e.Role === 'SRM'),
    };
  }

  async function loadCases() {
    try { return { data: await api('/cases'), demo: false }; }
    catch { return { data: DEMO, demo: true }; }
  }

  async function render() {
    const { data: allCases, demo } = await loadCases();
    demoMode = demo;

    const bankOptions = Array.from(
      new Map(allCases.filter((c) => c.BankId != null).map((c) => [c.BankId, c.BankName])).entries()
    ).sort((a, b) => (a[1] || '').localeCompare(b[1] || ''));

    const branchOptions = Array.from(
      new Map(allCases.filter((c) => c.BranchId != null).map((c) => [c.BranchId, c.BranchName])).entries()
    ).sort((a, b) => (a[1] || '').localeCompare(b[1] || ''));

    const cases = allCases.filter((c) =>
      (!selectedBankId || String(c.BankId) === String(selectedBankId)) &&
      (!selectedBranchId || String(c.BranchId) === String(selectedBranchId))
    );

    // drop selections that fell out of the current filtered view
    const visibleIds = new Set(cases.map((c) => String(c.CaseId)));
    Array.from(selectedIds).forEach((id) => { if (!visibleIds.has(id)) selectedIds.delete(id); });

    const computableCount = cases.filter((c) => c.Status === 'BOOKED' || c.Status === 'COMPUTED').length;

    document.getElementById('content').innerHTML = `
      ${demo ? '<div class="alert info">Showing demo data — start the API to manage real cases.</div>' : ''}
      <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:16px;flex-wrap:wrap;gap:10px">
        <div class="muted">${cases.length} case(s)${(selectedBankId || selectedBranchId) ? ` of ${allCases.length}` : ''}</div>
        <div style="display:flex;gap:10px;align-items:center;flex-wrap:wrap">
          <select class="inp" id="branchFilter" style="width:auto">
            <option value="">All branches</option>
            ${branchOptions.map(([id, name]) => `<option value="${id}" ${String(id) === String(selectedBranchId) ? 'selected' : ''}>${name}</option>`).join('')}
          </select>
          <select class="inp" id="bankFilter" style="width:auto">
            <option value="">All banks</option>
            ${bankOptions.map(([id, name]) => `<option value="${id}" ${String(id) === String(selectedBankId) ? 'selected' : ''}>${name}</option>`).join('')}
          </select>
          <button class="btn primary" id="computeSelectedBtn" ${selectedIds.size ? '' : 'disabled'}>Compute Selected (${selectedIds.size})</button>
          <label class="btn ghost" style="cursor:pointer">Upload Excel/CSV<input type="file" id="uploadInput" accept=".xlsx,.xls,.csv" style="display:none"></label>
          <button class="btn primary" id="newBtn">+ Manual Entry</button>
        </div>
      </div>
      ${entryFormHtml()}
      <div id="uploadMsg"></div>
      <div class="card">
        <div class="card-body" style="padding:0">
          <table class="tbl">
            <thead><tr>
              <th><input type="checkbox" id="selectAllChk" ${computableCount && selectedIds.size === computableCount ? 'checked' : ''}></th>
              <th>Case No.</th><th>Disbursed</th><th>Customer</th><th>Bank</th><th>Branch</th><th>DSE</th>
              <th class="num">Loan</th><th>Status</th><th>Action</th>
            </tr></thead>
            <tbody>${cases.length ? cases.map(row).join('') : `<tr><td colspan="10" class="muted" style="text-align:center;padding:28px">No cases yet.</td></tr>`}</tbody>
          </table>
        </div>
      </div>`;

    document.getElementById('branchFilter').addEventListener('change', (e) => {
      selectedBranchId = e.target.value;
      render();
    });

    document.getElementById('bankFilter').addEventListener('change', (e) => {
      selectedBankId = e.target.value;
      render();
    });

    document.getElementById('newBtn').addEventListener('click', () => {
      const card = document.getElementById('formCard');
      card.style.display = card.style.display === 'none' ? '' : 'none';
    });
    document.getElementById('cancelForm').addEventListener('click', () => { document.getElementById('formCard').style.display = 'none'; });

    document.getElementById('caseForm').addEventListener('submit', async (e) => {
      e.preventDefault();
      const f = e.target;
      const msg = document.getElementById('formMsg');
      const body = {
        CaseNo: f.CaseNo.value, CustomerName: f.CustomerName.value,
        BrandId: Number(f.BrandId.value), BranchId: Number(f.BranchId.value),
        ModelId: f.ModelId.value ? Number(f.ModelId.value) : null,
        BankId: Number(f.BankId.value),
        LoanAmount: Number(f.LoanAmount.value),
        TenureMonths: f.TenureMonths.value ? Number(f.TenureMonths.value) : null,
        Roi: f.Roi.value ? Number(f.Roi.value) : null,
        DisbursedDate: f.DisbursedDate.value,
        DseId: f.DseId.value ? Number(f.DseId.value) : null,
        RmId: f.RmId.value ? Number(f.RmId.value) : null,
      };
      if (demoMode) { msg.innerHTML = `<div class="alert info">Demo mode — start the API to save a real case.</div>`; return; }
      try {
        await api('/cases', { method: 'POST', body });
        msg.innerHTML = `<div class="alert info">Saved and payout computed.</div>`;
        await render();
      } catch (err) {
        msg.innerHTML = `<div class="alert error">${err.message}</div>`;
      }
    });

    document.querySelectorAll('.rowChk').forEach((chk) => {
      chk.addEventListener('change', () => {
        const id = chk.getAttribute('data-id');
        if (chk.checked) selectedIds.add(id); else selectedIds.delete(id);
        const btn = document.getElementById('computeSelectedBtn');
        btn.textContent = `Compute Selected (${selectedIds.size})`;
        btn.disabled = selectedIds.size === 0;
        const all = document.querySelectorAll('.rowChk');
        document.getElementById('selectAllChk').checked = all.length > 0 && Array.from(all).every((c) => c.checked);
      });
    });

    document.getElementById('selectAllChk').addEventListener('change', (e) => {
      document.querySelectorAll('.rowChk').forEach((chk) => {
        chk.checked = e.target.checked;
        const id = chk.getAttribute('data-id');
        if (e.target.checked) selectedIds.add(id); else selectedIds.delete(id);
      });
      const btn = document.getElementById('computeSelectedBtn');
      btn.textContent = `Compute Selected (${selectedIds.size})`;
      btn.disabled = selectedIds.size === 0;
    });

    async function computeOne(id) {
      const result = await api(`/cases/${id}/compute`, { method: 'POST' });
      return (result.payouts || []).length;
    }

    document.getElementById('computeSelectedBtn').addEventListener('click', async () => {
      if (demoMode) { document.getElementById('uploadMsg').innerHTML = `<div class="alert info">Demo mode — start the API to compute real cases.</div>`; return; }
      const ids = Array.from(selectedIds);
      if (!ids.length) return;
      const btn = document.getElementById('computeSelectedBtn');
      btn.disabled = true;
      const msg = document.getElementById('uploadMsg');
      let done = 0, ok = 0, zeroEntry = 0;
      const failures = [];
      for (const id of ids) {
        btn.textContent = `Computing ${++done}/${ids.length}…`;
        try {
          const n = await computeOne(id);
          if (n > 0) ok++; else zeroEntry++;
        } catch (err) {
          failures.push(`Case ${id}: ${err.message}`);
        }
      }
      selectedIds.clear();
      const parts = [`${ok} computed`];
      if (zeroEntry) parts.push(`${zeroEntry} with no matching policy`);
      if (failures.length) parts.push(`${failures.length} failed`);
      msg.innerHTML = `<div class="alert ${failures.length ? 'error' : 'info'}">${ids.length} case(s): ${parts.join(', ')}.${failures.length ? '<br>' + failures.join('<br>') : ''}</div>`;
      await render();
    });

    document.querySelectorAll('.btn-compute').forEach((btn) => {
      btn.addEventListener('click', async () => {
        const id = btn.getAttribute('data-id');
        if (demoMode) { document.getElementById('uploadMsg').innerHTML = `<div class="alert info">Demo mode — start the API to compute a real case.</div>`; return; }
        const original = btn.textContent;
        btn.disabled = true;
        btn.textContent = 'Computing…';
        const msg = document.getElementById('uploadMsg');
        try {
          const n = await computeOne(id);
          msg.innerHTML = n
            ? `<div class="alert info">Case ${id}: ${n} payout entr${n === 1 ? 'y' : 'ies'} computed.</div>`
            : `<div class="alert error">Case ${id}: no matching payout policy found — 0 entries created. Check Payout Policies for this bank/date.</div>`;
          await render();
        } catch (err) {
          btn.disabled = false;
          btn.textContent = original;
          msg.innerHTML = `<div class="alert error">Case ${id}: ${err.message}</div>`;
        }
      });
    });

    document.getElementById('uploadInput').addEventListener('change', async (e) => {
      const file = e.target.files[0];
      if (!file) return;
      const msg = document.getElementById('uploadMsg');
      if (demoMode) { msg.innerHTML = `<div class="alert info">Demo mode — start the API to upload a real file.</div>`; return; }
      msg.innerHTML = `<div class="alert info">Uploading…</div>`;
      try {
        const result = await uploadFile(file);
        msg.innerHTML = `<div class="alert info">${result.rowsOk}/${result.rowsTotal} rows imported${result.rowsFailed ? `, ${result.rowsFailed} failed` : ''}.</div>`;
        await render();
      } catch (err) {
        msg.innerHTML = `<div class="alert error">${err.message}</div>`;
      }
    });
  }

  async function main() {
    initShell('cases');
    document.getElementById('pageTitle').textContent = 'Financed Cases as per Checklist';
    await loadMasters();
    await render();
  }

  main();
})();
