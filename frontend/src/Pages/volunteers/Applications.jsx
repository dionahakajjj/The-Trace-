import { useState } from "react";
import { api } from "../../api.js";
import { Badge, Notice, useAction, useLoad } from "../../components/Ui.jsx";
import { S, formatDate } from "../../strings.js";

// Moduli B · shqyrtimi i aplikimeve nga stafi (vetting)
const FILTERS = ["", "Submitted", "UnderReview", "Approved", "Rejected"];

export default function Applications() {
  const [status, setStatus] = useState("Submitted");
  const list = useLoad(
    () =>
      api.get(
        `/api/volunteer-applications${status ? `?status=${status}` : ""}`,
      ),
    [status],
  );
  const { busy, error, success, run } = useAction();
  const [reasons, setReasons] = useState({});

  const act = async (id, action, body, ok) => {
    await run(
      () => api.post(`/api/volunteer-applications/${id}/${action}`, body),
      ok,
    );
    list.reload();
  };

  return (
    <>
      <h1>Aplikimet e vullnetarëve</h1>
      <p className="lead">
        Miratoni vetëm njerëz që i njihni ose i keni verifikuar jashtë
        platformës (takim, telefonatë, referencë). Miratimi dërgon linkun e
        aktivizimit.
      </p>
      <div className="row" style={{ marginBottom: 12 }}>
        <label htmlFor="f" style={{ margin: 0 }}>
          Statusi
        </label>
        <select
          id="f"
          style={{ width: "auto" }}
          value={status}
          onChange={(e) => setStatus(e.target.value)}
        >
          {FILTERS.map((f) => (
            <option key={f} value={f}>
              {f ? S.applicationStatus[f] : "Të gjitha"}
            </option>
          ))}
        </select>
      </div>
      <Notice kind="error">{error || list.error}</Notice>
      <Notice kind="success">{success}</Notice>

      {(list.data || []).map((a) => (
        <div className="card" key={a.volunteerId}>
          <div className="row spread">
            <strong>{a.fullName}</strong>
            <Badge value={a.status} map={S.applicationStatus} />
          </div>
          <p className="muted">
            {a.email} · {a.phone} · {a.region} · dorëzuar{" "}
            {formatDate(a.submittedAt)}
          </p>
          <p>
            <strong>Aftësi:</strong>{" "}
            {a.skills.length ? a.skills.join(", ") : "—"}
          </p>
          {a.motivation && <p>{a.motivation}</p>}
          {a.reviewNote && <p className="muted">Shënim: {a.reviewNote}</p>}

          {a.status === "Submitted" && (
            <div className="row">
              <button
                className="btn secondary"
                disabled={busy}
                onClick={() =>
                  act(a.volunteerId, "start-review", {}, "Shqyrtimi filloi.")
                }
              >
                Fillo shqyrtimin
              </button>
            </div>
          )}
          {(a.status === "Submitted" || a.status === "UnderReview") && (
            <div className="row" style={{ marginTop: 10 }}>
              <input
                style={{ flex: 1, minWidth: 200 }}
                placeholder="Arsyeja ose shënimi"
                value={reasons[a.volunteerId] || ""}
                onChange={(e) =>
                  setReasons({ ...reasons, [a.volunteerId]: e.target.value })
                }
              />
              {a.status === "UnderReview" && (
                <button
                  className="btn"
                  disabled={busy}
                  onClick={() =>
                    act(
                      a.volunteerId,
                      "approve",
                      { note: reasons[a.volunteerId] || "" },
                      "U miratua. Linku i aktivizimit u dërgua.",
                    )
                  }
                >
                  Mirato
                </button>
              )}
              <button
                className="btn danger"
                disabled={busy}
                onClick={() =>
                  act(
                    a.volunteerId,
                    "reject",
                    { reason: reasons[a.volunteerId] || "" },
                    "U refuzua.",
                  )
                }
              >
                Refuzo
              </button>
            </div>
          )}
        </div>
      ))}
      {list.data && list.data.length === 0 && (
        <p className="muted">Nuk ka aplikime me këtë status.</p>
      )}
    </>
  );
}
