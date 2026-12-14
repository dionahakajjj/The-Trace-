classDiagram
direction TB

    class User {
        +String email
        +String fullName
        +String phone
        +Role role
        +AccountStatus status
    }
    class Volunteer {
        +String region
        +Double baseLatitude
        +Double baseLongitude
        +Availability availability
        +ApplicationStatus applicationStatus
    }
    class Skill {
        +String name
        +String category
        +Boolean requiresCertification
    }
    class Certification {
        +String title
        +String issuer
        +Date expiresOn
    }
    class MissingPerson {
        +String fullName
        +Integer age
        +String description
        +DateTime lastSeenAt
        +Double lastSeenLatitude
        +Double lastSeenLongitude
    }
    class Case {
        +String code
        +CaseStatus status
        +Priority priority
        +String reporterName
        +String reporterPhone
        +Boolean isPublished
    }
    class SearchArea {
        +String name
        +Double centerLatitude
        +Double centerLongitude
        +Integer radiusMeters
        +AreaStatus status
    }
    class OperationLogEntry {
        +DateTime timestamp
        +String message
    }
    class Invitation {
        +InvitationStatus status
        +Double matchScore
        +DateTime sentAt
        +DateTime expiresAt
    }
    class Assignment {
        +DateTime startedAt
        +DateTime endedAt
        +Boolean shareLocation
    }

    User <|-- Volunteer : trashëgimi
    Case "1" *-- "1" MissingPerson : ka
    Case "1" o-- "0..*" SearchArea : përmban
    Case "1" *-- "0..*" OperationLogEntry : regjistron
    User "1" -- "0..*" OperationLogEntry : shkruan
    Case "0..*" -- "0..*" Skill : kërkon
    Volunteer "0..*" -- "0..*" Skill : zotëron
    Volunteer "1" *-- "0..*" Certification : posedon
    Case "1" -- "0..*" Invitation : gjeneron
    Volunteer "1" -- "0..*" Invitation : pranon
    Invitation "1" -- "0..1" Assignment : bëhet

    note for Case "Moduli A (Diona Hakaj): Case, MissingPerson, SearchArea, OperationLogEntry"
    note for Invitation "Moduli B (Eliza Halili): Volunteer, Certification, Invitation, Assignment"
    note for User "E përbashkët: User, Skill"

07-state-case.mmd
stateDiagram-v2
[*] --> Reported : raportim publik
Reported --> Verified : koordinatori verifikon
Reported --> Rejected : raport i rremë ose i pamjaftueshëm
Verified --> Active : aktivizim (ngjarja CaseActivated)
Active --> Suspended : pezullim
Suspended --> Active : rifillim
Active --> Closed : mbyllje
Suspended --> Closed : mbyllje
Verified --> Closed : mbyllje pa aktivizim
Rejected --> [*]
Closed --> [*]

08-state-area.mmd
stateDiagram-v2
[*] --> Planned : zona krijohet
Planned --> InProgress : ekipi nis kërkimin
InProgress --> Searched : zona u kërkua
InProgress --> Planned : rishpërndarje
Searched --> [*]

12-ddd-cases.mmd
classDiagram
direction TB

    class ICaseOperationsFacade {
        <<interface>>
        +ReportAsync(request) CaseSummaryDto
        +VerifyAsync(caseId, actor) CaseSummaryDto
        +RejectAsync(caseId, reason, actor) CaseSummaryDto
        +ActivateAsync(caseId, actor) CaseSummaryDto
        +SuspendAsync(caseId, reason, actor) CaseSummaryDto
        +CloseAsync(caseId, note, actor) CaseSummaryDto
        +PublishAsync(caseId, summary, actor) PublicCaseDto
        +ListAsync(status, actor) CaseSummaryDto[]
        +GetDetailAsync(caseId, actor) CaseDetailDto
        +AddAreaAsync(caseId, request, actor) SearchAreaDto
        +SetAreaStatusAsync(areaId, status, actor) SearchAreaDto
        +AddNoteAsync(caseId, message, actor) LogEntryDto
        +ListPublicAsync() PublicCaseDto[]
    }
    class CaseOperationsFacade {
        <<Facade>>
    }
    class CaseIntakeService {
        +ReportAsync(request)
        +VerifyAsync(caseId, actor)
        +RejectAsync(caseId, reason, actor)
    }
    class CaseLifecycleService {
        +ActivateAsync(caseId, actor)
        +SuspendAsync(caseId, reason, actor)
        +CloseAsync(caseId, note, actor)
    }
    class SearchAreaService {
        +AddAsync(caseId, request, actor)
        +SetStatusAsync(areaId, status, actor)
    }
    class OperationLogService {
        +AddNoteAsync(caseId, message, actor)
        +WriteSystemAsync(caseId, kind, message)
    }
    class CasePublicationService {
        +PublishAsync(caseId, summary, actor)
        +ListPublicAsync()
    }
    class CaseStateMachine {
        <<static>>
        +CanTransition(from, to) bool
        +EnsureTransition(from, to)
    }
    class SearchAreaStateMachine {
        <<static>>
        +CanTransition(from, to) bool
        +EnsureTransition(from, to)
    }
    class ICaseQueryService {
        <<interface>>
        +GetCaseInfoAsync(caseId) CaseInfoDto
        +GetMissionDetailsAsync(caseId, actor) CaseMissionDto
    }
    class CaseQueryService
    class ICaseEventPublisher {
        <<interface>>
        +Subscribe(observer)
        +Unsubscribe(observer)
        +PublishAsync(caseEvent)
    }
    class CaseEventPublisher {
        <<Observer subjekt>>
    }
    class ICaseEventObserver {
        <<interface>>
        +OnCaseEventAsync(caseEvent)
    }
    class ICaseRepository {
        <<interface>>
    }
    class RescueCase
    class MissingPerson
    class SearchArea
    class OperationLogEntry

    ICaseOperationsFacade <|.. CaseOperationsFacade
    CaseOperationsFacade --> CaseIntakeService
    CaseOperationsFacade --> CaseLifecycleService
    CaseOperationsFacade --> SearchAreaService
    CaseOperationsFacade --> OperationLogService
    CaseOperationsFacade --> CasePublicationService
    CaseLifecycleService ..> CaseStateMachine
    CaseIntakeService ..> CaseStateMachine
    SearchAreaService ..> SearchAreaStateMachine
    CaseLifecycleService --> ICaseEventPublisher
    CaseIntakeService --> ICaseEventPublisher
    ICaseEventPublisher <|.. CaseEventPublisher
    CaseEventPublisher o-- ICaseEventObserver
    ICaseQueryService <|.. CaseQueryService
    CaseIntakeService --> ICaseRepository
    CaseLifecycleService --> ICaseRepository
    SearchAreaService --> ICaseRepository
    CaseQueryService --> ICaseRepository
    ICaseRepository ..> RescueCase
    RescueCase *-- MissingPerson
    RescueCase o-- SearchArea
    RescueCase *-- OperationLogEntry
