import { Link } from "react-router-dom";
import { api } from "../../api.js";
import { Badge, Notice, useAction, useLoad } from "../../components/Ui.jsx";
import MapView from "../../components/MapView.jsx";
import { S, formatDate } from "../../strings.js";

// Moduli B · ftesat e vullnetarit. Para pranimit shihet vetëm minimumi: vendndodhje e përafërt, pa emra.
export default function MyInvitations() {
  const list = useLoad(() => api.get("/api/invitations/mine"), []);
  const { busy, error, success, run } = useAction();

  const respond = async (id, accept) => {
    await run(
      () => api.post(`/api/invitations/${id}/respond`, { accept }),
      accept ? "Pranuat. Hapni misionin për detajet." : "E refuzuat ftesën.",
    );
    list.reload();
  };

  return (
    <>
      <h1>Ftesat</h1>
      <p className="lead">
        Detajet e plota (emri i personit, vendi i saktë) hapen vetëm pasi ta
        pranoni ftesën dhe rasti të jetë aktiv.
      </p>
      <Notice kind="error">{error || list.error}</Notice>
      <Notice kind="success">{success}</Notice>
      {list.data && list.data.length === 0 && (
        <p className="muted">Nuk keni ftesa.</p>
      )}

      {(list.data || []).map((i) => (
        <div className="card" key={i.id}>
          <div className="row spread">
            <strong>Rasti {i.caseCode}</strong>
            <Badge value={i.status} map={S.invitationStatus} />
          </div>
          <p className="muted">
            Dërguar {formatDate(i.sentAt)} · skadon {formatDate(i.expiresAt)}
          </p>
          <p>
            <strong>Aftësi të kërkuara:</strong>{" "}
            {i.requiredSkills.length
              ? i.requiredSkills.join(", ")
              : "asnjë e veçantë"}
          </p>
          <p className="muted">Pse ju: {i.matchReason}</p>
          {i.status === "Pending" && (
            <>
              <MapView
                center={[i.approxLatitude, i.approxLongitude]}
                zoom={10}
                areas={[
                  {
                    lat: i.approxLatitude,
                    lng: i.approxLongitude,
                    radius: 3000,
                    label: "Zona e përafërt",
                  },
                ]}
              />
              <div className="row">
                <button
                  className="btn"
                  disabled={busy}
                  onClick={() => respond(i.id, true)}
                >
                  Pranoj
                </button>
                <button
                  className="btn ghost"
                  disabled={busy}
                  onClick={() => respond(i.id, false)}
                >
                  Refuzoj
                </button>
              </div>
            </>
          )}
          {i.status === "Accepted" && (
            <Link className="btn secondary" to={`/misionet/${i.caseId}`}>
              Hap misionin
            </Link>
          )}
        </div>
      ))}
    </>
  );
}
