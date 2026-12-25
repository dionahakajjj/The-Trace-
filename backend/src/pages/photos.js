const u = (id, w = 1920) =>
  `https://images.unsplash.com/photo-${id}?auto=format&fit=crop&w=${w}&q=75`;

export const PHOTOS = {
  helicopter: u("1501803524289-cf5cc17e4e67"),
  mountainHeli: u("1620734631260-5a3915458976"),
  nightSearch: u("1528196996966-f221704e0de2"),
  drone: u("1584598416417-84bd357908ef"),
  hikers: u("1775152053077-4459952000b2"),
  rockRescue: u("1769716790025-126d7f25d4fb"),
};

export const SLIDES = [
  {
    image: PHOTOS.helicopter,
    kicker: "Kërkim · Shpëtim · Shpresë",
    title: "Çdo gjurmë na çon më afër.",
    text: "The Trace lidh familjarët, koordinatorët dhe vullnetarët e aftë që personat e humbur të gjenden më shpejt.",
    cta: { to: "/raporto", label: "Raporto të humbur" },
  },
  {
    image: PHOTOS.mountainHeli,
    kicker: "Mal · Pyll · Ujë",
    title: "Ekipi i duhur, në vendin e duhur.",
    text: "Sistemi zgjedh automatikisht vullnetarët më të afërt me aftësitë që i kërkon rasti: alpinistë, zhytës, mjekë.",
    cta: { to: "/raste", label: "Shiko rastet e hapura" },
  },
  {
    image: PHOTOS.nightSearch,
    kicker: "Ditë e natë",
    title: "Kërkimi nuk ndalet kur bie errësira.",
    text: "Zonat e kërkimit ndahen në hartë dhe çdo ekip e di saktë ku duhet të jetë.",
    cta: { to: "/aplikoni", label: "Bëhu vullnetar" },
  },
  {
    image: PHOTOS.drone,
    kicker: "Teknologji në shërbim",
    title: "Sy nga qielli.",
    text: "Pilotët e dronëve mbulojnë terrenin e vështirë shumë më shpejt se ekipet në këmbë.",
    cta: { to: "/aplikoni", label: "Apliko si pilot droni" },
  },
  {
    image: PHOTOS.hikers,
    kicker: "Vullnetarë të verifikuar",
    title: "Bashkohu me njerëzit që nuk dorëzohen.",
    text: "Çdo vullnetar shqyrtohet dhe miratohet nga stafi i Shoqatës së Kërkim-Shpëtimit të Kosovës.",
    cta: { to: "/aplikoni", label: "Apliko tani" },
  },
];
