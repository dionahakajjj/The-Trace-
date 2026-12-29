import { useState } from "react";
import { api } from "../../api.js";
import {
  Notice,
  SkillCheckboxes,
  useAction,
  useLoad,
} from "../../components/Ui.jsx";
import MapView from "../../components/MapView.jsx";
import PageBanner from "../../components/PageBanner.jsx";
import { PHOTOS } from "../../photos.js";

// Moduli B · Vullnetarët dhe Mobilizimi (Eliza Halili) · aplikimi publik për t'u bërë vullnetar
const EMPTY = {
  fullName: "",
  email: "",
  phone: "",
  region: "",
  motivation: "",
};

export default function ApplyForm() {
  const skills = useLoad(() => api.get("/api/skills"), []);
  const { busy, error, run } = useAction();
  const [form, setForm] = useState(EMPTY);
  const [point, setPoint] = useState(null);
  const [skillIds, setSkillIds] = useState([]);
  const [accepted, setAccepted] = useState(false);
  const [receipt, setReceipt] = useState(null);

  const set = (key) => (e) => setForm({ ...form, [key]: e.target.value });

  const submit = async (e) => {
    e.preventDefault();
    const res = await run(() =>
      api.post("/api/public/volunteer-applications", {
        fullName: form.fullName,
        email: form.email,
        phone: form.phone,
        region: form.region,
        baseLatitude: point ? point.lat : null,
        baseLongitude: point ? point.lng : null,
        skillIds,
        motivation: form.motivation || null,
        acceptCodeOfConduct: accepted,
        captchaToken: null,
      }),
    );
    if (res) setReceipt(res);
  };

  if (receipt) {
    return (
      <div className="card">
        <h1>Faleminderit</h1>
        <Notice kind="success">{receipt.message}</Notice>
        <p className="muted">
          Nuk krijohet llogari menjëherë. Stafi e shqyrton aplikimin dhe, pas
          miratimit, merrni një link aktivizimi me email.
        </p>
      </div>
    );
  }

  return (
    <>
      <PageBanner
        image={PHOTOS.hikers}
        kicker="Bashkohu me ekipin"
        title="Bëhu vullnetar"
      >
        Aplikimi shqyrtohet nga stafi i shoqatës. Llogaria hapet vetëm pas
        miratimit.
      </PageBanner>
      <Notice kind="error">{error}</Notice>
      <form onSubmit={submit}>
        <div className="card">
          <div className="form-grid">
            <div>
              <label htmlFor="fn">Emri i plotë *</label>
              <input
                id="fn"
                value={form.fullName}
                onChange={set("fullName")}
                required
              />
            </div>
            <div>
              <label htmlFor="em">Email *</label>
              <input
                id="em"
                type="email"
                value={form.email}
                onChange={set("email")}
                required
              />
            </div>
            <div>
              <label htmlFor="ph">Telefoni *</label>
              <input
                id="ph"
                type="tel"
                value={form.phone}
                onChange={set("phone")}
                required
              />
            </div>
            <div>
              <label htmlFor="rg">Qyteti / regjioni *</label>
              <input
                id="rg"
                value={form.region}
                onChange={set("region")}
                required
              />
            </div>
          </div>
          <label>
            Vendndodhja bazë (opsionale, ndihmon për ftesat e afërta)
          </label>
          <MapView
            zoom={8}
            onPick={(lat, lng) =>
              setPoint({
                lat: Number(lat.toFixed(3)),
                lng: Number(lng.toFixed(3)),
              })
            }
            markers={
              point
                ? [{ lat: point.lat, lng: point.lng, label: "Baza juaj" }]
                : []
            }
          />
        </div>

        <div className="card">
          <h2 style={{ marginTop: 0 }}>Aftësitë tuaja</h2>
          <p className="muted">
            Aftësitë me certifikatë llogariten në përputhje vetëm kur shtoni
            certifikatën e vlefshme në profil pas miratimit.
          </p>
          <SkillCheckboxes
            skills={skills.data || []}
            selected={skillIds}
            onChange={setSkillIds}
          />
          <label htmlFor="mo">Pse doni të bashkoheni? (opsionale)</label>
          <textarea
            id="mo"
            value={form.motivation}
            onChange={set("motivation")}
            maxLength={1500}
          />
        </div>

        <label
          style={{
            display: "flex",
            gap: 8,
            alignItems: "center",
            fontWeight: 400,
          }}
        >
          <input
            type="checkbox"
            style={{ width: "auto" }}
            checked={accepted}
            onChange={(e) => setAccepted(e.target.checked)}
          />
          Pranoj kodin e sjelljes: të dhënat e rasteve janë konfidenciale dhe
          nuk ndahen jashtë operacionit.
        </label>
        <div style={{ marginTop: 16 }}>
          <button className="btn" disabled={busy || !accepted}>
            Dërgo aplikimin
          </button>
        </div>
      </form>
    </>
  );
}
