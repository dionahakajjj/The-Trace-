
import { Link } from 'react-router-dom';
import { useAuth, isStaff } from '../../auth.jsx';
import HeroCarousel from '../../../Components/HeroCarousel.jsx';
import { PHOTOS, SLIDES } from '../../photos.js';
import { S } from '../../strings.js';

const STEPS = [
  { n: '01', title: 'Raportoni', text: 'Familjarët ose dëshmitarët plotësojnë raportin me të dhënat e personit dhe vendin ku është parë së fundi.', image: PHOTOS.hikers },
  { n: '02', title: 'Verifikohet', text: 'Stafi i shoqatës e verifikon raportin dhe e hap operacionin e kërkimit vetëm kur është e arsyeshme.', image: PHOTOS.mountainHeli },
  { n: '03', title: 'Mobilizohen vullnetarët', text: 'Sistemi fton automatikisht vullnetarët e aftë dhe më të afërt, të cilët pranojnë me një klikim.', image: PHOTOS.rockRescue },
];

const SKILLS = [
  ['🤿', 'Zhytës'], ['🧗', 'Alpinistë'], ['🚁', 'Pilotë dronësh'], ['🩺', 'Ndihmë mjekësore'],
  ['🏍️', 'Motoçiklistë'], ['🐕', 'Qen kërkimi'], ['🧭', 'Navigim GPS'], ['🌲', 'Kërkim në pyll'],
];

export default function Home() {
  const { user } = useAuth();

  return (
    <>
      <HeroCarousel slides={SLIDES} />

      {user && (
        <div className="welcome-strip">
          <span>Mirë se u ktheve, <strong>{user.fullName}</strong>.</span>
          {isStaff(user) && <Link to="/paneli/raste" className="btn">Hap panelin e rasteve</Link>}
          {user.role === 'Volunteer' && <Link to="/ftesat" className="btn">Shiko ftesat e mia</Link>}
        </div>
      )}

      <section className="facts">
        <div><strong>3 hapa</strong><span>nga raporti te ekipi në terren</span></div>
        <div><strong>12</strong><span>lloje aftësish për përputhje</span></div>
        <div><strong>~1 km</strong><span>saktësi publike, për privatësi</span></div>
        <div><strong>2FA</strong><span>për çdo koordinator dhe administrator</span></div>
      </section>

      <section className="section">
        <div className="section-head">
          <span className="eyebrow">Si funksionon</span>
          <h2>Nga raporti te kërkimi, pa humbur kohë</h2>
        </div>
        <div className="steps">
          {STEPS.map((s) => (
            <article key={s.n} className="step-card">
              <div className="step-img" style={{ backgroundImage: `url(${s.image.replace('w=1920', 'w=900')})` }}>
                <span className="step-n">{s.n}</span>
              </div>
              <div className="step-body">
                <h3>{s.title}</h3>
                <p>{s.text}</p>
              </div>
            </article>
          ))}
        </div>
      </section>

      <section className="section">
        <div className="section-head">
          <span className="eyebrow">Vullnetarët tanë</span>
          <h2>Aftësi që shpëtojnë jetë</h2>
        </div>
        <div className="skills-cloud">
          {SKILLS.map(([icon, name]) => (
            <span key={name} className="skill-pill"><span aria-hidden="true">{icon}</span>{name}</span>
          ))}
        </div>
      </section>

      <section className="cta-band full-bleed" style={{ backgroundImage: `url(${PHOTOS.nightSearch})` }}>
        <div className="cta-inner">
          <h2>Ke aftësi që mund të ndihmojnë?</h2>
          <p>Apliko si vullnetar. Stafi i {S.associationName} e shqyrton aplikimin dhe të fton vetëm kur nevojitesh.</p>
          <div className="row" style={{ justifyContent: 'center' }}>
            <Link to="/aplikoni" className="btn btn-lg">{S.nav.apply}</Link>
            <Link to="/raste" className="btn ghost-light btn-lg">{S.nav.publicCases}</Link>
          </div>
        </div>
      </section>

      <section className="section security">
        <div className="security-icon" aria-hidden="true">🛡️</div>
        <div>
          <h2>Platformë e mbyllur për siguri</h2>
          <p>
            Llogari nuk hapen lirshëm. Vullnetarët aplikojnë dhe miratohen nga stafi i shoqatës; koordinatorët i krijon vetëm administratori.
            Koordinatorët dhe administratorët hyjnë me verifikim me dy hapa. Çdo qasje te të dhënat e ndjeshme regjistrohet.
          </p>
        </div>
      </section>
    </>
  );
}