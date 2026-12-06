using Entities.Seminars;

namespace Services.Seminars;

public interface IRtsSeminarService
{
    IReadOnlyList<SeminarEvent> GetPublicSeminars();
    SeminarEvent? GetPublicSeminar(string slug);
    IReadOnlyList<SeminarEvent> GetSeminarsForManagement();
    SeminarEvent? GetSeminarForManagement(int id);
    Task SaveSeminarAsync(SeminarEvent seminarEvent, IReadOnlyCollection<int> speakerIds);
    Task DeleteSeminarAsync(int id);

    IReadOnlyList<SeminarSpeaker> GetSpeakers(bool activeOnly = false);
    SeminarSpeaker? GetSpeaker(int id);
    void SaveSpeaker(SeminarSpeaker speaker);
    void DeactivateSpeaker(int id);

    bool CanRegister(SeminarEvent seminarEvent, DateTime? nowUtc = null);
    Task<string> RegisterAsync(int seminarEventId, SeminarRegistration registration, CancellationToken cancellationToken = default);
    IReadOnlyList<SeminarRegistration> GetRegistrations(int? seminarEventId = null, SeminarRegistrationStatus? status = null);
    IReadOnlyList<SeminarRegistration> GetRegistrationsPage(int? seminarEventId, SeminarRegistrationStatus? status, int page, int pageSize);
    int CountRegistrations(int? seminarEventId = null, SeminarRegistrationStatus? status = null);
    Task ChangeRegistrationStatusAsync(int registrationId, SeminarRegistrationStatus status, CancellationToken cancellationToken = default);
}
