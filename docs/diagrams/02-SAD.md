# The Trace · Dokumenti i arkitekturës së softuerit (SAD)

**Lënda:** Dizajni i Sistemit të Softuerit · Kolegji UBT · 2026
**Grupi:** Diona Hakaj (Moduli A · Rastet dhe Operacionet) · Eliza Halili (Moduli B · Vullnetarët dhe Mobilizimi)

---

## 1. Përmbledhja e produktit

### 1.1 Vizioni

_The Trace: platforma që e shpejton kërkimin e njerëzve të humbur._

The Trace është platformë web për Shoqatën e Kërkim-Shpëtimit të Kosovës. Ajo ka një **faqe publike** (udhëzime emergjence, raportim i personit të humbur, aplikim për vullnetar) dhe një **dashboard privat** për koordinatorët, vullnetarët dhe administratorët.

**The Trace nuk e zëvendëson numrin 112.** Në emergjencë të menjëhershme thirret 112 së pari. Faqja publike e thotë këtë qartë.

### 1.2 Palët e interesuara

| Pala                                              | Interesi                                                                                           |
| ------------------------------------------------- | -------------------------------------------------------------------------------------------------- |
| Shoqata e Kërkim-Shpëtimit të Kosovës             | Të organizojë rastet dhe vullnetarët më shpejt dhe me më pak gabime                                |
| Koordinatorët                                     | Të verifikojnë raportet, të hapin raste, të ftojnë vullnetarët e duhur                             |
| Vullnetarët                                       | Të marrin ftesa që u përshtaten (aftësi, afërsi, disponueshmëri) dhe të vendosin vetë nëse shkojnë |
| Qytetarët / familjarët                            | Të raportojnë shpejt dhe të dinë çfarë të bëjnë                                                    |
| Institucionet (policia, 112, shërbimet mjekësore) | Informacion i koordinuar, pa dyfishim                                                              |
| Administratorët                                   | Menaxhim i sigurt i llogarive dhe auditim                                                          |

### 1.3 Tregu i synuar

Shoqatat e kërkim-shpëtimit dhe organizatat e ngjashme vullnetare në Kosovë, me mundësi zgjerimi në rajon. Në kuadër të lëndës, produkti është prototip për një shoqatë.

### 1.4 Problemet organizative (hipoteza për t'u vërtetuar)

Këto nuk janë fakte të konfirmuara. Janë sfida të mundshme që duhen vërtetuar me shoqatën.

| #   | Problemi i mundshëm                                            | Përfitimi nga zgjidhja digjitale | Në këtë projekt                               |
| --- | -------------------------------------------------------------- | -------------------------------- | --------------------------------------------- |
| 1   | Menaxhimi i operacioneve të shpëtimit                          | I lartë                          | **Moduli A**                                  |
| 2   | Menaxhimi i vullnetarëve (aftësi, certifikata, disponueshmëri) | I lartë                          | **Moduli B**                                  |
| 3   | Pajisjet dhe inventari                                         | I mesëm                          | Punë e ardhshme                               |
| 4   | Harta dhe vendndodhjet                                         | I lartë                          | Moduli A (zonat) dhe B (distanca)             |
| 5   | Komunikimi me publikun                                         | I lartë                          | **Moduli A** (raportimi) dhe **B** (aplikimi) |
| 6   | Trajnimet dhe aktivitetet                                      | I mesëm                          | Punë e ardhshme                               |
| 7   | Raportet dhe statistikat                                       | Rrjedh nga të tjerat             | Punë e ardhshme                               |

Pyetje për shoqatën: si ndiqen rastet dhe vullnetarët sot (WhatsApp, Excel, letër)? Sa zgjat thirrja e vullnetarëve? Cilat të dhëna janë të ndjeshme? Kush ka nevojë për qasje në çfarë?

---

## 2. Kërkesat kryesore

### 2.1 Funksionale

- **F1** Qytetari raporton person të humbur pa llogari.
- **F2** Koordinatori verifikon (me telefonatë kthimi) ose refuzon raportin.
- **F3** Rasti kalon nëpër ciklin e jetës: Reported → Verified → Active ↔ Suspended → Closed.
- **F4** Koordinatori vizaton zona kërkimi në hartë dhe ndjek progresin e tyre.
- **F5** Ditari i operacionit regjistron çdo veprim.
- **F6** Qytetari aplikon për vullnetar. Koordinatori e shqyrton dhe e miraton ose e refuzon.
- **F7** Vullnetari menaxhon aftësitë, certifikatat (me skadim) dhe disponueshmërinë.
- **F8** Kur rasti aktivizohet, sistemi i rendit vullnetarët (aftësi, afërsi, disponueshmëri) dhe dërgon ftesa.
- **F9** Vullnetari pranon ose refuzon. Pas pranimit shihen detajet e plota dhe lejohet ndarja e vendndodhjes.
- **F10** Administratori krijon koordinatorë dhe pezullon ose revokon llogari.

### 2.2 Jofunksionale

| Atributi         | Kërkesa                                                                           |
| ---------------- | --------------------------------------------------------------------------------- |
| Siguria          | Rolet, 2FA për stafin, audit log, pa regjistrim të hapur, rregull "duhet ta dish" |
| Privatësia       | Minimizim i të dhënave, vendndodhje vetëm gjatë misionit, fshirje pas mbylljes    |
| Performanca      | Ftesat krijohen brenda 5 sekondave nga aktivizimi                                 |
| Modifikueshmëria | Strategji e re përputhjeje ose status i ri pa prekur modulet e tjera              |
| Besueshmëria     | Ndryshimet e gjendjes janë transaksionale; kalimet e paligjshme refuzohen         |
| Përdorshmëria    | Faqe e thjeshtë, e përshtatshme për celular, në gjuhën shqipe                     |

---

## 3. Stili arkitekturor

### 3.1 Stili i zgjedhur

**Shtresor (Layered)**, me elemente **event-driven** për komunikimin ndërmjet moduleve (modeli Observer).

Rregulli i varësive: **një shtresë thërret vetëm shtresën direkt poshtë saj.**

```
Prezantimi (Presentation)  →  Logjika e biznesit (Business)  →  Qasja në të dhëna (Data)
```

### 3.2 Pse i shërben produktit

1. **Siguria.** Autorizimi dhe rregullat e privatësisë jetojnë në një vend (shtresa e biznesit), jo të shpërndara nëpër ekran dhe bazë të dhënash.
2. **Ndarja e punës.** Çdo anëtare e shkruan modulin e vet nëpër të tria shtresat, pa pengesa reciproke.
3. **Testueshmëria.** Rregullat (makinat e gjendjeve, përputhja) janë klasa të pastra pa varësi nga HTTP ose bazë të dhënash.
4. **Lidhje e lirshme mes moduleve.** Moduli A publikon ngjarje, moduli B abonohet. A nuk e njeh B.

### 3.3 Ku vendoset secili modul

|                | Moduli A · Rastet dhe Operacionet (Diona)  | E përbashkët                                          | Moduli B · Vullnetarët dhe Mobilizimi (Eliza)        |
| -------------- | ------------------------------------------ | ----------------------------------------------------- | ---------------------------------------------------- |
| **Prezantimi** | `Controllers/Cases`, React `modules/cases` | `Controllers/Shared`, React `shared` (Header, Footer) | `Controllers/Volunteers`, React `modules/volunteers` |
| **Biznesi**    | `Business/Cases`                           | `Business/Shared`                                     | `Business/Volunteers`                                |
| **Të dhënat**  | `Data/Cases`                               | `Data/Shared`                                         | `Data/Volunteers`                                    |

---

## 4. Modelet arkitekturore

### 4.1 Diagrami i arkitekturës

![Diagrami i arkitekturës](diagrams/02-architecture-layers.png)

#### Përgjegjësitë e shtresave

| Shtresa    | Përgjegjësitë                                                                                                                                                                   |
| ---------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Prezantimi | Ekranet React; kontrollerët ASP.NET Core që marrin kërkesat HTTP, e mapojnë hyrjen në DTO, kontrollojnë politikat e autorizimit dhe kthejnë përgjigjen. **Pa logjikë biznesi.** |
| Biznesi    | Rregullat e fushës: ciklet e jetës, validimi, kushtet paraprake, përputhja e vullnetarëve, ngjarjet, auditimi. Ekspozon DTO-të, jo entitetet.                                   |
| Të dhënat  | Entitetet, `DbContext`, depot (repositories), konfigurimi i MySQL.                                                                                                              |

### 4.2 Modeli statik (paketat dhe varësitë e lejuara)

![Modeli statik](diagrams/03-static-packages.png)

Varësitë e lejuara zbatohen nga **referencat e projekteve**:
`TheTrace.Presentation → TheTrace.Business → TheTrace.Data`. Presentation nuk e referon Data. Business e regjistron Data përmes `AddTheTraceBusiness(...)`, kështu që rrënja e kompozimit në Presentation nuk e prek kurrë Data drejtpërdrejt.

Vija me pika (B → A) është e vetmja varësi mes moduleve dhe shkon vetëm te ndërfaqet: `ICaseQueryService` dhe `ICaseEventObserver`. Nuk ka varësi rrethore.

### 4.3 Komponentët gjatë ekzekutimit

![Komponentët gjatë ekzekutimit](diagrams/04-runtime.png)

### 4.4 Modeli dinamik 1: mobilizimi (ndërveprim i të dy moduleve)

![Sekuenca e mobilizimit](diagrams/05-seq-mobilization.png)

Koordinatori aktivizon një rast (A). `CaseEventPublisher` njofton abonentët. `MobilizationCaseObserver` (B) e merr ngjarjen `CaseActivated`, merr informacionin minimal të rastit nga `ICaseQueryService` (A), rendit vullnetarët me `MatchingEngine` dhe krijon ftesat. Vullnetari sheh vetëm minimumin. Pas pranimit krijohet `Assignment` dhe hapen detajet e plota.

### 4.5 Modeli dinamik 2: verifikimi dhe aktivizimi i vullnetarit

![Sekuenca e verifikimit](diagrams/06-seq-vetting.png)

---

## 5. DeSCRIPTR

### 5.1 De: ndarja në module

Sistemi ndahet në **2 module** (numri i anëtareve):

| Moduli                             | Përgjegjësia në fushën e problemit                | Pronarja     |
| ---------------------------------- | ------------------------------------------------- | ------------ |
| **A · Rastet dhe Operacionet**     | Jeta e një rasti, nga raportimi deri te mbyllja   | Diona Hakaj  |
| **B · Vullnetarët dhe Mobilizimi** | Kush mund të ndihmojë, kush ftohet dhe kush shkon | Eliza Halili |

Puna e përbashkët (nuk llogaritet si modul): modeli konceptual, skeleti i shtresave, autentifikimi, konfigurimi.

### 5.2 Moduli A · Rastet dhe Operacionet

#### S: gjendjet e dukshme nga jashtë

- **Rasti (RescueCase):** `Reported`, `Verified`, `Rejected`, `Active`, `Suspended`, `Closed`.
- **Zona e kërkimit (SearchArea):** `Planned`, `InProgress`, `Searched`.
- **Publikimi:** `isPublished` (true ose false).

#### C: bashkëpunimet

| Kush                    | Çfarë bën                                                                      | Kur                    |
| ----------------------- | ------------------------------------------------------------------------------ | ---------------------- |
| Qytetari                | Dërgon raport                                                                  | Kur humbet dikush      |
| Koordinatori            | Verifikon, aktivizon, pezullon, mbyll, vizaton zona, shkruan shënime, publikon | Gjatë operacionit      |
| Moduli B                | Merr informacion minimal dhe detaje misioni; abonohet te ngjarjet              | Pas aktivizimit        |
| Shërbimet e përbashkëta | Audit log, autentifikim                                                        | Çdo lexim ose ndryshim |

#### R: përgjegjësitë

- **Të dhënat:** rasti, personi i humbur, zonat, ditari, aftësitë e kërkuara.
- **Sjellja:** kalimet e ligjshme të gjendjes, rregullat e publikimit, ndërtimi i ngjarjeve, kodi i rastit.

#### I: ndërfaqja (shërbimet e ofruara)

Të gjitha operacionet me kushte paraprake hedhin përjashtim kuptimplotë kur shkelen: `InvalidInputException` (hyrje e pavlefshme), `NotFoundException`, `ForbiddenException`, `BusinessRuleException` (kalim i paligjshëm).

| Shërbimi                                         | Syntax / Pre / Post                                                                                                                                                                                                                                                                                                                                                                                            |
| ------------------------------------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Raportim i personit të humbur**                | **Syntax:** `ReportAsync(ReportMissingPersonRequest r) : CaseReceiptDto` <br>**Pre:** `r` nuk është null; emri i personit nuk është bosh; telefoni i raportuesit ka të paktën 6 shifra; koha e fundit e parë nuk është në të ardhmen. <br>**Post:** Krijohet rast me status `Reported` dhe `isPublished = false`; gjenerohet kodi (p.sh. `TR-2026-0001`); shtohet hyrje në ditar. Rasti nuk shihet publikisht. |
| **Verifikim**                                    | **Syntax:** `VerifyAsync(int caseId, ActorContext actor) : CaseSummaryDto` <br>**Pre:** aktori është koordinator ose administrator; rasti ekziston; statusi është `Reported`. <br>**Post:** statusi `Verified`; ruhet kush e verifikoi; publikohet `CaseVerified`; shtohet hyrje në ditar.                                                                                                                     |
| **Refuzim**                                      | **Syntax:** `RejectAsync(int caseId, string reason, ActorContext actor)` <br>**Pre:** statusi `Reported`; arsyeja jo e zbrazët. <br>**Post:** statusi `Rejected` (gjendje përfundimtare).                                                                                                                                                                                                                      |
| **Aktivizim**                                    | **Syntax:** `ActivateAsync(int caseId, ActorContext actor) : CaseSummaryDto` <br>**Pre:** statusi `Verified` ose `Suspended`. <br>**Post:** statusi `Active`; vendoset `openedAt` herën e parë; publikohet `CaseActivated`.                                                                                                                                                                                    |
| **Pezullim**                                     | **Syntax:** `SuspendAsync(int caseId, string reason, ActorContext actor)` <br>**Pre:** statusi `Active`; arsyeja jo e zbrazët. <br>**Post:** statusi `Suspended`; publikohet `CaseSuspended`.                                                                                                                                                                                                                  |
| **Mbyllje**                                      | **Syntax:** `CloseAsync(int caseId, string note, ActorContext actor)` <br>**Pre:** statusi `Verified`, `Active` ose `Suspended`; shënimi jo i zbrazët. <br>**Post:** statusi `Closed`; `closedAt` vendoset; `isPublished = false`; publikohet `CaseClosed`.                                                                                                                                                    |
| **Publikim**                                     | **Syntax:** `PublishAsync(int caseId, string summary, ActorContext actor) : PublicCaseDto` <br>**Pre:** statusi `Verified`, `Active` ose `Suspended`; përmbledhja ka 1 deri 500 shkronja. <br>**Post:** `isPublished = true`; publiku sheh vetëm kodin, përmbledhjen dhe emrin; asnjë telefon, vendndodhje të saktë ose të dhëna të raportuesit.                                                               |
| **Shtim zone**                                   | **Syntax:** `AddAreaAsync(int caseId, AreaRequest r, ActorContext actor) : SearchAreaDto` <br>**Pre:** rasti nuk është `Closed` ose `Rejected`; gjerësia në [-90, 90], gjatësia në [-180, 180]; rrezja 50 deri 50 000 m. <br>**Post:** krijohet zonë me status `Planned`.                                                                                                                                      |
| **Ndryshim statusi i zonës**                     | **Syntax:** `SetAreaStatusAsync(int areaId, AreaStatus s, ActorContext actor)` <br>**Pre:** kalimi është i ligjshëm sipas `SearchAreaStateMachine`. <br>**Post:** statusi ndryshon dhe regjistrohet në ditar.                                                                                                                                                                                                  |
| **Informacion minimal i rastit** (ofrohet për B) | **Syntax:** `GetCaseInfoAsync(int caseId) : CaseInfoDto?` <br>**Pre:** asnjë. <br>**Post:** kthen statusin, përparësinë, aftësitë e kërkuara dhe vendndodhjen e **përafërt** (e rrumbullakosur në 2 shifra dhjetore, rreth 1 km); `null` nëse rasti nuk ekziston. Pa emra, pa telefona.                                                                                                                        |
| **Detaje misioni** (ofrohet për B)               | **Syntax:** `GetMissionDetailsAsync(int caseId, ActorContext actor) : CaseMissionDto?` <br>**Pre:** thirrësi (moduli B) ka verifikuar caktim aktiv për këtë vullnetar dhe rast; rasti është `Active`. <br>**Post:** kthen detajet e plota (personi, vendi i saktë, zonat); shkruan hyrje auditi "lexim i rastit".                                                                                              |
| **Abonim në ngjarje** (Observer)                 | **Syntax:** `Subscribe(ICaseEventObserver o)` / `Unsubscribe(o)` <br>**Pre:** `o` nuk është null. <br>**Post:** `o` merr çdo `CaseEvent` të ardhshëm; një abonent që dështon nuk pengon të tjerët.                                                                                                                                                                                                             |

**Shërbime të kërkuara:** shërbimet e përbashkëta të auditimit (`IAuditLogger`), katalogu i aftësive (`ISkillCatalogService`), ora (`IClock`).

#### P: vetitë

- **Performanca:** lista e rasteve hapet brenda 2 sekondave për deri në 1 000 raste (indeksim sipas statusit).
- **Besueshmëria:** çdo kalim gjendjeje është transaksional; kalimet e paligjshme refuzohen; një abonent që dështon nuk e prish aktivizimin.
- **Siguria:** raportet e paverifikuara nuk dalin kurrë publikisht; çdo lexim i detajeve audit-ohet.

#### T: kalimet midis gjendjeve

![Gjendjet e rastit](diagrams/07-state-case.png)

![Gjendjet e zonës](diagrams/08-state-area.png)

#### R: marrëdhëniet

- **Ofron** shërbime për B: `ICaseQueryService`, ngjarjet `CaseEvent`.
- **Përdor** shërbime të përbashkëta: `IAuditLogger`, `ISkillCatalogService`.
- **Nuk përdor** asgjë nga B.

### 5.3 Moduli B · Vullnetarët dhe Mobilizimi

#### S: gjendjet e dukshme nga jashtë

- **Aplikimi:** `Submitted`, `UnderReview`, `Approved`, `Rejected`.
- **Llogaria:** `Pending`, `Active`, `Suspended`, `Revoked`.
- **Disponueshmëria:** `Available`, `Unavailable`, `OnMission`.
- **Ftesa:** `Pending`, `Accepted`, `Declined`, `Expired`, `Cancelled`.

#### C: bashkëpunimet

| Kush                    | Çfarë bën                                                              | Kur                              |
| ----------------------- | ---------------------------------------------------------------------- | -------------------------------- |
| Qytetari                | Dërgon aplikim për vullnetar                                           | Kur dëshiron të ndihmojë         |
| Koordinatori            | Shqyrton, miraton ose refuzon aplikimin; fton manualisht; anulon ftesa | Para dhe gjatë operacionit       |
| Vullnetari              | Mban profilin, pranon ose refuzon ftesa, ndan vendndodhjen në mision   | Pas aktivizimit të llogarisë     |
| Moduli A                | Jep informacion të rastit dhe ngjarje                                  | Çdo aktivizim, pezullim, mbyllje |
| Shërbimet e përbashkëta | Aktivizim llogarie, email, audit                                       | Gjatë vetting-ut                 |

#### R: përgjegjësitë

- **Të dhënat:** vullnetari, aftësitë, certifikatat, ftesat, caktimet.
- **Sjellja:** shqyrtimi i aplikimit, përputhja (renditja), ciklet e ftesës, caktimi, ndarja e kufizuar e vendndodhjes, pastrimi pas mbylljes.

#### I: ndërfaqja (shërbimet e ofruara)

| Shërbimi                     | Syntax / Pre / Post                                                                                                                                                                                                                                                                                                                                   |
| ---------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Dërgim aplikimi**          | **Syntax:** `SubmitAsync(VolunteerApplicationRequest r) : ApplicationReceiptDto` <br>**Pre:** emaili ka format të vlefshëm dhe nuk është përdorur nga aplikim aktiv; emri dhe telefoni jo bosh; kodi i sjelljes pranuar. <br>**Post:** krijohet vullnetar me `applicationStatus = Submitted`, llogari `Pending` **pa fjalëkalim** (nuk mund të hyjë). |
| **Nisje shqyrtimi**          | **Syntax:** `StartReviewAsync(int id, ActorContext actor)` <br>**Pre:** aktori koordinator ose administrator; statusi `Submitted`. <br>**Post:** statusi `UnderReview`.                                                                                                                                                                               |
| **Miratim**                  | **Syntax:** `ApproveAsync(int id, string note, ActorContext actor)` <br>**Pre:** statusi `UnderReview`; shënimi jo i zbrazët (rezultati i telefonatës dhe kontrollit). <br>**Post:** statusi `Approved`; gjenerohet token aktivizimi njëpërdorimsh (ruhet vetëm hash-i), skadon pas 48 orësh; dërgohet linku me `IEmailSender`.                       |
| **Refuzim**                  | **Syntax:** `RejectAsync(int id, string note, ActorContext actor)` <br>**Pre:** statusi `Submitted` ose `UnderReview`. <br>**Post:** statusi `Rejected`; llogaria mbetet pa qasje.                                                                                                                                                                    |
| **Krijim ftesash**           | **Syntax:** `CreateInvitationsForCaseAsync(int caseId)` <br>**Pre:** rasti është `Active` sipas `ICaseQueryService`. <br>**Post:** për vullnetarët e renditur me pikë ≥ pragut (maksimumi N) që nuk kanë ftesë të hapur, krijohet ftesë `Pending` me afat skadimi. Pa kandidat të përshtatshëm, nuk krijohet asgjë dhe nuk ka gabim.                  |
| **Përgjigje në ftesë**       | **Syntax:** `RespondAsync(int invitationId, int volunteerId, bool accept) : InvitationDto` <br>**Pre:** ftesa i përket vullnetarit; statusi `Pending`; nuk ka skaduar; llogaria `Active`. <br>**Post:** pranim: statusi `Accepted`, krijohet `Assignment`, disponueshmëria `OnMission`. Refuzim: statusi `Declined`.                                  |
| **Detaje misioni**           | **Syntax:** `GetMissionAsync(int volunteerId, int caseId) : CaseMissionDto` <br>**Pre:** ekziston caktim aktiv për këtë vullnetar dhe rast. <br>**Post:** kthen detajet e plota nga A. Ndryshe `ForbiddenException`.                                                                                                                                  |
| **Përditësim vendndodhjeje** | **Syntax:** `UpdateLocationAsync(int volunteerId, int caseId, double lat, double lng)` <br>**Pre:** caktim aktiv, `shareLocation = true`, rasti `Active`, koordinata të vlefshme. <br>**Post:** ruhet vendndodhja e fundit.                                                                                                                           |
| **Mbyllje e caktimeve**      | **Syntax:** `EndAssignmentsForCaseAsync(int caseId)` <br>**Pre:** asnjë. <br>**Post:** caktimet përfundojnë; **vendndodhjet fshihen**; ftesat `Pending` anulohen; disponueshmëria kthehet në `Available`.                                                                                                                                             |
| **Renditje kandidatësh**     | **Syntax:** `RankAsync(CaseInfoDto c) : IReadOnlyList<RankedCandidate>` <br>**Pre:** `c` nuk është null. <br>**Post:** lista e renditur zbritës sipas pikëve; kandidatët e skualifikuar (jo të disponueshëm, pa aftësi të kërkuara të vlefshme) mungojnë.                                                                                             |

**Shërbime të kërkuara nga A:** `ICaseQueryService.GetCaseInfoAsync`, `ICaseQueryService.GetMissionDetailsAsync`, `ICaseEventObserver` (e implementon). **Nga të përbashkëtat:** `IAuditLogger`, `IEmailSender`, `IAuthService` (aktivizimi), `ISkillCatalogService`.

#### P: vetitë

- **Performanca:** ftesat krijohen brenda 5 sekondave nga aktivizimi për deri në 500 vullnetarë.
- **Besueshmëria:** një ftesë mund të pranohet vetëm një herë; ftesat e skaduara pastrohen nga një shërbim në sfond.
- **Privatësia:** vendndodhja e vullnetarit ruhet vetëm gjatë caktimit aktiv dhe fshihet në mbyllje.
- **Zgjerueshmëria:** një strategji e re përputhjeje shtohet duke implementuar `IMatchingStrategy`.

#### T: kalimet midis gjendjeve

![Gjendjet e aplikimit](diagrams/09-state-application.png)

![Gjendjet e ftesës](diagrams/10-state-invitation.png)

#### R: marrëdhëniet

- **Kërkon** nga A: `ICaseQueryService`; **abonohet** te `ICaseEventObserver`.
- **Përdor** shërbime të përbashkëta.
- **Ofron** për A: asgjë të drejtpërdrejtë. Të dyja palët mbeten të lidhura vetëm përmes ndërfaqeve.

> **Plotësimi i kërkesës 3.2:** B përdor shërbime të A, dhe A i ofron shërbime B. Modulet nuk janë aplikacione të ndara: të dyja ekzekutohen në të njëjtin proces.

---

## 6. Qasja, siguria dhe privatësia

### 6.1 Parimi: askush nuk e hap vetë një llogari

Aplikacioni mban të dhëna të ndjeshme (fëmijë, vendndodhje, shëndet). Një person keqdashës mund t'i përdorë për të gjetur dikë ose për ta prishur një kërkim. Prandaj besimi vendoset me **verifikim njerëzor nga shoqata**, i mbështetur nga kontrolle teknike.

| Roli          | Si merr llogari                                                                                                                   |
| ------------- | --------------------------------------------------------------------------------------------------------------------------------- |
| Vullnetar     | Aplikim publik, shqyrtim nga koordinatori (telefonatë, identiteti, certifikatat), miratim, link aktivizimi njëpërdorimsh (48 orë) |
| Koordinator   | Krijohet vetëm nga administratori (ftesë plus link aktivizimi)                                                                    |
| Administrator | Krijohet në instalim (seed), kurrë përmes faqes publike                                                                           |

### 6.2 Kontrollet teknike

| Kontrolli                                                    | Zbatimi                                                                                                                                                                  |
| ------------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 2FA (TOTP) i detyrueshëm për koordinatorë dhe administratorë | `TotpService` me Otp.NET; sekreti shfaqet gjatë aktivizimit                                                                                                              |
| Statuset e llogarisë                                         | `Pending`, `Active`, `Suspended`, `Revoked`; kontrollohet në **çdo kërkesë**, pra pezullimi vlen menjëherë                                                               |
| Rregulli "duhet ta dish"                                     | Para pranimit, vullnetari sheh vetëm aftësitë, zonën e përafërt dhe llojin e nevojës; detajet e plota vetëm pas pranimit, vetëm për atë rast, vetëm gjatë caktimit aktiv |
| Mbrojtja e hyrjes                                            | Kufizim kërkesash, bllokim i përkohshëm pas 5 dështimeve, mesazhe të përgjithshme gabimi (pa zbulim të përdoruesve ekzistues), politikë fjalëkalimi                      |
| Endpoint-et publike                                          | Kufizim kërkesash, telefon i detyrueshëm për telefonatë kthimi, asgjë publike pa verifikim, ndërfaqe `ICaptchaVerifier` e gatshme për CAPTCHA                            |
| Audit log                                                    | Vetëm shtim: hyrjet, ndryshimet e llogarive, vendimet mbi aplikimet, leximi i rasteve, veprimet mbi ftesat, qasja në vendndodhje                                         |
| Fjalëkalimet                                                 | PBKDF2 me kripë të rastësishme dhe 210 000 iteracione                                                                                                                    |
| Sekretet                                                     | Asnjëherë në kod; User Secrets ose variabla mjedisi; në repozitor vetëm `appsettings.Example.json`                                                                       |
| Minimizimi                                                   | Vendndodhja e vullnetarit fshihet kur mbyllet rasti; rastet e mbyllura hiqen nga publikimi                                                                               |

### 6.3 Kufizimi i ndershëm

Asnjë softuer nuk e parandalon plotësisht shtirjen e dikujt tjetër. Kontrolli më i fortë është **procesi njerëzor i verifikimit nga shoqata**. Politika e saktë e verifikimit është supozim që duhet vërtetuar me shoqatën.

### 6.4 Ç'është e thjeshtuar për prototipin

- JWT ka jetëgjatësi të shkurtër (30 minuta), por **nuk ka token rifreskimi** (refresh token). Është punë e ardhshme.
- Emaili shkruhet në një _dev outbox_ (skedar dhe log), jo te ofrues real emaili.
- CAPTCHA është e parashikuar si ndërfaqe, por nuk është e lidhur.

---

## 7. Atributet e cilësisë

### 7.1 Pema e dobisë (utility tree)

![Pema e dobisë](diagrams/11-utility-tree.png)

Vlerësimi është (rëndësia, vështirësia) me H = e lartë, M = e mesme, L = e ulët.

| ID  | Atributi         | Skenari                                                               | Rëndësia | Vështirësia | Pronarja |
| --- | ---------------- | --------------------------------------------------------------------- | -------- | ----------- | -------- |
| A1  | Siguria          | Një raport i paverifikuar nuk shihet kurrë publikisht                 | H        | M           | Diona    |
| A2  | Siguria          | Çdo lexim i detajeve të rastit regjistrohet në audit log              | H        | L           | Diona    |
| A3  | Modifikueshmëria | Shtimi i një statusi të ri të rastit nuk prek modulin B               | M        | L           | Diona    |
| A4  | Performanca      | Lista e rasteve hapet brenda 2 sekondave                              | M        | L           | Diona    |
| B1  | Privatësia       | Vendndodhja e vullnetarit shihet vetëm gjatë misionit të pranuar      | H        | M           | Eliza    |
| B2  | Siguria          | Llogaria e vullnetarit aktivizohet vetëm pas shqyrtimit dhe miratimit | H        | M           | Eliza    |
| B3  | Modifikueshmëria | Një strategji e re përputhjeje shtohet pa ndryshuar ekzistueset       | M        | L           | Eliza    |
| B4  | Performanca      | Ftesat krijohen brenda 5 sekondave nga aktivizimi                     | H        | M           | Eliza    |

### 7.2 Skenar i përshkruar në detaje: A1 (raporti i paverifikuar nuk është publik)

| Element                   | Përshkrimi                                                                                                                                                                                                                |
| ------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Burimi i stimulit**     | Person i paidentifikuar (ose keqdashës)                                                                                                                                                                                   |
| **Stimuli**               | Dërgon raport të rremë, pastaj kërkon `GET /api/public/cases` ose e hamendëson kodin e rastit                                                                                                                             |
| **Mjedisi**               | Sistemi në punë normale, raporti në status `Reported`                                                                                                                                                                     |
| **Artefakti**             | Moduli A: `CasePublicationService`, `PublicCasesController`                                                                                                                                                               |
| **Përgjigjja**            | Pyetja publike kthen vetëm raste me `isPublished = true` **dhe** status `Verified`, `Active` ose `Suspended`. Rasti `Reported` nuk kthehet; kërkesa për kodin e tij kthen 404 (jo 403, që të mos konfirmohet ekzistenca). |
| **Matja e përgjigjes**    | 0 raste të paverifikuara në 1 000 kërkesa të testuara; test njësie për `ListPublicAsync` dhe `GetPublicAsync` që e provon këtë                                                                                            |
| **Taktika arkitekturore** | Filtri jeton në shtresën e biznesit (jo në kontroller); `PublishAsync` kërkon status të verifikuar; `PublicCaseDto` nuk përmban fusha të ndjeshme (telefon, vendndodhje e saktë)                                          |

### 7.3 Skenar i përshkruar në detaje: B1 (vendndodhja vetëm gjatë misionit)

| Element                | Përshkrimi                                                                                                                                              |
| ---------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Burimi i stimulit**  | Koordinatori mbyll rastin, ose vullnetari tenton të dërgojë vendndodhje pas mbylljes                                                                    |
| **Stimuli**            | Ngjarja `CaseClosed`, ose `POST /api/missions/{caseId}/location` pas mbylljes                                                                           |
| **Mjedisi**            | Rast me caktime aktive                                                                                                                                  |
| **Artefakti**          | Moduli B: `MobilizationCaseObserver`, `MissionService`                                                                                                  |
| **Përgjigjja**         | Në `CaseClosed`, `EndAssignmentsForCaseAsync` përfundon caktimet dhe fsheh vendndodhjet. Çdo përditësim pas mbylljes refuzohet me `ForbiddenException`. |
| **Matja e përgjigjes** | Pas mbylljes, 0 rreshta me vendndodhje jo-null për atë rast; përditësimi pas mbylljes refuzohet 100%                                                    |

---

## 8. Hartimi ndërmjet modeleve

### 8.1 Modeli konceptual → modulet → shtresat

| Koncepti          | Moduli       | Klasa në kod (DDD)             | Shtresat ku shfaqet                                                       |
| ----------------- | ------------ | ------------------------------ | ------------------------------------------------------------------------- |
| User              | E përbashkët | `User`                         | Data, Business (`AuthService`), Presentation (`AuthController`)           |
| Skill             | E përbashkët | `Skill`                        | Data, Business (`SkillCatalogService`), Presentation (`SkillsController`) |
| Case              | A            | `RescueCase`                   | Data, Business (shërbimet e rasteve), Presentation (`CasesController`)    |
| MissingPerson     | A            | `MissingPerson`                | Data, Business                                                            |
| SearchArea        | A            | `SearchArea`                   | Data, Business (`SearchAreaService`), Presentation                        |
| OperationLogEntry | A            | `OperationLogEntry`            | Data, Business (`OperationLogService`)                                    |
| Volunteer         | B            | `Volunteer` (trashëgon `User`) | Data, Business (`VolunteerProfileService`), Presentation                  |
| Certification     | B            | `Certification`                | Data, Business, Presentation                                              |
| Invitation        | B            | `Invitation`                   | Data, Business (`MobilizationService`), Presentation                      |
| Assignment        | B            | `Assignment`                   | Data, Business (`MissionService`)                                         |

### 8.2 Marrëdhëniet e përdorimit ndërmjet shtresave (rreshtat përdorin klasat e kolonave)

|                  | Business                                                                                                                                                                            | Data                                                                                                                          |
| ---------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------- |
| **Presentation** | `ICaseOperationsFacade`, `ICaseQueryService`, `IVolunteerApplicationService`, `IVolunteerProfileService`, `IMobilizationService`, `IMissionService`, `IAuthService`, `IAuditLogger` | _(asgjë; e ndaluar)_                                                                                                          |
| **Business**     | _(brenda shtresës)_                                                                                                                                                                 | `ICaseRepository`, `IVolunteerRepository`, `IInvitationRepository`, `IUserRepository`, `IAuditRepository`, `ISkillRepository` |

### 8.3 Komponentët e ekzekutimit dhe modulet

| Komponenti i ekzekutimit | Modulet                                                                             |
| ------------------------ | ----------------------------------------------------------------------------------- |
| React SPA                | `frontend/src/modules/cases`, `modules/volunteers`, `shared`                        |
| ASP.NET Core Web API     | `TheTrace.Presentation` plus `TheTrace.Business` plus `TheTrace.Data`               |
| InvitationExpiryWorker   | `TheTrace.Presentation/Workers` (thërret `IMobilizationService.ExpireOverdueAsync`) |
| MySQL                    | skema e krijuar nga `TheTraceDbContext`                                             |
| Dev outbox               | `DevOutboxEmailSender` (skedar `dev-outbox/`)                                       |

---

## 9. Arsyetimi i arkitekturës

### 9.1 Problemi dhe kufizimet

Sistem me të dhëna të ndjeshme, dy zhvilluese, afat semestri, stack i caktuar (React, ASP.NET Core, MySQL), dhe stilet e pranuara nga lënda (shtresor, pipe-and-filter, shared-data, event-driven).

### 9.2 Alternativat e shqyrtuara

| Alternativa               | Pse u hodh poshtë                                                                                                                                              |
| ------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Mikroshërbime**         | Dy zhvilluese dhe një sistem i vogël: kosto e madhe operative (deploy, rrjet, konsistencë) pa përfitim. Gjithashtu, nuk është në listën e stileve të pranuara. |
| **Hexagonal**             | Mirë për testueshmëri, por nuk është në listën e stileve të pranuara dhe e vështirëson dallimin e qartë të moduleve nëpër shtresa.                             |
| **Event-driven i pastër** | Ngjarjet janë të përshtatshme për njoftimin A → B, por rrjedha kryesore (CRUD plus rregulla) është e drejtpërdrejtë. Përdoret vetëm aty ku ndihmon.            |
| **Shared-data**           | Do t'i lidhte të dy modulet përmes bazës; humbet kontrolli i rregullave dhe privatësisë.                                                                       |

### 9.3 Pse u zgjodh shtresor plus Observer

- Përputhet drejt me kërkesën: secila nga ne shkruan modulin e saj nëpër të tria shtresat.
- Rregulli i privatësisë ("vendndodhja vetëm gjatë misionit", "raporti i paverifikuar nuk është publik") vendoset në shtresën e biznesit, një herë.
- **Observer** e shkëput B nga A: A publikon `CaseEvent`, B abonohet. Një modul i tretë i ardhshëm (p.sh. pajisjet) mund të abonohet pa ndryshuar A.
- **Strategy** (te B) e bën përputhjen të zgjerueshme. **Facade** (te A) e ul numrin e pikave të hyrjes në modul.

---

## 10. Punë e ardhshme

Moduli i pajisjeve dhe inventarit, trajnimet dhe ngjarjet, raportet dhe statistikat, token rifreskimi, CAPTCHA reale, ofrues real emaili, njoftime push. Të gjitha varen nga vërtetimi i nevojave me shoqatën.
