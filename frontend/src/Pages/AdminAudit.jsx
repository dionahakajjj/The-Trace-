import { api } from '../../api.js';
import { Notice, useLoad } from '../../components/Ui.jsx';
import { formatDate } from '../../strings.js';

export default function AdminAudit() {
  const audit = useLoad(() => api.get('/api/audit?count=200'), []);

  return (
    <>
      <h1>Auditi</h1>
      <p className="lead">Kush çfarë ka bërë. Çdo lexim i të dhënave të ndjeshme dhe çdo ndryshim regjistrohet.</p>
      <Notice kind="error">{audit.error}</Notice>
      <button className="btn ghost small" onClick={audit.reload} style={{ marginBottom: 12 }}>Rifresko</button>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Koha</th><th>Aktori</th><th>Veprimi</th><th>Objekti</th><th>Detaje</th></tr></thead>
          <tbody>
            {(audit.data || []).map((a) => (
              <tr key={a.id}>
                <td>{formatDate(a.timestamp)}</td>
                <td>{a.actorName}</td>
                <td>{a.action}</td>
                <td>{a.entityType}{a.entityId ? ` #${a.entityId}` : ''}</td>
                <td>{a.details}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  );
}