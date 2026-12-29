import { Link } from "react-router-dom";
import { api } from "../../api.js";
import { Notice, useLoad } from "../../components/Ui.jsx";
import { formatDate } from "../../strings.js";

// Moduli B · misionet aktive të vullnetarit
export default function Missions() {
  const list = useLoad(() => api.get("/api/missions/mine"), []);

  return (
    <>
      <h1>Misionet e mia</h1>
      <Notice kind="error">{list.error}</Notice>
      {list.data && list.data.length === 0 && (
        <p className="muted">Nuk keni mision aktiv.</p>
      )}
      {(list.data || []).map((m) => (
        <div className="card row spread" key={m.caseId}>
          <div>
            <strong>Rasti {m.caseCode}</strong>
            <div className="muted">
              Filloi {formatDate(m.startedAt)}
              {m.shareLocation ? " · po ndani vendndodhjen" : ""}
            </div>
          </div>
          <Link className="btn" to={`/misionet/${m.caseId}`}>
            Hap
          </Link>
        </div>
      ))}
    </>
  );
}
