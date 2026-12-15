/* GST Invoices: generate a DRAFT per branch+bank+month, then post to lock. */
(function () {
  const { api, inr, initShell } = window.DSE;

  const DEMO = [
    { InvoiceId: 1, InvoiceNo: '31001/25-26/0077', BranchName: 'Prem Motors - Jaipur', BankName: 'HDFC Bank', PeriodMonth: '2026-06-01', InvoiceDate: '2026-07-21', TaxableValue: 41794.92, CgstAmount: 0, SgstAmount: 0, IgstAmount: 7523.08, TotalAmount: 49318, Status: 'POSTED' },
    { InvoiceId: 2, InvoiceNo: '31001/25-26/0078', BranchName: 'Prem Motors - Jaipur', BankName: 'State Bank of India', PeriodMonth: '2026-07-01', InvoiceDate: '2026-08-01', TaxableValue: 28500, CgstAmount: 2565, SgstAmount: 2565, IgstAmount: 0, TotalAmount: 33630, Status: 'DRAFT' },
  ];

  let branches = [], banks = [], demoMode = false;

  function row(i) {
    return `
      <tr>
        <td class="num">${i.InvoiceNo}</td>
        <td>${i.BranchName}</td>
        <td>${i.BankName}</td>
        <td>${(i.PeriodMonth || '').slice(0, 7)}</td>
        <td class="num">${inr(i.TaxableValue)}</td>
        <td class="num">${inr((i.CgstAmount||0)+(i.SgstAmount||0)+(i.IgstAmount||0))}</td>
        <td class="num strong">${inr(i.TotalAmount)}</td>
        <td><span class="badge ${i.Status === 'POSTED' ? 'received' : 'due'}">${i.Status}</span></td>
        <td class="num">${i.Status === 'DRAFT' ? `<button class="btn primary sm post-btn" data-id="${i.InvoiceId}" style="padding:4px 10px">Post</button>` : ''}</td>
      </tr>`;
  }

  function optList(items, valueKey, labelKey) {
    return items.map((x) => `<option value="${x[valueKey]}">${x[labelKey]}</option>`).join('');
  }

  async function load() {
    let invoices;
    try { invoices = await api('/invoices'); demoMode = false; }
    catch { invoices = DEMO; demoMode = true; }

    document.getElementById('content').innerHTML = `
      ${demoMode ? '<div class="alert info">Showing demo data — start the API to generate real invoices.</div>' : ''}
      <div class="card" style="margin-bottom:18px">
        <div class="card-head">Generate Invoice</div>
        <div class="card-body">
          <form id="genForm" class="grid cols-4" style="align-items:end">
            <div class="field"><label>Branch</label><select name="branchId" class="inp" required>${optList(branches, 'BranchId', 'Name')}</select></div>
            <div class="field"><label>Bank</label><select name="bankId" class="inp" required>${optList(banks, 'BankId', 'Name')}</select></div>
            <div class="field"><label>Month</label><input type="month" name="month" class="inp" required value="${new Date().toISOString().slice(0,7)}"></div>
            <button class="btn primary" type="submit">Generate DRAFT</button>
          </form>
          <div id="genMsg"></div>
        </div>
      </div>
      <div class="card">
        <div class="card-head">Invoices</div>
        <div class="card-body" style="padding:0">
          <table class="tbl">
            <thead><tr><th>Invoice No.</th><th>Branch</th><th>Bank</th><th>Period</th><th class="num">Taxable</th><th class="num">Tax</th><th class="num">Total</th><th>Status</th><th></th></tr></thead>
            <tbody id="rows">${invoices.length ? invoices.map(row).join('') : `<tr><td colspan="9" class="muted" style="text-align:center;padding:28px">No invoices yet.</td></tr>`}</tbody>
          </table>
        </div>
      </div>`;

    document.getElementById('genForm').addEventListener('submit', async (e) => {
      e.preventDefault();
      const msg = document.getElementById('genMsg');
      const f = e.target;
      if (demoMode) { msg.innerHTML = `<div class="alert info">Demo mode — start the API to generate a real invoice.</div>`; return; }
      try {
        await api('/invoices/generate', { method: 'POST', body: { branchId: Number(f.branchId.value), bankId: Number(f.bankId.value), periodMonth: `${f.month.value}-01` } });
        msg.innerHTML = `<div class="alert info">Draft generated.</div>`;
        await load();
      } catch (err) {
        msg.innerHTML = `<div class="alert error">${err.message}</div>`;
      }
    });

    document.getElementById('rows').addEventListener('click', async (e) => {
      const btn = e.target.closest('.post-btn');
      if (!btn) return;
      if (!confirm('Post this invoice? It will lock the covered payout entries.')) return;
      try { await api(`/invoices/${btn.dataset.id}/post`, { method: 'POST' }); await load(); }
      catch (err) { alert(err.message); }
    });
  }

  (async function () {
    initShell('invoices');
    document.getElementById('pageTitle').textContent = 'GST Invoices';
    try { branches = await api('/masters/branches'); } catch { branches = [{ BranchId: 1, Name: 'Prem Motors - Jaipur' }]; }
    try { banks = await api('/masters/banks'); } catch { banks = [{ BankId: 1, Name: 'HDFC Bank' }]; }
    await load();
  })();
})();
