
# The Trace · Modeli konceptual

**Lënda:** Dizajni i Sistemit të Softuerit · Kolegji UBT · 2026
**Grupi:** Diona Hakaj (Moduli A) · Eliza Halili (Moduli B)

## 1. Qëllimi i modelit

Ky është një model analize. Ai tregon **konceptet** që përdor The Trace, jo klasat e programuara. Disa koncepte përkojnë me klasat e kodit, por emrat e kodit përcaktohen në DDD (p.sh. koncepti `Case` bëhet klasa `RescueCase` në kod, sepse `Case` përplaset me fjalën e rezervuar `case` të C#).

The Trace është platformë për Shoqatën e Kërkim-Shpëtimit të Kosovës. Ajo ndihmon në raportimin dhe ndjekjen e rasteve të personave të humbur dhe në mobilizimin e vullnetarëve të verifikuar. **Nuk e zëvendëson numrin 112.**

## 2. Diagrami i klasave

![Modeli konceptual](diagrams/01-conceptual-model.png)

Burimi i diagramit: `diagrams/01-conceptual-model.mmd` (Mermaid).

## 3. Klasat dhe atributet (10 klasa)

| #   | Klasa                 | Moduli                            | Atributet kryesore                                                          | Përshkrim                                                                                                                                                                                    |
| --- | --------------------- | --------------------------------- | --------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | **User**              | E përbashkët                      | email, fullName, phone, role, status                                        | Çdo person me llogari: vullnetar, koordinator ose administrator. `role` është `Volunteer`, `Coordinator` ose `Administrator`. `status` është `Pending`, `Active`, `Suspended` ose `Revoked`. |
| 2   | **Skill**             | E përbashkët (të dhëna referuese) | name, category, requiresCertification                                       | Aftësi nga katalogu: alpinizëm, zhytje, not, skijim, motoçikletë, dron, ndihmë mjekësore etj. `requiresCertification` thotë se aftësia llogaritet vetëm me certifikatë të vlefshme.          |
| 3   | **Case**              | A · Diona                         | code, status, priority, reporterName, reporterPhone, isPublished            | Rasti i një personi të humbur, nga raportimi deri te mbyllja.                                                                                                                                |
| 4   | **MissingPerson**     | A · Diona                         | fullName, age, description, lastSeenAt, lastSeenLatitude, lastSeenLongitude | Personi i humbur dhe vendi i fundit ku është parë.                                                                                                                                           |
| 5   | **SearchArea**        | A · Diona                         | name, centerLatitude, centerLongitude, radiusMeters, status                 | Zonë kërkimi (qendër plus rreze) e shfaqur në hartë.                                                                                                                                         |
| 6   | **OperationLogEntry** | A · Diona                         | timestamp, message                                                          | Hyrje në ditarin e operacionit: kush bëri çfarë dhe kur.                                                                                                                                     |
| 7   | **Volunteer**         | B · Eliza                         | region, baseLatitude, baseLongitude, availability, applicationStatus        | Lloj i `User`. Ka aftësi, certifikata, disponueshmëri dhe statusin e aplikimit.                                                                                                              |
| 8   | **Certification**     | B · Eliza                         | title, issuer, expiresOn                                                    | Certifikatë e një vullnetari, me datë skadimi.                                                                                                                                               |
| 9   | **Invitation**        | B · Eliza                         | status, matchScore, sentAt, expiresAt                                       | Ftesë e dërguar vullnetarit për një rast.                                                                                                                                                    |
| 10  | **Assignment**        | B · Eliza                         | startedAt, endedAt, shareLocation                                           | Caktim i vullnetarit në një rast pasi e ka pranuar ftesën.                                                                                                                                   |

## 4. Marrëdhëniet dhe multipliciteti

### 4.1 Trashëgimia (lloj-i)

- **Volunteer është lloj i User.** Vullnetari është përdorues me të dhëna shtesë (zona, disponueshmëria, aplikimi). Koordinatori dhe administratori janë `User` me rol të ndryshëm dhe nuk kanë nevojë për klasë të veçantë.

### 4.2 Agregimi dhe kompozimi (pjesë-tërësi)

- **Case ◇── SearchArea (agregim, 1 : 0..\*).** Një rast mund të ketë zero ose më shumë zona kërkimi. Zona ka kuptim edhe e analizuar vetë (p.sh. e rishpërndarë), prandaj është agregim.
- **Case ◆── MissingPerson (kompozim, 1 : 1).** Çdo rast ka saktësisht një person të humbur, dhe personi nuk ekziston pa rastin.
- **Case ◆── OperationLogEntry (kompozim, 1 : 0..\*).** Ditari i rastit fshihet bashkë me rastin.
- **Volunteer ◆── Certification (kompozim, 1 : 0..\*).** Certifikatat i përkasin vullnetarit.

### 4.3 Asociacionet

| Asociacioni                        | Multipliciteti | Kuptimi                                                                                |
| ---------------------------------- | -------------- | -------------------------------------------------------------------------------------- |
| Volunteer – Skill (zotëron)        | 0..\* : 0..\*  | Një vullnetar mund të ketë shumë aftësi, dhe një aftësi mund ta ketë shumë vullnetarë. |
| Case – Skill (kërkon)              | 0..\* : 0..\*  | Rasti mund të kërkojë aftësi (p.sh. dron, zhytje).                                     |
| Case – Invitation (gjeneron)       | 1 : 0..\*      | Aktivizimi i rastit gjeneron ftesa.                                                    |
| Volunteer – Invitation (pranon)    | 1 : 0..\*      | Vullnetari merr ftesa nga raste të ndryshme.                                           |
| Invitation – Assignment (bëhet)    | 1 : 0..1       | Vetëm ftesa e pranuar bëhet caktim.                                                    |
| User – OperationLogEntry (shkruan) | 1 : 0..\*      | Çdo hyrje në ditar ka autor.                                                           |

## 5. Ku shihen konceptet e secilit modul

| Moduli                                            | Konceptet                                          |
| ------------------------------------------------- | -------------------------------------------------- |
| **A · Rastet dhe Operacionet** (Diona Hakaj)      | Case, MissingPerson, SearchArea, OperationLogEntry |
| **B · Vullnetarët dhe Mobilizimi** (Eliza Halili) | Volunteer, Certification, Invitation, Assignment   |
| **E përbashkët**                                  | User, Skill                                        |

`Skill` përdoret nga të dy modulet (rasti kërkon aftësi, vullnetari i zotëron), prandaj është e dhënë referuese e përbashkët.

## 6. Konceptet që nuk janë modeluar qëllimisht

- **Pajisjet, trajnimet dhe statistikat** (problemet 3, 6 dhe 7 të dokumentit të kërkesave) janë punë e ardhshme dhe nuk janë pjesë e këtij modeli.
- **Aplikimi i vullnetarit** nuk ka klasë të veçantë. Ai paraqitet me `Volunteer.applicationStatus` (`Submitted`, `UnderReview`, `Approved`, `Rejected`), sepse një aplikant është një `User` që ende nuk ka hyrje.
- **Audit log** është mekanizëm teknik, jo koncept i fushës së problemit, prandaj del vetëm në SAD dhe DDD.

## 7. Supozime që duhen vërtetuar me shoqatën

Këto janë hipoteza, jo fakte të konfirmuara:

1. Raportet vijnë nga qytetarët dhe duhet të verifikohen nga koordinatori para publikimit.
2. Vullnetarët verifikohen nga shoqata para se të marrin llogari.
3. Aftësitë dhe certifikatat që kërkohen për një mision përcaktohen nga koordinatori.
