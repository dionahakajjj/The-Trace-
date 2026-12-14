aq# Trace: Search and Rescue Management Platform

**Trace - the platform that speeds up the search for missing people.**

Trace is a web platform for managing missing-person cases, volunteers and search-and-rescue operations in Kosovo. Citizens can report a missing person and apply as volunteers. Volunteers record their skills and certifications. Coordinators open cases, follow their status on an interactive map, and invite the right volunteers for each one.

> Course project for **Software System Design** (Dizajni i Sistemit të Softuerit), UBT College, 2026.
> Lecturer: PhD(c) Greta Ahma.

> **Emergency notice:** Trace does not replace the emergency number 112. In an immediate emergency, call 112 first.

## Team

- Diona Hakaj
- Eliza Halili

## Responsibilities

The group has 2 members, so the system has 2 modules. Each member is responsible for one module, implemented across all layers.

| Member       | Module                                                                                                     | Packages / classes                                                                                                          |
| ------------ | ---------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------- |
| Diona Hakaj  | **Cases and Operations** (missing-person reports, case status, search areas on the map, operation log)     | `Presentation/Cases`, `Business/Cases`, `Data/Cases` (e.g. `Case`, `MissingPerson`, `SearchArea`)                           |
| Eliza Halili | **Volunteers and Mobilization** (profiles, skills, certifications, availability, invitations, assignments) | `Presentation/Volunteers`, `Business/Volunteers`, `Data/Volunteers` (e.g. `Volunteer`, `Skill`, `Invitation`, `Assignment`) |

Shared group work: conceptual model, architecture skeleton, authentication and configuration.

> Class names are preliminary and will be updated as the detailed design (DDD) progresses.

## Tech stack

| Part           | Technology                                                 |
| -------------- | ---------------------------------------------------------- |
| Front-end      | React.js (JavaScript), HTML, CSS                           |
| Map            | Leaflet (react-leaflet) with OpenStreetMap                 |
| Back-end       | C# with ASP.NET Core Web API (.NET)                        |
| Database       | MySQL                                                      |
| Data access    | Entity Framework Core (`Pomelo.EntityFrameworkCore.MySql`) |
| Authentication | JWT with role-based access control                         |
| Tools          | Visual Studio, VS Code, Git, GitHub                        |

## Architecture

Architectural style: **Layered**. Each layer calls only the layer directly below it.

```
Presentation  ->  Business  ->  Data
```

| Layer        | Responsibility                                                       | Technology                                 |
| ------------ | -------------------------------------------------------------------- | ------------------------------------------ |
| Presentation | User interface and API endpoints that receive requests               | React (UI), ASP.NET Core Controllers       |
| Business     | Rules, workflows and validation (case lifecycle, volunteer matching) | C# services                                |
| Data         | Database access and persistence                                      | Repositories, Entity Framework Core, MySQL |

Each module is written by its owner in all three layers.

### Planned design patterns

- **Observer**: when a case is opened, matching volunteers are notified.
- **Strategy**: interchangeable rules for matching volunteers to a case (by skill, distance, availability).

## Folder structure

```
/docs                      Conceptual model, SAD, DDD
/backend
  /Presentation
    /Cases
    /Volunteers
  /Business
    /Cases
    /Volunteers
  /Data
    /Cases
    /Volunteers
/frontend
  /src
    /modules
      /cases
      /volunteers
    /shared
```

## Main features

**Public website**

- Emergency instructions: what to do when someone is missing
- Missing-person report form
- Volunteer application
- Contact the association

**Private dashboard**

- Case management: report, verification, status, assigned team, operation log
- Interactive map with incidents and search areas
- Volunteer profiles with skills (mountaineering, diving, skiing, motorcycle, drones, medical aid), certifications and availability
- Mobilization: invite matching volunteers, who accept or decline
- Reports and statistics (later stage)

## User roles

| Role              | Access                                                                        |
| ----------------- | ----------------------------------------------------------------------------- |
| Visitor / citizen | Read instructions, report a missing person, apply as volunteer                |
| Volunteer         | Manage own profile, receive and answer invitations, see assigned missions     |
| Coordinator       | Verify reports, manage cases, draw search areas, invite and assign volunteers |
| Administrator     | Manage users, roles and settings                                              |

## Security and privacy

- Role-based access with least privilege
- Missing-person reports are verified before anything becomes public
- Volunteer location is shared only after accepting a mission, only while it is active
- Hashed passwords, HTTPS, rate limiting on the public report form
- No secrets in the repository (see Getting started)

## Order of work

1. Conceptual model (UML class diagram + description)
2. Software Architecture Document (SAD)
3. Detailed Design Document (DDD)
4. Code based on those models

Documents are kept in the `docs/` folder.

## Getting started

**Requirements:** .NET SDK, Node.js, MySQL, Git.

1. Clone the repository:
   ```
   git clone <repository-url>
   ```
2. Create a MySQL database.
3. Copy `backend/appsettings.Example.json` to `backend/appsettings.Development.json` and enter your database connection details. This file is not committed.
4. Run the back-end:
   ```
   cd backend
   dotnet run
   ```
5. Run the front-end:
   ```
   cd frontend
   npm install
   npm start
   ```

## Git rules

- The repository is public.
- Each member commits regularly with their own account throughout the project.
- Each member commits to their own module.
- Secrets (`.env`, `appsettings.Development.json`) are never committed.
  Testimi i konfigurimit te Git nga Eliza.
