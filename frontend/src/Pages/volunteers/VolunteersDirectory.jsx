import { api } from "../../api.js";
import { Badge, Notice, useAction, useLoad } from "../../components/Ui.jsx";
import { useAuth } from "../../auth.jsx";
import { S } from "../../strings.js";

// Moduli B · regjistri i vullnetarëve të miratuar
export default function VolunteersDirectory() {
  const { user } = useAuth();
  const list = useLoad(() => api.get("/api/volunteers"), []);
  const { busy, error, run } = useAction();

  const setStatus = async (id, status) => {
    await run(() =>
      api.post(`/api/volunteers/${id}/account-status`, {
        status,
        reason: null,
      }),
    );
    list.reload();
  };

  return (
    <>
      <h1>Vullnetarët</h1>
      <p className="lead">
        Vetëm vullnetarë të miratuar. Pezullimi ndalon menjëherë qasjen dhe
        anulon ftesat dhe misionet aktive.
      </p>
      <Notice kind="error">{error || list.error}</Notice>
      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Emri</th>
              <th>Telefoni</th>
              <th>Regjioni</th>
              <th>Aftësi</th>
              <th>Disponueshmëria</th>
              <th>Llogaria</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {(list.data || []).map((v) => (
              <tr key={v.id}>
                <td>{v.fullName}</td>
                <td>{v.phone}</td>
                <td>{v.region}</td>
                <td>{v.skills.join(", ")}</td>
                <td>
                  <Badge value={v.availability} map={S.availability} />
                </td>
                <td>
                  <Badge value={v.accountStatus} map={S.accountStatus} />
                </td>
                <td>
                  <div className="row">
                    {v.accountStatus === "Active" && (
                      <button
                        className="btn ghost small"
                        disabled={busy}
                        onClick={() => setStatus(v.id, "Suspended")}
                      >
                        Pezullo
                      </button>
                    )}
                    {v.accountStatus === "Suspended" && (
                      <button
                        className="btn ghost small"
                        disabled={busy}
                        onClick={() => setStatus(v.id, "Active")}
                      >
                        Riktheje
                      </button>
                    )}
                    {user &&
                      user.role === "Administrator" &&
                      ["Active", "Suspended"].includes(v.accountStatus) && (
                        <button
                          className="btn danger small"
                          disabled={busy}
                          onClick={() => setStatus(v.id, "Revoked")}
                        >
                          Hiq
                        </button>
                      )}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  );
}
