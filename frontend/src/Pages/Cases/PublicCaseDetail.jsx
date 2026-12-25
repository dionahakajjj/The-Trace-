

import { Link, useParams } from 'react-router-dom';
import { api } from '../../api.js';
import { Badge, Notice, useLoad } from '../../components/Ui.jsx';
import { S, formatDate } from '../../strings.js';

export default function PublicCaseDetail() {
  const { code } = useParams();
  const item = useLoad(() => api.get(`/api/public/cases/${encodeURIComponent(code)}`), [code]);

  return (
    <>
      <p><Link to="/raste">← Të gjitha rastet</Link></p>
      <Notice kind="error">{item.error}</Notice>
      {item.data && (
        <div className="card">
          <div className="row spread">
            <h1>{item.data.personName}{item.data.personAge != null ? `, ${item.data.personAge}` : ''}</h1>
            <Badge value={item.data.status} map={S.caseStatus} />
          </div>
          <p><strong>Parë së fundi:</strong> {item.data.lastSeenPlace}</p>
          <p>{item.data.summary}</p>
          <p className="muted">Kodi {item.data.code}{item.data.publishedAt ? ` · publikuar ${formatDate(item.data.publishedAt)}` : ''}</p>
        </div>
      )}
    </>
  );
}