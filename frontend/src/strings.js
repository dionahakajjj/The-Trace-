
// Tekstet e ndërfaqes (shqip) në një vend.
export const S = {
  appName: 'The Trace',
  slogan: 'Platforma që e shpejton kërkimin e njerëzve të humbur',
  associationName: 'Shoqata e Kërkim-Shpëtimit të Kosovës',
  emergencyTitle: 'Në rrezik të menjëhershëm? Telefononi 112.',
  emergencyText:
    'The Trace NUK zëvendëson numrin e emergjencës 112. Raporti në këtë platformë nuk është thirrje urgjente: në rast rreziku për jetën, telefononi gjithmonë 112 fillimisht.',
  nav: {
    home: 'Ballina',
    report: 'Raporto të humbur',
    publicCases: 'Raste të hapura',
    apply: 'Bëhu vullnetar',
    login: 'Hyr',
    logout: 'Dil',
    cases: 'Rastet',
    applications: 'Aplikimet',
    volunteers: 'Vullnetarët',
    profile: 'Profili im',
    invitations: 'Ftesat',
    missions: 'Misionet',
    users: 'Përdoruesit',
    audit: 'Auditi',
  },
  footer: {
    linksTitle: 'Platforma',
    contact: 'Kontakt',
    contactText: 'Për pyetje rreth platformës shkruani te stafi i shoqatës.',
    privacyTitle: 'Privatësia',
    privacy:
      'Të dhënat e rasteve ruhen vetëm për kërkim dhe fshihen kur rasti mbyllet. Vendndodhja e saktë nuk shfaqet publikisht.',
  },
  roles: { Volunteer: 'Vullnetar', Coordinator: 'Koordinator', Administrator: 'Administrator' },
  caseStatus: {
    Reported: 'Raportuar',
    Verified: 'Verifikuar',
    Active: 'Aktiv',
    Suspended: 'Pezulluar',
    Closed: 'Mbyllur',
    Rejected: 'Refuzuar',
  },
  areaStatus: { Planned: 'Planifikuar', InProgress: 'Në kërkim', Searched: 'Kërkuar' },
  priority: { Normal: 'Normale', High: 'E lartë', Critical: 'Kritike' },
  applicationStatus: {
    Submitted: 'Dorëzuar',
    UnderReview: 'Në shqyrtim',
    Approved: 'Miratuar',
    Rejected: 'Refuzuar',
  },
  invitationStatus: {
    Pending: 'Në pritje',
    Accepted: 'Pranuar',
    Declined: 'Refuzuar',
    Expired: 'Skaduar',
    Cancelled: 'Anuluar',
  },
  availability: { Available: 'I disponueshëm', Unavailable: 'Jo i disponueshëm', OnMission: 'Në mision' },
  accountStatus: { Pending: 'Në pritje', Active: 'Aktiv', Suspended: 'Pezulluar', Revoked: 'Hequr' },
};

export const label = (map, key) => (key && map[key]) || key || '';

export const formatDate = (value) => {
  if (!value) return '';
  const asUtc = /[zZ]|[+-]\d\d:\d\d$/.test(value) ? value : `${value}Z`;
  return new Date(asUtc).toLocaleString('sq-AL', { dateStyle: 'medium', timeStyle: 'short' });
};
