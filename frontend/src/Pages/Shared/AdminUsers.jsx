import { useState } from 'react';
import { api } from '../../api.js';
import { Badge, Notice, useAction, useLoad } from '../../components/Ui.jsx';
import { S, label } from '../../strings.js';

export default function AdminUsers() {
  const users = useLoad(() => api.get('/api/users'), []);
  const { busy, error, success, run } = useAction();
  const [form, setForm] = useState({ email: '', fullName: '', phone: '' });

  const set = (key) => (e) => setForm({ ...form, [key]: e.target.value });

  const create = async (e) => {
    e.preventDefault();
    const res = await run(() => api.post('/api/users/coordinators', form), 'Koordinatori u krijua. Linku i aktivizimit u dërgua me email.');
    if (res) {
      setForm({ email: '', fullName: '', phone: '' });
      users.reload();
    }
  };

  const setStatus = async (id, status) => {
    await run(() => api.post(`/api/users/${id}/status`, { status }));
    users.reload();
  };

  return (
    <>
      <h1>Përdoruesit</h1>
      <p className="lead">Koordinatorët krijohen vetëm këtu. Nuk ka regjistrim të hapur.</p>
      <Notice kind="error">{error || users.error}</Notice>
      <Notice kind="success">{success}</Notice>

      <div className="card">
        <h2 style={{ marginTop: 0 }}>Krijo koordinator</h2>
        <form onSubmit={create}>
          <div className="form-grid">
            <div><label htmlFor="n">Emri i plotë</label><input id="n" value={form.fullName} onChange={set('fullName')} required /></div>
            <div><label htmlFor="e">Email</label><input id="e" type="email" value={form.email} onChange={set('email')} required /></div>
            <div><label htmlFor="p">Telefoni</label><input id="p" value={form.phone} onChange={set('phone')} required /></div>
          </div>
          <div style={{ marginTop: 14 }}><button className="btn" disabled={busy}>Krijo dhe dërgo ftesë aktivizimi</button></div>
        </form>
      </div>

      <div className="table-wrap">
        <table>
          <thead><tr><th>Emri</th><th>Email</th><th>Roli</th><th>Statusi</th><th>2FA</th><th></th></tr></thead>
          <tbody>
            {(users.data || []).map((u) => (
              <tr key={u.id}>
                <td>{u.fullName}</td>
                <td>{u.email}</td>
                <td>{label(S.roles, u.role)}</td>
                <td><Badge value={u.status} map={S.accountStatus} /></td>
                <td>{u.twoFactorEnabled ? 'Po' : 'Jo'}</td>
                <td>
                  <div className="row">
                    {u.status === 'Active' && <button className="btn ghost small" disabled={busy} onClick={() => setStatus(u.id, 'Suspended')}>Pezullo</button>}
                    {u.status === 'Suspended' && <button className="btn ghost small" disabled={busy} onClick={() => setStatus(u.id, 'Active')}>Riktheje</button>}
                    {u.status !== 'Revoked' && u.status !== 'Pending' && <button className="btn danger small" disabled={busy} onClick={() => setStatus(u.id, 'Revoked')}>Hiq</button>}
   </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  );
}