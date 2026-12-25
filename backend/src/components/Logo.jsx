
export function LogoMark({ size = 44 }) {
  return (
    <svg width={size} height={size} viewBox="0 0 64 64" aria-hidden="true" className="logo-mark">
      <defs>
        <linearGradient id="tt-pin" x1="0" y1="0" x2="1" y2="1">
          <stop offset="0" stopColor="#ff7a3d" />
          <stop offset="1" stopColor="#ff2e63" />
        </linearGradient>
      </defs>
      {/* gjurma me pika */}
      <path d="M4 58 C 14 50, 8 42, 18 38 S 26 34, 28 30" fill="none" stroke="#2ee6c5"
            strokeWidth="3" strokeLinecap="round" strokeDasharray="1 6" />
      {/* pini */}
      <path d="M40 4c-11 0-19 8.4-19 18.7C21 36 40 56 40 56s19-20 19-33.3C59 12.4 51 4 40 4z"
            fill="url(#tt-pin)" />
      {/* radari */}
      <circle cx="40" cy="22.5" r="10" fill="none" stroke="#fff" strokeWidth="2.2" opacity="0.95" />
      <circle cx="40" cy="22.5" r="5" fill="none" stroke="#fff" strokeWidth="2" opacity="0.7" />
      <circle cx="40" cy="22.5" r="2.2" fill="#fff" />
      <path d="M40 22.5 L48.5 17" stroke="#fff" strokeWidth="2" strokeLinecap="round" />
    </svg>
  );
}

export default function Logo({ size = 44, showTagline = true, tagline }) {
  return (
    <span className="logo">
      <LogoMark size={size} />
      <span className="logo-text">
        <span className="logo-word">
          <span className="logo-the">THE</span>
          <span className="logo-trace">TRACE</span>
        </span>
        {showTagline && tagline && <span className="logo-tagline">{tagline}</span>}
      </span>
    </span>
  );
}
