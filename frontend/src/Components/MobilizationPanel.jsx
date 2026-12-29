import { useState } from "react";
import { api } from "../api.js";
import { Badge, Notice, useAction, useLoad } from "./Ui.jsx";
import MapView from "./MapView.jsx";
import { S, formatDate } from "../strings.js";

/**
 * Moduli B · Vullnetarët dhe Mobilizimi (Eliza Halili).
 * Futet në faqen e rastit (Moduli A): ftesat dhe ekipi në terren.
 * Moduli A e njeh vetëm këtë komponent, jo detajet e brendshme të mobilizimit.
 */
export default function MobilizationPanel({ caseId, caseStatus, onChanged }) {
  const invitations = useLoad(
    () => api.get(`/api/cases/${caseId}/invitations`),
    [caseId, caseStatus],
  );
  const team = useLoad(
    () => api.get(`/api/missions/${caseId}/team`),
    [caseId, caseStatus],
  );
  const volunteers = useLoad(() => api.get("/api/volunteers"), []);
  const { busy, error, success, run } = useAction();
  const [pick, setPick] = useState("");

  const refresh = () => {
    invitations.reload();
    team.reload();
    if (onChanged) onChanged();
  };

  const auto = async () => {
    await run(
      () => api.post(`/api/cases/${caseId}/invitations/auto`),
      "Ftesat u dërguan sipas përputhjes.",
    );
    refresh();
  };

  const manual = async () => {
    if (!pick) return;
    const res = await run(
      () =>
        api.post(`/api/cases/${caseId}/invitations`, {
          volunteerId: Number(pick),
        }),
      "Ftesa u dërgua.",
    );
    if (res) {
      setPick("");
      refresh();
    }
  };

  const cancel = async (id) => {
    await run(() => api.post(`/api/invitations/${id}/cancel`));
    refresh();
  };

  const members = (team.data || []).filter(
    (m) => m.sharesLocation && m.latitude != null,
  );
  const active = caseStatus === "Active";

  return (
    <>
      <h2>Mobilizimi i vullnetarëve</h2>
      <Notice kind="error">{error || invitations.error}</Notice>
      <Notice kind="success">{success}</Notice>

      {active && (
        <div className="card">
          <div className="row">
            <button className="btn" disabled={busy} onClick={auto}>
              Fto automatikisht vullnetarët e përshtatshëm
            </button>
            <select
              style={{ width: "auto", minWidth: 220 }}
              value={pick}
              onChange={(e) => setPick(e.target.value)}
              aria-label="Vullnetar për ftesë manuale"
            >
              <option value="">Fto manualisht…</option>
              {(volunteers.data || [])
                .filter((v) => v.accountStatus === "Active")
                .map((v) => (
                  <option key={v.id} value={v.id}>
                    {v.fullName} · {v.region}
                  </option>
                ))}
            </select>
            <button
              className="btn secondary"
              disabled={busy || !pick}
              onClick={manual}
            >
              Dërgo
            </button>
          </div>
        </div>
      )}

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Vullnetari</th>
              <th>Përputhja</th>
              <th>Arsyeja</th>
              <th>Dërguar</th>
              <th>Statusi</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {(invitations.data || []).map((i) => (
              <tr key={i.id}>
                <td>{i.volunteerName}</td>
                <td>{Math.round(i.matchScore * 100)}%</td>
                <td className="muted">{i.matchReason}</td>
                <td>{formatDate(i.sentAt)}</td>
                <td>
                  <Badge value={i.status} map={S.invitationStatus} />
                </td>
                <td>
                  {(i.status === "Pending" || i.status === "Accepted") && (
                    <button
                      className="btn ghost small"
                      disabled={busy}
                      onClick={() => cancel(i.id)}
                    >
                      Anulo
                    </button>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      {invitations.data && invitations.data.length === 0 && (
        <p className="muted">Ende nuk ka ftesa.</p>
      )}

      <h3>Ekipi në terren</h3>
      {team.data && team.data.length === 0 && (
        <p className="muted">Asnjë vullnetar nuk e ka pranuar misionin ende.</p>
      )}
      {members.length > 0 && (
        <MapView
          center={[members[0].latitude, members[0].longitude]}
          zoom={12}
          markers={members.map((m) => ({
            lat: m.latitude,
            lng: m.longitude,
            label: `${m.name} · ${formatDate(m.lastLocationAt)}`,
            color: "#2b8a3e",
          }))}
        />
      )}
      <ul>
        {(team.data || []).map((m) => (
          <li key={`${m.volunteerId}-${m.startedAt}`}>
            {m.name} · {m.phone} · nga {formatDate(m.startedAt)}
            {m.endedAt ? ` deri ${formatDate(m.endedAt)}` : ""}
            {m.sharesLocation ? " · po ndan vendndodhjen" : ""}
          </li>
        ))}
      </ul>
    </>
  );
}
