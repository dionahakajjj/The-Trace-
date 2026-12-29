import { useEffect, useState } from "react";
import { api } from "../../api.js";
import {
  Badge,
  Notice,
  SkillCheckboxes,
  useAction,
  useLoad,
} from "../../components/Ui.jsx";
import { S, formatDate } from "../../strings.js";

// Moduli B · profili i vullnetarit: aftësitë, certifikatat, disponueshmëria
export default function MyProfile() {
  const profile = useLoad(() => api.get("/api/volunteers/me"), []);
  const skills = useLoad(() => api.get("/api/skills"), []);
  const { busy, error, success, run } = useAction();
  const [base, setBase] = useState({ fullName: "", phone: "", region: "" });
  const [skillIds, setSkillIds] = useState([]);
  const [cert, setCert] = useState({
    title: "",
    issuer: "",
    expiresOn: "",
    skillId: "",
  });

  const p = profile.data;

  useEffect(() => {
    if (p) {
      setBase({ fullName: p.fullName, phone: p.phone, region: p.region });
      setSkillIds(p.skills.map((s) => s.id));
    }
  }, [p]);

  const apply = (res) => {
    if (res) profile.setData(res);
  };

  const saveBase = async (e) => {
    e.preventDefault();
    apply(
      await run(
        () =>
          api.put("/api/volunteers/me", {
            ...base,
            baseLatitude: p.baseLatitude,
            baseLongitude: p.baseLongitude,
          }),
        "Profili u ruajt.",
      ),
    );
  };

  const saveSkills = async () => {
    apply(
      await run(
        () => api.put("/api/volunteers/me/skills", { skillIds }),
        "Aftësitë u ruajtën.",
      ),
    );
  };

  const addCert = async (e) => {
    e.preventDefault();
    const res = await run(
      () =>
        api.post("/api/volunteers/me/certifications", {
          title: cert.title,
          issuer: cert.issuer || null,
          expiresOn: cert.expiresOn,
          skillId: cert.skillId ? Number(cert.skillId) : null,
        }),
      "Certifikata u shtua.",
    );
    if (res) {
      apply(res);
      setCert({ title: "", issuer: "", expiresOn: "", skillId: "" });
    }
  };

  const removeCert = async (id) =>
    apply(await run(() => api.del(`/api/volunteers/me/certifications/${id}`)));

  const setAvailability = async (availability) =>
    apply(
      await run(
        () => api.put("/api/volunteers/me/availability", { availability }),
        "Disponueshmëria u përditësua.",
      ),
    );

  if (!p)
    return <Notice kind="error">{profile.error || "Duke ngarkuar…"}</Notice>;

  return (
    <>
      <h1>Profili im</h1>
      <Notice kind="error">{error}</Notice>
      <Notice kind="success">{success}</Notice>

      <div className="card">
        <div className="row spread">
          <h2 style={{ margin: 0 }}>Disponueshmëria</h2>
          <Badge value={p.availability} map={S.availability} />
        </div>
        <p className="muted">
          Ftesat dërgohen vetëm kur jeni "I disponueshëm".
        </p>
        <div className="row">
          <button
            className="btn"
            disabled={busy || p.availability === "OnMission"}
            onClick={() => setAvailability("Available")}
          >
            Jam i disponueshëm
          </button>
          <button
            className="btn ghost"
            disabled={busy || p.availability === "OnMission"}
            onClick={() => setAvailability("Unavailable")}
          >
            Nuk jam i disponueshëm
          </button>
        </div>
      </div>

      <form className="card" onSubmit={saveBase}>
        <h2 style={{ marginTop: 0 }}>Të dhënat</h2>
        <div className="form-grid">
          <div>
            <label htmlFor="n">Emri</label>
            <input
              id="n"
              value={base.fullName}
              onChange={(e) => setBase({ ...base, fullName: e.target.value })}
              required
            />
          </div>
          <div>
            <label htmlFor="t">Telefoni</label>
            <input
              id="t"
              value={base.phone}
              onChange={(e) => setBase({ ...base, phone: e.target.value })}
              required
            />
          </div>
          <div>
            <label htmlFor="r">Regjioni</label>
            <input
              id="r"
              value={base.region}
              onChange={(e) => setBase({ ...base, region: e.target.value })}
              required
            />
          </div>
        </div>
        <p className="muted">Email: {p.email}</p>
        <button className="btn" disabled={busy}>
          Ruaj
        </button>
      </form>

      <div className="card">
        <h2 style={{ marginTop: 0 }}>Aftësitë</h2>
        <SkillCheckboxes
          skills={skills.data || []}
          selected={skillIds}
          onChange={setSkillIds}
        />
        <div style={{ marginTop: 12 }}>
          <button className="btn" disabled={busy} onClick={saveSkills}>
            Ruaj aftësitë
          </button>
        </div>
      </div>

      <div className="card">
        <h2 style={{ marginTop: 0 }}>Certifikatat</h2>
        <p className="muted">
          Aftësitë me certifikatë (zhytje, dron, ndihmë mjekësore…) llogariten
          në ftesa vetëm me certifikatë të vlefshme.
        </p>
        <ul>
          {p.certifications.map((c) => (
            <li key={c.id}>
              {c.title}
              {c.issuer ? ` · ${c.issuer}` : ""} · skadon{" "}
              {new Date(c.expiresOn).toLocaleDateString("sq-AL")}{" "}
              <span className={`badge ${c.isValid ? "Active" : "Rejected"}`}>
                {c.isValid ? "e vlefshme" : "e skaduar"}
              </span>{" "}
              <button
                className="btn ghost small"
                disabled={busy}
                onClick={() => removeCert(c.id)}
              >
                Hiq
              </button>
            </li>
          ))}
          {p.certifications.length === 0 && (
            <li className="muted">Asnjë certifikatë.</li>
          )}
        </ul>
        <form onSubmit={addCert}>
          <div className="form-grid">
            <div>
              <label htmlFor="ct">Titulli</label>
              <input
                id="ct"
                value={cert.title}
                onChange={(e) => setCert({ ...cert, title: e.target.value })}
                required
              />
            </div>
            <div>
              <label htmlFor="ci">Lëshuesi</label>
              <input
                id="ci"
                value={cert.issuer}
                onChange={(e) => setCert({ ...cert, issuer: e.target.value })}
              />
            </div>
            <div>
              <label htmlFor="ce">Skadon më</label>
              <input
                id="ce"
                type="date"
                value={cert.expiresOn}
                onChange={(e) =>
                  setCert({ ...cert, expiresOn: e.target.value })
                }
                required
              />
            </div>
            <div>
              <label htmlFor="cs">Aftësia që vërteton</label>
              <select
                id="cs"
                value={cert.skillId}
                onChange={(e) => setCert({ ...cert, skillId: e.target.value })}
              >
                <option value="">—</option>
                {(skills.data || []).map((s) => (
                  <option key={s.id} value={s.id}>
                    {s.name}
                  </option>
                ))}
              </select>
            </div>
          </div>
          <div style={{ marginTop: 12 }}>
            <button className="btn secondary" disabled={busy}>
              Shto certifikatë
            </button>
          </div>
        </form>
      </div>
    </>
  );
}
