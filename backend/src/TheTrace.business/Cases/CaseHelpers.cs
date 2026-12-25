using TheTrace.Business.Shared;
using TheTrace.Data.Cases;

namespace TheTrace.Business.Cases;

// ============================================================================
// Moduli A · ndihmës të pastër: kodi i rastit, privatësia, validimi, mapimi
// ============================================================================

public static class CaseCodeGenerator
{
    public static string Prefix(int year) => $"TR-{year}-";

    public static string Format(int year, int sequence)
    {
        if (sequence < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(sequence), "Numri rendor duhet të jetë të paktën 1.");
        }
        return $"{Prefix(year)}{sequence:D4}";
    }
}

public static class Privacy
{
    /// <summary>Rrumbullakos koordinatën në 2 shifra dhjetore (rreth 1 km), që të mos zbulohet vendi i saktë.</summary>
    public static double Approximate(double coordinate) => Math.Round(coordinate, 2);
}

public static class ReportValidator
{
    /// <summary>Kushtet paraprake të ReportAsync. Hedh InvalidInputException nëse shkelet ndonjëra.</summary>
    public static void Validate(ReportMissingPersonRequest request, DateTime now)
    {
        if (request == null)
        {
            throw new InvalidInputException("Kërkesa nuk mund të jetë bosh.");
        }

        Guard.Required(request.PersonFullName, "emri i personit", 150);
        Guard.Required(request.LastSeenPlace, "vendi i fundit", 200);
        Guard.Required(request.ReporterName, "emri i raportuesit", 150);
        Guard.Phone(request.ReporterPhone, "telefoni i raportuesit");
        Guard.Optional(request.Description, "përshkrimi", 2000);
        Guard.Optional(request.PersonGender, "gjinia", 20);
        Guard.Optional(request.ReporterRelation, "lidhja me personin", 100);
        Guard.Latitude(request.LastSeenLatitude);
        Guard.Longitude(request.LastSeenLongitude);

        if (request.PersonAge.HasValue && (request.PersonAge.Value < 0 || request.PersonAge.Value > 120))
        {
            throw new InvalidInputException("Mosha duhet të jetë nga 0 deri në 120.");
        }
        if (request.LastSeenAt > now.AddMinutes(5))
        {
            throw new InvalidInputException("Koha e fundit kur është parë nuk mund të jetë në të ardhmen.");
        }
        if (request.RequiredSkillIds != null && request.RequiredSkillIds.Count > 20)
        {
            throw new InvalidInputException("Shumë aftësi të zgjedhura.");
        }
    }
}

internal static class CaseMapper
{
    public static CaseSummaryDto ToSummary(RescueCase c) =>
        new CaseSummaryDto(c.Id, c.Code, c.Status.ToString(), c.Priority.ToString(),
            c.MissingPerson.FullName, c.MissingPerson.Age, c.MissingPerson.LastSeenPlace,
            c.CreatedAt, c.IsPublished);

    public static PersonDto ToPerson(MissingPerson m) =>
        new PersonDto(m.FullName, m.Age, m.Gender, m.Description, m.LastSeenAt, m.LastSeenPlace,
            m.LastSeenLatitude, m.LastSeenLongitude);

    public static SearchAreaDto ToArea(SearchArea a) =>
        new SearchAreaDto(a.Id, a.Name, a.CenterLatitude, a.CenterLongitude, a.RadiusMeters, a.Status.ToString(), a.Notes);

    public static LogEntryDto ToLog(OperationLogEntry l) =>
        new LogEntryDto(l.Id, l.Timestamp, l.AuthorName, l.Kind.ToString(), l.Message);

    public static CaseDetailDto ToDetail(RescueCase c, IReadOnlyList<SkillDto> skills) =>
        new CaseDetailDto(
            c.Id, c.Code, c.Status.ToString(), c.Priority.ToString(),
            c.ReporterName, c.ReporterPhone, c.ReporterRelation,
            c.IsPublished, c.PublicSummary,
            c.CreatedAt, c.VerifiedAt, c.OpenedAt, c.ClosedAt, c.ClosureNote, c.RejectionReason,
            ToPerson(c.MissingPerson),
            skills,
            c.SearchAreas.OrderBy(a => a.Id).Select(ToArea).ToList(),
            c.LogEntries.OrderBy(l => l.Timestamp).ThenBy(l => l.Id).Select(ToLog).ToList());
}