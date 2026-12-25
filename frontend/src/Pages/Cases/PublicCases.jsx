import { Link } from 'react-router-dom';
import { api } from '../../api.js';
import { Badge, Notice, useLoad } from '../../components/Ui.jsx';
import { S } from '../../strings.js';
import PageBanner from '../../components/PageBanner.jsx';
import { PHOTOS } from '../../photos.js';

// Moduli A · lista publike e rasteve të publikuara nga stafi
export default function PublicCases() {
  const cases = useLoad(() => api.get('/api/public/cases'), []);

  return (
    <>
      <PageBanner image={PHOTOS.rockRescue} kicker="Ndihmoni me informacion" title="Raste të hapura">
        Vetëm rastet që stafi i ka verifikuar dhe i ka publikuar. Nëse e keni parë dikë, telefononi 112.
      </PageBanner>
      <Notice kind="error">{cases.error}</Notice>
      {cases.loading && <p className="muted">Duke ngarkuar…</p>}
      {cases.data && cases.data.length === 0 && <p>Aktualisht nuk ka raste të publikuara.</p>}
      <div className="grid">
        {(cases.data || []).map((c) => (
          <Link key={c.code} to={`/raste/${encodeURIComponent(c.code)}`} className="card" style={{ textDecoration: 'none', color: 'inherit' }}>
            <div className="row spread">
              <strong>{c.personName}{c.personAge != null ? `, ${c.personAge}` : ''}</strong>
              <Badge value={c.status} map={S.caseStatus} />
            </div>
            <p className="muted">Parë së fundi: {c.lastSeenPlace}</p>
            <p>{c.summary}</p>
            <span className="muted">{c.code}</span>
          </Link>
        ))}
      </div>
    </>
  );
}