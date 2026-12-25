import { useState } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../../api.js';
import { Badge, Notice, useLoad } from '../../components/Ui.jsx';
import { S, formatDate } from '../../strings.js';

// Moduli A · paneli i stafit: lista e rasteve me filtër sipas statusit
const STATUSES = ['', 'Reported', 'Verified', 'Active', 'Suspended', 'Closed', 'Rejected'];

export default function CasesDashboard() {
  const [status, setStatus] = useState('');
  const cases = useLoad(() => api.get(`/api/cases${status ? `?status=${status}` : ''}`), [status]);

  return (
    <>
      <h1>Rastet</h1>
      <div className="row spread">
        <p className="lead">Raportet e reja kërkojnë verifikim para se të nisë mobilizimi.</p>
        <div>
          <label htmlFor="st" style={{ display: 'inline', marginRight: 8 }}>Statusi</label>
          <select id="st" style={{ width: 'auto' }} value={status} onChange={(e) => setStatus(e.target.value)}>
            {STATUSES.map((s) => <option key={s} value={s}>{s ? S.caseStatus[s] : 'Të gjitha'}</option>)}
          </select>
        </div>
      </div>
      <Notice kind="error">{cases.error}</Notice>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Kodi</th><th>Personi</th><th>Vendi</th><th>Raportuar</th><th>Prioriteti</th><th>Statusi</th><th></th></tr></thead>
          <tbody>
            {(cases.data || []).map((c) => (
              <tr key={c.id}>
                <td>{c.code}</td>
                <td>{c.personName}{c.personAge != null ? `, ${c.personAge}` : ''}</td>
                <td>{c.lastSeenPlace}</td>
                <td>{formatDate(c.reportedAt)}</td>
                <td><Badge value={c.priority} map={S.priority} /></td>
                <td><Badge value={c.status} map={S.caseStatus} /></td>
                <td><Link className="btn small secondary" to={`/paneli/raste/${c.id}`}>Hap</Link></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      {cases.data && cases.data.length === 0 && <p className="muted">Nuk ka raste me këtë filtër.</p>}
    </>
  );
}
