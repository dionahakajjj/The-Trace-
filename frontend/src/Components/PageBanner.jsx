// Banner me foto për faqet publike (Raporto, Raste të hapura, Bëhu vullnetar).
export default function PageBanner({ image, kicker, title, children }) {
  return (
    <section className="page-banner full-bleed">
      <div className="slide-img" style={{ backgroundImage: `url(${image})` }} />
      <div className="slide-shade" />
      <div className="page-banner-content">
        {kicker && <span className="hero-kicker">{kicker}</span>}
        <h1>{title}</h1>
        {children && <p>{children}</p>}
      </div>
    </section>
  );
}