import { useState } from "react";
import { Link, useSearchParams } from "react-router-dom";
import { api } from "../../api.js";
import { Notice, useAction } from "../../components/Ui.jsx";

export default function Activate() {
  const [params] = useSearchParams();
  const token = params.get("token") || "";
  const { busy, error, run } = useAction();
  const [password, setPassword] = useState("");
  const [repeat, setRepeat] = useState("");
  const [accepted, setAccepted] = useState(false);
  const [result, setResult] = useState(null);
  const [localError, setLocalError] = useState("");

  const submit = async (e) => {
    e.preventDefault();
    setLocalError("");
    if (password !== repeat) {
      setLocalError("Fjalëkalimet nuk përputhen.");
      return;
    }
    const res = await run(() =>
      api.post("/api/auth/activate", {
        token,
        password,
        acceptCodeOfConduct: accepted,
      }),
    );
    if (res) setResult(res);
  };

  if (!token) {
    return (
      <Notice kind="error">
        Linku i aktivizimit mungon ose është i pasaktë.
      </Notice>
    );
  }

  if (result) {
    return (
      <div className="card" style={{ maxWidth: 560, margin: "0 auto" }}>
        <h1>Llogaria u aktivizua</h1>
        {result.requiresTwoFactorSetup ? (
          <>
            <Notice kind="info">
              Si staf, keni nevojë për verifikim me dy hapa. Shtoni këtë sekret
              në një aplikacion si Google Authenticator ose Aegis.{" "}
              <strong>Shfaqet vetëm tani.</strong>
            </Notice>
            <p>Sekreti:</p>
            <div className="secret">{result.totpSecret}</div>
            <p className="muted">Ose hapni këtë URI në aplikacion:</p>
            <div className="secret">{result.otpAuthUri}</div>
          </>
        ) : (
          <p>Tani mund të hyni me email-in dhe fjalëkalimin tuaj.</p>
        )}
        <p>
          <Link className="btn" to="/hyr">
            Shko te hyrja
          </Link>
        </p>
      </div>
    );
  }

  return (
    <div className="card" style={{ maxWidth: 480, margin: "0 auto" }}>
      <h1>Aktivizo llogarinë</h1>
      <Notice kind="error">{error || localError}</Notice>
      <form onSubmit={submit}>
        <label htmlFor="pw">
          Fjalëkalimi i ri (min. 10 karaktere, me shkronja të mëdha, të vogla
          dhe shifra)
        </label>
        <input
          id="pw"
          type="password"
          autoComplete="new-password"
          minLength={10}
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          required
        />
        <label htmlFor="pw2">Përsërit fjalëkalimin</label>
        <input
          id="pw2"
          type="password"
          autoComplete="new-password"
          value={repeat}
          onChange={(e) => setRepeat(e.target.value)}
          required
        />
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
          përdoren vetëm për kërkim.
        </label>
        <div style={{ marginTop: 16 }}>
          <button className="btn" type="submit" disabled={busy || !accepted}>
            Aktivizo
          </button>
        </div>
      </form>
    </div>
  );
}
