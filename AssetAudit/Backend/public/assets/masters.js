/* Masters: generic tabbed CRUD over every master table. */
(function () {
  const { api, initShell } = window.DSE;

  // Each tab: API path, primary key, and field definitions used for both the
  // table columns and the add/edit form. select fields reference another
  // already-loaded tab's rows via optionsFrom + optionValue/optionLabel.
  const TABS = [
    {
      id: 'brands', label: 'Brands', path: '/masters/brands', pk: 'BrandId',
      fields: [
        { name: 'Name', type: 'text', required: true },
        { name: 'Code', type: 'text', required: true },
        { name: 'IsActive', type: 'checkbox', default: true },
      ],
    },
    {
      id: 'branches', label: 'Branches', path: '/masters/branches', pk: 'BranchId',
      fields: [
        { name: 'Name', type: 'text', required: true },
        { name: 'Code', type: 'text', required: true },
        { name: 'City', type: 'text' },
        { name: 'State', type: 'text' },
        { name: 'GSTIN', type: 'text' },
        { name: 'StateCode', type: 'text', hint: 'used for CGST/SGST vs IGST matching' },
        { name: 'InvoiceSeriesCode', type: 'text', hint: 'e.g. 31001' },
        { name: 'IsActive', type: 'checkbox', default: true },
      ],
    },
    {
      id: 'banks', label: 'Banks', path: '/masters/banks', pk: 'BankId',
      fields: [
        { name: 'Name', type: 'text', required: true },
        { name: 'Code', type: 'text', required: true },
        { name: 'Ifsc', type: 'text' },
        { name: 'IsActive', type: 'checkbox', default: true },
      ],
    },
    {
      id: 'bank-products', label: 'Bank Products', path: '/masters/bank-products', pk: 'ProductId',
      fields: [
        { name: 'BankId', type: 'select', optionsFrom: 'banks', optionValue: 'BankId', optionLabel: 'Name', required: true },
        { name: 'Name', type: 'text', required: true },
        { name: 'Code', type: 'text' },
        { name: 'IsActive', type: 'checkbox', default: true },
      ],
    },
    {
      id: 'models', label: 'Vehicle Models', path: '/masters/models', pk: 'ModelId',
      fields: [
        { name: 'BrandId', type: 'select', optionsFrom: 'brands', optionValue: 'BrandId', optionLabel: 'Name', required: true },
        { name: 'Name', type: 'text', required: true },
        { name: 'IsActive', type: 'checkbox', default: true },
      ],
    },
    {
      id: 'employees', label: 'Employees', path: '/masters/employees', pk: 'EmployeeId',
      fields: [
        { name: 'EmpCode', type: 'text', required: true },
        { name: 'FullName', type: 'text', required: true },
        { name: 'Role', type: 'select', options: ['DSE', 'RM', 'SRM', 'MANAGER'], required: true },
        { name: 'BranchId', type: 'select', optionsFrom: 'branches', optionValue: 'BranchId', optionLabel: 'Name' },
        { name: 'Phone', type: 'text' },
        { name: 'Email', type: 'text' },
        { name: 'IsActive', type: 'checkbox', default: true },
      ],
    },
    {
      id: 'bank-state-gstin', label: 'Bank State GSTIN', path: '/masters/bank-state-gstin', pk: 'BankStateGstinId',
      fields: [
        { name: 'BankId', type: 'select', optionsFrom: 'banks', optionValue: 'BankId', optionLabel: 'Name', required: true },
        { name: 'StateCode', type: 'text', required: true },
        { name: 'Gstin', type: 'text', required: true },
        { name: 'IsActive', type: 'checkbox', default: true },
      ],
    },
    {
      id: 'bank-outlet-map', label: 'Outlet-wise Bankers', path: '/masters/bank-outlet-map', pk: 'MapId',
      fields: [
        { name: 'BankId', type: 'select', optionsFrom: 'banks', optionValue: 'BankId', optionLabel: 'Name', required: true },
        { name: 'BranchId', type: 'select', optionsFrom: 'branches', optionValue: 'BranchId', optionLabel: 'Name', required: true },
        { name: 'IsActive', type: 'checkbox', default: true },
      ],
    },
  ];

  const DEMO_ROWS = {
    brands: [{ BrandId: 1, Name: 'Maruti Arena', Code: 'ARENA', IsActive: true }, { BrandId: 2, Name: 'Maruti NEXA', Code: 'NEXA', IsActive: true }],
    branches: [{ BranchId: 1, Name: 'Prem Motors - Jaipur', Code: 'JAI', City: 'Jaipur', State: 'Rajasthan', GSTIN: '08AABCP2035Q1ZC', StateCode: 'Rajasthan', InvoiceSeriesCode: '31001', IsActive: true }],
    banks: [{ BankId: 1, Name: 'HDFC Bank', Code: 'HDFC', Ifsc: 'HDFC0000001', IsActive: true }, { BankId: 2, Name: 'State Bank of India', Code: 'SBI', Ifsc: 'SBIN0000001', IsActive: true }],
    'bank-products': [{ ProductId: 1, BankId: 1, Name: 'HDFC Car Loan Standard', Code: 'HDFC-STD', IsActive: true }],
    models: [{ ModelId: 1, BrandId: 1, Name: 'Swift', IsActive: true }],
    employees: [{ EmployeeId: 4, EmpCode: 'DSE01', FullName: 'Vikas Meena', Role: 'DSE', BranchId: 1, Phone: '', Email: '', IsActive: true }],
    'bank-state-gstin': [{ BankStateGstinId: 1, BankId: 1, StateCode: 'Rajasthan', Gstin: '08AAACH0997B1Z0', IsActive: true }],
    'bank-outlet-map': [{ MapId: 1, BankId: 1, BranchId: 1, IsActive: true }],
  };

  const cache = {}; // tab.id -> rows, used both for display and select-option lookups
  let activeTabId = TABS[0].id;
  let demoMode = false;
  let editingId = null;

  function tabById(id) { return TABS.find((t) => t.id === id); }

  function fieldInput(tab, field, value) {
    const v = value ?? field.default ?? '';
    if (field.type === 'checkbox') {
      return `<input type="checkbox" name="${field.name}" ${v ? 'checked' : ''} style="width:auto">`;
    }
    if (field.type === 'select') {
      const opts = field.options
        ? field.options.map((o) => `<option value="${o}" ${o === v ? 'selected' : ''}>${o}</option>`)
        : (cache[field.optionsFrom] || []).map((r) => `<option value="${r[field.optionValue]}" ${String(r[field.optionValue]) === String(v) ? 'selected' : ''}>${r[field.optionLabel]}</option>`);
      return `<select name="${field.name}" class="inp">${field.required ? '' : '<option value="">—</option>'}${opts.join('')}</select>`;
    }
    return `<input class="inp" name="${field.name}" value="${v ?? ''}" ${field.required ? 'required' : ''}>`;
  }

  function displayValue(tab, field, row) {
    const v = row[field.name];
    if (field.type === 'checkbox') return v ? '✓' : '';
    if (field.type === 'select') {
      if (field.options) return v ?? '';
      const options = cache[field.optionsFrom] || [];
      const match = options.find((r) => String(r[field.optionValue]) === String(v));
      return match ? match[field.optionLabel] : (v ?? '');
    }
    return v ?? '';
  }

  function formHtml(tab, row) {
    return `
      <div class="card" id="formCard" style="margin-bottom:18px;${row === undefined ? 'display:none' : ''}">
        <div class="card-head" id="formTitle">${row ? `Edit ${tab.label.replace(/s$/, '')}` : `New ${tab.label.replace(/s$/, '')}`}</div>
        <div class="card-body">
          <form id="masterForm">
            <div class="grid cols-2">
              ${tab.fields.map((f) => `
                <div class="field"><label>${f.name}${f.hint ? ` <span class="muted" style="font-weight:400">(${f.hint})</span>` : ''}</label>
                  ${fieldInput(tab, f, row ? row[f.name] : undefined)}
                </div>`).join('')}
            </div>
            <div id="formMsg"></div>
            <div style="display:flex;gap:10px;margin-top:6px">
              <button class="btn primary" type="submit">Save</button>
              <button class="btn ghost" type="button" id="cancelForm">Cancel</button>
            </div>
          </form>
        </div>
      </div>`;
  }

  async function loadAllForOptions() {
    // Pre-load any tab referenced as optionsFrom so selects can render everywhere.
    const needed = new Set();
    TABS.forEach((t) => t.fields.forEach((f) => { if (f.optionsFrom) needed.add(f.optionsFrom); }));
    for (const id of needed) {
      if (cache[id]) continue;
      try { cache[id] = await api(tabById(id).path); }
      catch { cache[id] = DEMO_ROWS[id] || []; }
    }
  }

  async function loadTab(id) {
    const tab = tabById(id);
    try { cache[id] = await api(tab.path); demoMode = false; }
    catch { cache[id] = DEMO_ROWS[id] || []; demoMode = true; }
  }

  function render() {
    const tab = tabById(activeTabId);
    const rows = cache[activeTabId] || [];
    const tabsHtml = TABS.map((t) => `<button class="btn ${t.id === activeTabId ? 'primary' : 'ghost'} tab-btn" data-id="${t.id}" style="padding:7px 14px">${t.label}</button>`).join('');

    const cols = tab.fields.map((f) => `<th ${f.type === 'checkbox' ? '' : ''}>${f.name}</th>`).join('');
    const rowsHtml = rows.length
      ? rows.map((r) => `
          <tr data-id="${r[tab.pk]}">
            ${tab.fields.map((f) => `<td>${displayValue(tab, f, r)}</td>`).join('')}
            <td><button class="btn ghost sm-edit" data-id="${r[tab.pk]}" style="padding:4px 10px">Edit</button></td>
          </tr>`).join('')
      : `<tr><td colspan="${tab.fields.length + 1}" class="muted" style="text-align:center;padding:24px">No records yet.</td></tr>`;

    document.getElementById('content').innerHTML = `
      ${demoMode ? '<div class="alert info">Showing demo data — start the API to manage live masters.</div>' : ''}
      <div style="display:flex;flex-wrap:wrap;gap:8px;margin-bottom:16px">${tabsHtml}</div>
      <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:14px">
        <div class="muted">${tab.label}</div>
        <button class="btn primary" id="newBtn">+ New</button>
      </div>
      ${formHtml(tab)}
      <div class="card">
        <div class="card-body" style="padding:0">
          <table class="tbl">
            <thead><tr>${cols}<th></th></tr></thead>
            <tbody id="rows">${rowsHtml}</tbody>
          </table>
        </div>
      </div>`;

    document.querySelectorAll('.tab-btn').forEach((b) => b.addEventListener('click', () => switchTab(b.dataset.id)));
    document.getElementById('newBtn').addEventListener('click', () => openForm(undefined));
    document.getElementById('rows').addEventListener('click', (e) => {
      if (e.target.classList.contains('sm-edit')) {
        const id = e.target.dataset.id;
        const row = rows.find((r) => String(r[tab.pk]) === String(id));
        openForm(row);
      }
    });
  }

  function openForm(row) {
    editingId = row ? row[tabById(activeTabId).pk] : null;
    document.getElementById('formCard').outerHTML = formHtml(tabById(activeTabId), row);
    document.getElementById('formCard').style.display = '';
    document.getElementById('masterForm').addEventListener('submit', submitForm);
    document.getElementById('cancelForm').addEventListener('click', () => { document.getElementById('formCard').style.display = 'none'; });
    document.getElementById('formCard').scrollIntoView({ behavior: 'smooth', block: 'nearest' });
  }

  async function submitForm(e) {
    e.preventDefault();
    const tab = tabById(activeTabId);
    const f = e.target;
    const msg = document.getElementById('formMsg');
    const body = {};
    tab.fields.forEach((field) => {
      if (field.type === 'checkbox') body[field.name] = f[field.name].checked;
      else if (field.type === 'select' && f[field.name].value === '') body[field.name] = null;
      else if (field.optionValue) body[field.name] = f[field.name].value ? Number(f[field.name].value) : null;
      else body[field.name] = f[field.name].value;
    });

    if (demoMode) { msg.innerHTML = `<div class="alert info">Demo mode — not saved (API offline).</div>`; return; }
    try {
      if (editingId) await api(`${tab.path}/${editingId}`, { method: 'PUT', body });
      else await api(tab.path, { method: 'POST', body });
      msg.innerHTML = `<div class="alert info">Saved.</div>`;
      await loadTab(activeTabId);
      render();
    } catch (err) {
      msg.innerHTML = `<div class="alert error">${err.message}</div>`;
    }
  }

  async function switchTab(id) {
    activeTabId = id;
    if (!cache[id]) await loadTab(id);
    render();
  }

  async function main() {
    initShell('masters');
    document.getElementById('pageTitle').textContent = 'Masters';
    await loadAllForOptions();
    await loadTab(activeTabId);
    render();
  }

  main();
})();
