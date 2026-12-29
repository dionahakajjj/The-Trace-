import { useEffect, useRef, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { api } from "../../api.js";
import { Badge, Notice, useLoad } from "../../components/Ui.jsx";
import MapView from "../../components/MapView.jsx";
import { S, formatDate } from "../../strings.js";

// Moduli B · detajet e plota të misionit (vetëm me caktim aktiv) dhe ndarja opsionale e vendndodhjes
const SEND_EVERY_MS = 30000;

export default function MissionDetail() {
  const { caseId } = useParams();
  const mission = useLoad(() => api.get(`/api/missions/${caseId}`), [caseId]);
  const [sharing, setSharing] = useState(false);
  const [geoError, setGeoError] = useState("");
  const watchId = useRef(null);
  const lastSent = useRef(0);

  const stop = () => {
    if (watchId.current != null && navigator.geolocation) {
      navigator.geolocation.clearWatch(watchId.current);
    }
    watchId.current = null;
    setSharing(false);
  };

  const start = () => {
    setGeoError("");
    if (!navigator.geolocation) {
      setGeoError("Shfletuesi nuk mbështet vendndodhjen.");
      return;
    }
    watchId.current = navigator.geolocation.watchPosition(
      (pos) => {
        const now = Date.now();
        if (now - lastSent.current < SEND_EVERY_MS) return;
        lastSent.current = now;
        api
          .post(`/api/missions/${caseId}/location`, {
            latitude: pos.coords.latitude,
            longitude: pos.coords.longitude,
          })
          .catch((e) => {
            setGeoError(e.message);
            stop();
          });
      },
      () => {
        setGeoError("Nuk u lejua qasja te vendndodhja.");
        stop();
      },
      { enableHighAccuracy: true, maximumAge: 10000 },
    );
    setSharing(true);
  };

  useEffect(
    () => () => {
      if (watchId.current != null && navigator.geolocation)
        navigator.geolocation.clearWatch(watchId.current);
    },
    [],
  );

  const m = mission.data;
  if (!m)
    return <Notice kind="error">{mission.error || "Duke ngarkuar…"}</Notice>;

  const p = m.person;
  return (
    <>
      <p>
        <Link to="/misionet">← Misionet</Link>
      </p>
      <div className="row spread">
        <h1>Misioni {m.code}</h1>
        <Badge value={m.status} map={S.caseStatus} />
      </div>
      <Notice kind="info">
        Të dhënat e mëposhtme janë konfidenciale. Mos i ndani jashtë
        operacionit.
      </Notice>

      <div className="card">
        <h2 style={{ marginTop: 0 }}>
          {p.fullName}
          {p.age != null ? `, ${p.age}` : ""}
        </h2>
        <p>{p.description}</p>
        <p className="muted">
          Parë së fundi: {formatDate(p.lastSeenAt)} · {p.lastSeenPlace}
        </p>
        {m.requiredSkills.length > 0 && (
          <p>
            <strong>Aftësi:</strong>{" "}
            {m.requiredSkills.map((s) => s.name).join(", ")}
          </p>
        )}
      </div>

      <MapView
        center={[p.lastSeenLatitude, p.lastSeenLongitude]}
        zoom={12}
        markers={[
          {
            lat: p.lastSeenLatitude,
            lng: p.lastSeenLongitude,
            label: "Parë së fundi",
            color: "#c92a2a",
          },
        ]}
        areas={m.areas.map((a) => ({
          lat: a.centerLatitude,
          lng: a.centerLongitude,
          radius: a.radiusMeters,
          label: `${a.name} (${S.areaStatus[a.status] || a.status})`,
        }))}
      />

      <div className="card">
        <h2 style={{ marginTop: 0 }}>Vendndodhja ime</h2>
        <p className="muted">
          Ndarja është zgjedhja juaj. Kur e nisni, koordinatori sheh pozicionin
          tuaj gjatë këtij misioni. Fshihet kur misioni mbaron.
        </p>
        <Notice kind="error">{geoError}</Notice>
        {sharing ? (
          <button className="btn danger" onClick={stop}>
            Ndalo ndarjen
          </button>
        ) : (
          <button className="btn" onClick={start}>
            Nis ndarjen e vendndodhjes
          </button>
        )}
      </div>

      <h2>Zonat e kërkimit</h2>
      <ul>
        {m.areas.map((a) => (
          <li key={a.id}>
            {a.name} · {a.radiusMeters} m · {S.areaStatus[a.status] || a.status}
            {a.notes ? ` · ${a.notes}` : ""}
          </li>
        ))}
        {m.areas.length === 0 && <li className="muted">Ende nuk ka zona.</li>}
      </ul>
    </>
  );
}
