import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../../auth.jsx";
import { Notice, useAction } from "../../components/Ui.jsx";
import Logo from "../../components/Logo.jsx";
import { PHOTOS } from "../../photos.js";

// Llogaritë e zhvillimit. Vlerat janë ato që vendosen me `dotnet user-secrets`
// (Seed:AdminEmail, Seed:AdminPassword, Seed:DemoPassword). Ky panel shfaqet VETËM në `npm run dev`.
const DEV_ACCOUNTS = [
  {
    role: "Administrator",
    email: "admin@example.org",
    password: "ChangeMe-Strong-1!",
    twoFactor: true,
  },
  {
    role: "Koordinator",
    email: "koordinator@thetrace.demo",
    password: "Demo-Pass-1234!",
    twoFactor: true,
  },
  {
    role: "Vullnetar",
    email: "arben@thetrace.demo",
    password: "Demo-Pass-1234!",
    twoFactor: false,
  },
];

export default function Login() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const { busy, error, run } = useAction();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [code, setCode] = useState("");
  const [needsCode, setNeedsCode] = useState(false);

  const submit = async (e) => {
    e.preventDefault();
    const result = await run(() => login(email.trim(), password, code.trim()));
    if (!result) return;
    if (result.requiresTwoFactor && !result.token) {
      setNeedsCode(true);
      return;
    }
    const role = result.user && result.user.role;
    navigate(
      role === "Volunteer"
        ? "/ftesat"
        : role === "Administrator"
          ? "/admin/perdorues"
          : "/paneli/raste",
    );
  };

  const fill = (acc) => {
    setNeedsCode(false);
    setCode("");
    setEmail(acc.email);
    setPassword(acc.password);
  };

  return (
    <div className="login-page">
      <div className="login-card">
        <div
          className="login-side"
          style={{
            backgroundImage: `linear-gradient(160deg, rgba(10,15,31,0.92) 0%, rgba(29,40,80,0.72) 100%), url(${PHOTOS.mountainHeli.replace("w=1920", "w=1000")})`,
          }}
        >
          <Logo size={56} showTagline={false} />
          <h2>Mirë se u kthyet</h2>
          <p>
            Çdo minutë vlen. Hyni për të koordinuar kërkimin ose për t'iu
            përgjigjur ftesave.
          </p>
          <ul className="login-points">
            <li>Verifikim me dy hapa për stafin</li>
            <li>Qasje vetëm sipas nevojës</li>
            <li>Çdo veprim i ndjeshëm regjistrohet</li>
          </ul>
        </div>

        <div className="login-form">
          <h1>Hyrje</h1>
          <p className="lead">
            Vetëm për vullnetarë të miratuar dhe staf të shoqatës.
          </p>
          <Notice kind="error">{error}</Notice>
          <form onSubmit={submit}>
            <label htmlFor="email">Email</label>
            <input
              id="email"
              type="email"
              autoComplete="username"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
              disabled={needsCode}
            />
            <label htmlFor="password">Fjalëkalimi</label>
            <input
              id="password"
              type="password"
              autoComplete="current-password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
              disabled={needsCode}
            />
            {needsCode && (
              <>
                <label htmlFor="code">
                  Kodi nga aplikacioni i verifikimit (6 shifra)
                </label>
                <input
                  id="code"
                  inputMode="numeric"
                  autoComplete="one-time-code"
                  maxLength={6}
                  value={code}
                  onChange={(e) => setCode(e.target.value)}
                  required
                  autoFocus
                />
                <p className="muted">
                  Hapni Google Authenticator (ose të ngjashëm) dhe shkruani
                  kodin 6-shifror për këtë llogari.
                </p>
              </>
            )}
            <div className="row" style={{ marginTop: 18 }}>
              <button className="btn btn-block" type="submit" disabled={busy}>
                {needsCode ? "Verifiko kodin" : "Hyr"}
              </button>
              {needsCode && (
                <button
                  type="button"
                  className="btn ghost"
                  onClick={() => {
                    setNeedsCode(false);
                    setCode("");
                  }}
                >
                  Kthehu
                </button>
              )}
            </div>
          </form>
        </div>
      </div>

      {import.meta.env.DEV && (
        <div className="dev-help">
          <h3>
            Si të hyni si administrator{" "}
            <span className="dev-tag">vetëm gjatë zhvillimit</span>
          </h3>
          <ol>
            <li>
              Klikoni <strong>Plotëso</strong> te llogaria{" "}
              <em>Administrator</em> më poshtë dhe pastaj <strong>Hyr</strong>.
            </li>
            <li>
              Në terminalin ku po punon back-end-i (<code>dotnet run</code>)
              gjeni rreshtin
              <code className="secret">
                [DEV] 2FA për admin@example.org: sekreti=XXXXXXXX…
              </code>
            </li>
            <li>
              Në Google Authenticator zgjidhni{" "}
              <strong>+ → Enter a setup key</strong>, shkruani emrin{" "}
              <em>The Trace admin</em> dhe ngjitni sekretin (tipi:{" "}
              <em>Time based</em>).
            </li>
            <li>
              Shkruani këtu kodin 6-shifror që shfaq aplikacioni dhe klikoni{" "}
              <strong>Verifiko kodin</strong>.
            </li>
          </ol>
          <p className="muted">
            Nëse keni vendosur email/fjalëkalim tjetër me{" "}
            <code>dotnet user-secrets</code> (Seed:AdminEmail,
            Seed:AdminPassword), përdorni ato. Koordinatori kërkon po ashtu kod
            2FA; vullnetari hyn pa kod.
          </p>

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Roli</th>
                  <th>Email</th>
                  <th>Fjalëkalimi</th>
                  <th>2FA</th>
                  <th />
                </tr>
              </thead>
              <tbody>
                {DEV_ACCOUNTS.map((a) => (
                  <tr key={a.email}>
                    <td>
                      <strong>{a.role}</strong>
                    </td>
                    <td>
                      <code>{a.email}</code>
                    </td>
                    <td>
                      <code>{a.password}</code>
                    </td>
                    <td>{a.twoFactor ? "Po" : "Jo"}</td>
                    <td>
                      <button
                        type="button"
                        className="btn small secondary"
                        onClick={() => fill(a)}
                      >
                        Plotëso
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
}
