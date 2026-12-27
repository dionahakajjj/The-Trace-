import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';

// Carousel me foto të plota: kalim i butë, zoom i ngadalshëm, shigjeta, pika dhe ndalim kur kalon miu.
export default function HeroCarousel({ slides, interval = 6000 }) {
  const [index, setIndex] = useState(0);
  const [paused, setPaused] = useState(false);
  const count = slides.length;

  const go = useCallback((i) => setIndex((i + count) % count), [count]);

  useEffect(() => {
    if (paused) return undefined;
    const t = setTimeout(() => go(index + 1), interval);
    return () => clearTimeout(t);
  }, [index, paused, interval, go]);

  useEffect(() => {
    const onKey = (e) => {
      if (e.key === 'ArrowRight') go(index + 1);
      if (e.key === 'ArrowLeft') go(index - 1);
    };
    window.addEventListener('keydown', onKey);
    return () => window.removeEventListener('keydown', onKey);
  }, [index, go]);

  return (
    <section
      className="carousel full-bleed"
      aria-roledescription="carousel"
      onMouseEnter={() => setPaused(true)}
      onMouseLeave={() => setPaused(false)}
    >
      {slides.map((s, i) => (
        <div key={s.image} className={`slide ${i === index ? 'is-active' : ''}`} aria-hidden={i !== index}>
          <div className="slide-img" style={{ backgroundImage: `url(${s.image})` }} />
          <div className="slide-shade" />
          <div className="slide-content">
            <span className="hero-kicker">{s.kicker}</span>
            <h1>{s.title}</h1>
            <p>{s.text}</p>
            {s.cta && (
              <div className="row">
                <Link to={s.cta.to} className="btn btn-lg" tabIndex={i === index ? 0 : -1}>{s.cta.label}</Link>
                <a href="tel:112" className="btn ghost-light btn-lg" tabIndex={i === index ? 0 : -1}>Emergjencë? 112</a>
              </div>
            )}
          </div>
        </div>
      ))}

      <button type="button" className="carousel-arrow prev" onClick={() => go(index - 1)} aria-label="Fotoja e mëparshme">‹</button>
      <button type="button" className="carousel-arrow next" onClick={() => go(index + 1)} aria-label="Fotoja tjetër">›</button>

      <div className="carousel-dots">
        {slides.map((s, i) => (
          <button
            key={s.image}
            type="button"
            className={i === index ? 'is-active' : ''}
            onClick={() => go(i)}
            aria-label={`Fotoja ${i + 1}`}
          >
            {i === index && !paused && <span style={{ animationDuration: `${interval}ms` }} />}
          </button>
        ))}
      </div>
    </section>
  );
}
