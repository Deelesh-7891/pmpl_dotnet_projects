/* Login page controller. */
(function () {
  const { api, Auth, API_BASE } = window.DSE;
  if (Auth.token) { location.href = 'dashboard.html'; return; }
  const msg = document.getElementById('msg');
  document.getElementById('loginForm').addEventListener('submit', async (e) => {
    e.preventDefault();
    msg.innerHTML = '';
    const f = e.target;
    try {
      const data = await api('/auth/login', {
        method: 'POST', auth: false,
        body: { username: f.username.value, password: f.password.value },
      });
      Auth.set(data.token, data.user);
      location.href = 'dashboard.html';
    } catch (err) {
      msg.innerHTML = `<div class="alert error">${err.message}. Is the API running on ${API_BASE}?</div>`;
    }
  });
})();
