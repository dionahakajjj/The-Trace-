
import { useState } from 'react';
import { api } from '../../api.js';
import { Notice, SkillCheckboxes, useAction, useLoad } from '../../components/Ui.jsx';
import MapView from '../../components/MapView.jsx';
import PageBanner from '../../components/PageBanner.jsx';
import { PHOTOS } from '../../photos.js';

// Moduli A · Rastet dhe Operacionet (Diona Hakaj) · raportimi publik i një personi të humbur
const EMPTY = {
  personFullName: '', personAge: '', personGender: '', description: '', lastSeenAt: '', lastSeenPlace: '',
  reporterName: '', reporterPhone: '', reporterRelation: '',
};

export default function ReportForm() {
  const skills = useLoad(() => api.get('/api/skills'), []);
  const { busy, error, run } = useAction();
  const [form, setForm] = useState(EMPTY);
  const [point, setPoint] = useState(null);
  const [skillIds, setSkillIds] = useState([]);
  const [receipt, setReceipt] = useState(null);
  const [localError, setLocalError] = useState('');

  const set = (key) => (e) => setForm({ ...form, [key]: e.target.value });

  const submit = async (e) => {
    e.preventDefault();
    setLocalError('');
    if (!point) {
      setLocalError('Klikoni në hartë për të shënuar vendin ku është parë së fundi.');
      return;
    }
    const body = {
      personFullName: form.personFullName,
      personAge: form.personAge === '' ? null : Number(form.personAge),
      personGender: form.personGender || null,
      description: form.description || null,
      lastSeenAt: new Date(form.lastSeenAt).toISOString(),
      lastSeenPlace: form.lastSeenPlace,
      lastSeenLatitude: point.lat,
      lastSeenLongitude: point.lng,
      reporterName: form.reporterName,
      reporterPhone: form.reporterPhone,
      reporterRelation: form.reporterRelation || null,
      requiredSkillIds: skillIds,
      captchaToken: null,
    };
    const res = await run(() => api.post('/api/public/cases', body));
    if (res) setReceipt(res);
  };

  if (receipt) {
    return (
      <div className="card">
        <h1>Raporti u pranua</h1>
        <Notice kind="success">
          Kodi i raportit: <strong>{receipt.code}</strong>. {receipt.message}
        </Notice>
      </div>
    );
  }

  return (
    <>
      <PageBanner image={PHOTOS.helicopter} kicker="Çdo minutë vlen" title="Raporto person të humbur">
        Plotësoni sa më shumë të dhëna. Stafi i shoqatës e verifikon raportin dhe ju kontakton.
      </PageBanner>
      <Notice kind="error">{error || localError}</Notice>
      <form onSubmit={submit}>
        <div className="card">
          <h2 style={{ marginTop: 0 }}>Personi i humbur</h2>
          <div className="form-grid">
            <div><label htmlFor="pn">Emri i plotë *</label><input id="pn" value={form.personFullName} onChange={set('personFullName')} required /></div>
            <div><label htmlFor="pa">Mosha</label><input id="pa" type="number" min="0" max="120" value={form.personAge} onChange={set('personAge')} /></div>
            <div>
              <label htmlFor="pg">Gjinia</label>
              <select id="pg" value={form.personGender} onChange={set('personGender')}>
                <option value="">—</option>
                <option value="Mashkull">Mashkull</option>
                <option value="Femër">Femër</option>
              </select>
            </div>
          </div>
          <label htmlFor="pd">Përshkrimi (veshja, shenja dalluese, gjendja shëndetësore)</label>
          <textarea id="pd" value={form.description} onChange={set('description')} maxLength={2000} />
        </div>

        <div className="card">
          <h2 style={{ marginTop: 0 }}>Kur dhe ku u pa së fundi</h2>
          <div className="form-grid">
            <div><label htmlFor="ls">Data dhe ora *</label><input id="ls" type="datetime-local" value={form.lastSeenAt} onChange={set('lastSeenAt')} required /></div>
            <div><label htmlFor="lp">Vendi (përshkrim) *</label><input id="lp" value={form.lastSeenPlace} onChange={set('lastSeenPlace')} required /></div>
          </div>
          <label>Shënoni vendin në hartë *</label>
          <MapView
            zoom={8}
            onPick={(lat, lng) => setPoint({ lat: Number(lat.toFixed(5)), lng: Number(lng.toFixed(5)) })}
            markers={point ? [{ lat: point.lat, lng: point.lng, label: 'Parë së fundi këtu' }] : []}
          />
          {point && <p className="muted">Koordinatat: {point.lat}, {point.lng}. Publikisht nuk shfaqen kurrë të sakta.</p>}
        </div>

        <div className="card">
          <h2 style={{ marginTop: 0 }}>Aftësi që mund të duhen (opsionale)</h2>
          <p className="muted">Nëse e dini terrenin (ujë, mal, pyll), shënoni. Stafi e rishikon.</p>
          <SkillCheckboxes skills={skills.data || []} selected={skillIds} onChange={setSkillIds} />
        </div>

        <div className="card">
          <h2 style={{ marginTop: 0 }}>Kontakti juaj</h2>
          <p className="muted">Shihet vetëm nga stafi. Nuk publikohet.</p>
          <div className="form-grid">
            <div><label htmlFor="rn">Emri juaj *</label><input id="rn" value={form.reporterName} onChange={set('reporterName')} required /></div>
            <div><label htmlFor="rp">Telefoni *</label><input id="rp" type="tel" value={form.reporterPhone} onChange={set('reporterPhone')} required /></div>
            <div><label htmlFor="rr">Lidhja me personin</label><input id="rr" value={form.reporterRelation} onChange={set('reporterRelation')} placeholder="p.sh. motra" /></div>
          </div>
        </div>

        <button className="btn" type="submit" disabled={busy}>Dërgo raportin</button>
      </form>
    </>
  );
}