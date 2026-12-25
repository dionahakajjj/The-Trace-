import { useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { api } from '../../api.js';
import { Badge, Notice, useAction, useLoad } from '../../components/Ui.jsx';
import MapView from '../../components/MapView.jsx';
import MobilizationPanel from '../../components/MobilizationPanel.jsx';
import { S, formatDate } from '../../strings.js';

// Moduli A · Rastet dhe Operacionet (Diona Hakaj) · detajet e rastit, ciklin e jetës, zonat dhe ditarin
const NEXT_AREA = {
  Planned: [['InProgress', 'Nis kërkimin']],
  InProgress: [['Searched', 'Shëno si kërkuar'], ['Planned', 'Kthe në plan']],
  Searched: [],
};

export default function CaseDetail() {
  const { id } = useParams();
  const detail = useLoad(() => api.get(`/api/cases/${id}`), [id]);
  const { busy, error, success, run } = useAction();
  const [text, setText] = useState('');
  const [summary, setSummary] = useState('');
  const [note, setNote] = useState('');
  const [area, setArea] = useState({ name: '', radiusMeters: 500, notes: '' });
  const [areaPoint, setAreaPoint] = useState(null);

  const c = detail.data;

  const act = async (path, body, okMessage) => {
    const res = await run(() => api.post(`/api/cases/${id}/${path}`, body), okMessage);
    if (res !== undefined) {
      setText('');
      detail.reload();
    }
  };

  const addArea = async (e) => {
    e.preventDefault();
    if (!areaPoint) return;
    const res = await run(() => api.post(`/api/cases/${id}/areas`, {
      name: area.name,
      centerLatitude: areaPoint.lat,
      centerLongitude: areaPoint.lng,
      radiusMeters: Number(area.radiusMeters),
      notes: area.notes || null,
    }), 'Zona u shtua.');
    if (res) {
      setArea({ name: '', radiusMeters: 500, notes: '' });
      setAreaPoint(null);
      detail.reload();
    }
  };

  const setAreaStatus = async (areaId, status) => {
    await run(() => api.post(`/api/cases/areas/${areaId}/status`, { status }));
    detail.reload();
  };

  const addNote = async (e) => {
    e.preventDefault();
    const res = await run(() => api.post(`/api/cases/${id}/notes`, { message: note }));
    if (res) {
      setNote('');
      detail.reload();
    }
  };

  if (detail.loading && !c) return <p className="muted">Duke ngarkuar…</p>;
  if (!c) return <Notice kind="error">{detail.error}</Notice>;

  const p = c.person;
  const markers = [{ lat: p.lastSeenLatitude, lng: p.lastSeenLongitude, label: 'Parë së fundi', color: '#c92a2a' }];
  if (areaPoint) markers.push({ lat: areaPoint.lat, lng: areaPoint.lng, label: 'Zona e re', color: '#1971c2' });
  const areas = c.areas.map((a) => ({
    lat: a.centerLatitude, lng: a.centerLongitude, radius: a.radiusMeters, label: `${a.name} (${S.areaStatus[a.status] || a.status})`,
    color: a.status === 'Searched' ? '#2b8a3e' : a.status === 'InProgress' ? '#e8590c' : '#1971c2',
  }));

  return (
    <>
      <p><Link to="/paneli/raste">← Rastet</Link></p>
      <div className="row spread">
        <h1>{c.code} · {p.fullName}</h1>
        <div className="row"><Badge value={c.status} map={S.caseStatus} /><Badge value={c.priority} map={S.priority} /></div>
      </div>
      <Notice kind="error">{error || detail.error}</Notice>
      <Notice kind="success">{success}</Notice>

      <div className="card">
        <h2 style={{ marginTop: 0 }}>Veprime</h2>
        <label htmlFor="txt">Arsyeja / shënimi (kërkohet për refuzim, pezullim dhe mbyllje)</label>
        <input id="txt" value={text} onChange={(e) => setText(e.target.value)} />
        <div className="row" style={{ marginTop: 12 }}>
          {c.status === 'Reported' && (
            <>
              <button className="btn" disabled={busy} onClick={() => act('verify', {}, 'Rasti u verifikua.')}>Verifiko</button>
              <button className="btn danger" disabled={busy} onClick={() => act('reject', { reason: text })}>Refuzo</button>
            </>
          )}
          {(c.status === 'Verified' || c.status === 'Suspended') && (
            <button className="btn" disabled={busy} onClick={() => act('activate', {}, 'Operacioni u hap. Vullnetarët po ftohen.')}>
              {c.status === 'Verified' ? 'Hap operacionin' : 'Rifillo operacionin'}
            </button>
          )}
          {c.status === 'Active' && (
            <button className="btn secondary" disabled={busy} onClick={() => act('suspend', { reason: text })}>Pezullo</button>
          )}
          {['Verified', 'Active', 'Suspended'].includes(c.status) && (
            <button className="btn danger" disabled={busy} onClick={() => act('close', { note: text }, 'Rasti u mbyll. Vendndodhjet e vullnetarëve u fshinë.')}>Mbyll rastin</button>
          )}
        </div>
      </div>

      {['Verified', 'Active', 'Suspended'].includes(c.status) && (
        <div className="card">
          <h2 style={{ marginTop: 0 }}>Publikimi</h2>
          <p className="muted">
            {c.isPublished ? 'Ky rast është publik.' : 'Ky rast nuk është publik.'} Publikohet vetëm emri, mosha, vendi i përafërt dhe një përmbledhje; asnjë kontakt.
          </p>
          <textarea value={summary || c.publicSummary || ''} onChange={(e) => setSummary(e.target.value)} placeholder="Përmbledhje publike" />
          <div className="row" style={{ marginTop: 10 }}>
            <button className="btn" disabled={busy} onClick={() => act('publish', { summary: summary || c.publicSummary || '' }, 'U publikua.')}>Publiko</button>
            {c.isPublished && <button className="btn ghost" disabled={busy} onClick={() => act('unpublish', {}, 'U hoq nga publikimi.')}>Hiq nga publikimi</button>}
          </div>
        </div>
      )}

      <div className="grid">
        <div className="card">
          <h2 style={{ marginTop: 0 }}>Personi</h2>
          <p><strong>{p.fullName}</strong>{p.age != null ? `, ${p.age} vjeç` : ''} {p.gender}</p>
          <p>{p.description}</p>
          <p className="muted">Parë: {formatDate(p.lastSeenAt)} · {p.lastSeenPlace}</p>
          {c.requiredSkills.length > 0 && <p><strong>Aftësi:</strong> {c.requiredSkills.map((s) => s.name).join(', ')}</p>}
        </div>
        <div className="card">
          <h2 style={{ marginTop: 0 }}>Raportuesi</h2>
          <p>{c.reporterName} {c.reporterRelation ? `(${c.reporterRelation})` : ''}</p>
          <p>{c.reporterPhone}</p>
          <p className="muted">Raportuar: {formatDate(c.reportedAt)}</p>
          {c.rejectionReason && <p><strong>Arsyeja e refuzimit:</strong> {c.rejectionReason}</p>}
          {c.closureNote && <p><strong>Mbyllja:</strong> {c.closureNote}</p>}
        </div>
      </div>

      <h2>Harta dhe zonat e kërkimit</h2>
      <MapView
        center={[p.lastSeenLatitude, p.lastSeenLongitude]}
        zoom={12}
        markers={markers}
        areas={areas}
        onPick={['Verified', 'Active', 'Suspended'].includes(c.status) ? (lat, lng) => setAreaPoint({ lat: Number(lat.toFixed(5)), lng: Number(lng.toFixed(5)) }) : undefined}
      />

      {['Verified', 'Active', 'Suspended'].includes(c.status) && (
        <form className="card" onSubmit={addArea}>
          <h3 style={{ marginTop: 0 }}>Shto zonë (klikoni në hartë për qendrën)</h3>
          <div className="form-grid">
            <div><label htmlFor="an">Emri</label><input id="an" value={area.name} onChange={(e) => setArea({ ...area, name: e.target.value })} required /></div>
            <div><label htmlFor="ar">Rrezja (m)</label><input id="ar" type="number" min="50" max="20000" value={area.radiusMeters} onChange={(e) => setArea({ ...area, radiusMeters: e.target.value })} required /></div>
          </div>
          <label htmlFor="ano">Shënime</label>
          <input id="ano" value={area.notes} onChange={(e) => setArea({ ...area, notes: e.target.value })} />
          <div style={{ marginTop: 12 }}><button className="btn" disabled={busy || !areaPoint}>{areaPoint ? 'Shto zonën' : 'Zgjidhni pikën në hartë'}</button></div>
        </form>
      )}

      <div className="table-wrap">
        <table>
          <thead><tr><th>Zona</th><th>Rrezja</th><th>Statusi</th><th></th></tr></thead>
          <tbody>
            {c.areas.map((a) => (
              <tr key={a.id}>
                <td>{a.name}{a.notes ? <div className="muted">{a.notes}</div> : null}</td>
                <td>{a.radiusMeters} m</td>
                <td><Badge value={a.status} map={S.areaStatus} /></td>
                <td>
                  <div className="row">
                    {(NEXT_AREA[a.status] || []).map(([to, text2]) => (
                      <button key={to} className="btn ghost small" disabled={busy || c.status === 'Closed'} onClick={() => setAreaStatus(a.id, to)}>{text2}</button>
                    ))}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <MobilizationPanel caseId={c.id} caseStatus={c.status} onChanged={detail.reload} />

      <h2>Ditari i operacionit</h2>
      <form className="row" onSubmit={addNote} style={{ marginBottom: 12 }}>
        <input style={{ flex: 1 }} value={note} onChange={(e) => setNote(e.target.value)} placeholder="Shto shënim…" required />
        <button className="btn" disabled={busy}>Shto</button>
      </form>
      <ul className="timeline">
        {[...c.log].reverse().map((l) => (
          <li key={l.id}>
            <div className="when">{formatDate(l.timestamp)} · {l.authorName} · {l.kind}</div>
            {l.message}
          </li>
        ))}
      </ul>
    </>
  );
}