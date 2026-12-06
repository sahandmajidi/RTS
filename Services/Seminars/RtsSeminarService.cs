using System.Text;
using System.Text.RegularExpressions;
using Entities.Content;
using Entities.Seminars;
using Microsoft.EntityFrameworkCore;
using Services.Common;

namespace Services.Seminars;

public sealed class RtsSeminarService(IDb db) : IRtsSeminarService
{
    private static readonly Regex PhoneCharacters = new("^[+0-9۰-۹٠-٩()\\s-]{7,30}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public IReadOnlyList<SeminarEvent> GetPublicSeminars() => db.Query<SeminarEvent>().AsNoTracking()
        .Include(item => item.PosterMedia)
        .Include(item => item.Speakers).ThenInclude(link => link.SeminarSpeaker).ThenInclude(speaker => speaker!.PhotoMedia)
        .Where(item => item.Status == SeminarEventStatus.Published || item.Status == SeminarEventStatus.Completed)
        .OrderBy(item => item.StartsAtUtc < DateTime.UtcNow)
        .ThenBy(item => item.StartsAtUtc)
        .ToList();

    public SeminarEvent? GetPublicSeminar(string slug) => db.Query<SeminarEvent>().AsNoTracking()
        .Include(item => item.PosterMedia)
        .Include(item => item.Speakers).ThenInclude(link => link.SeminarSpeaker).ThenInclude(speaker => speaker!.PhotoMedia)
        .SingleOrDefault(item => item.Slug == slug && (item.Status == SeminarEventStatus.Published || item.Status == SeminarEventStatus.Completed));

    public IReadOnlyList<SeminarEvent> GetSeminarsForManagement() => db.Query<SeminarEvent>()
        .Include(item => item.PosterMedia)
        .Include(item => item.Speakers).ThenInclude(link => link.SeminarSpeaker)
        .OrderByDescending(item => item.UpdatedAtUtc)
        .ToList();

    public SeminarEvent? GetSeminarForManagement(int id) => db.Query<SeminarEvent>()
        .Include(item => item.PosterMedia)
        .Include(item => item.Speakers)
        .SingleOrDefault(item => item.Id == id);

    public async Task SaveSeminarAsync(SeminarEvent seminarEvent, IReadOnlyCollection<int> speakerIds)
    {
        seminarEvent.Slug = NormalizeSlug(seminarEvent.Slug);
        if (db.Query<SeminarEvent>().Any(item => item.Id != seminarEvent.Id && item.Slug == seminarEvent.Slug))
            throw new InvalidOperationException("این نشانی برای رویداد دیگری ثبت شده است.");
        if (seminarEvent.EndsAtUtc <= seminarEvent.StartsAtUtc)
            throw new InvalidOperationException("زمان پایان باید پس از زمان شروع باشد.");
        if (seminarEvent.Capacity is < 1 or > 20000)
            throw new InvalidOperationException("ظرفیت باید بین ۱ تا ۲۰٬۰۰۰ نفر باشد.");
        if (seminarEvent.RegistrationOpensAtUtc is not null && seminarEvent.RegistrationClosesAtUtc is not null &&
            seminarEvent.RegistrationClosesAtUtc < seminarEvent.RegistrationOpensAtUtc)
            throw new InvalidOperationException("مهلت پایان ثبت‌نام باید پس از زمان شروع ثبت‌نام باشد.");
        if (seminarEvent.RegistrationOpensAtUtc >= seminarEvent.StartsAtUtc ||
            seminarEvent.RegistrationClosesAtUtc > seminarEvent.StartsAtUtc)
            throw new InvalidOperationException("مهلت ثبت‌نام باید پیش از شروع رویداد باشد.");
        if (!Enum.IsDefined(seminarEvent.Status))
            throw new InvalidOperationException("وضعیت رویداد معتبر نیست.");
        if (seminarEvent.PosterMediaId is not null && !db.Query<MediaAsset>().Any(item => item.Id == seminarEvent.PosterMediaId))
            throw new InvalidOperationException("پوستر انتخاب‌شده پیدا نشد.");

        var uniqueSpeakerIds = speakerIds.Distinct().ToArray();
        if (uniqueSpeakerIds.Length > 0 && db.Query<SeminarSpeaker>().Count(item => item.IsActive && uniqueSpeakerIds.Contains(item.Id)) != uniqueSpeakerIds.Length)
            throw new InvalidOperationException("یکی از سخنران‌های انتخاب‌شده فعال نیست.");

        await using var transaction = await db.BeginTransactionAsync();
        try
        {
            var stored = seminarEvent.Id > 0
                ? db.Set<SeminarEvent>().Include(item => item.Speakers).SingleOrDefault(item => item.Id == seminarEvent.Id)
                : null;
            if (seminarEvent.Id > 0 && stored is null)
                throw new InvalidOperationException("رویداد پیدا نشد.");

            if (seminarEvent.Status != SeminarEventStatus.Cancelled && seminarEvent.Capacity < (stored?.ReservedSeats ?? 0))
                throw new InvalidOperationException("ظرفیت نمی‌تواند از تعداد ثبت‌نام‌های رزروشده کمتر باشد.");

            var wasPublished = stored?.PublishedAtUtc is not null;
            var wasCancelled = stored?.Status == SeminarEventStatus.Cancelled;
            var target = stored ?? db.Set<SeminarEvent>().Add(new SeminarEvent()).Entity;
            target.PosterMediaId = seminarEvent.PosterMediaId;
            target.Title = seminarEvent.Title.Trim();
            target.Slug = seminarEvent.Slug;
            target.Summary = seminarEvent.Summary.Trim();
            target.Description = seminarEvent.Description.Trim();
            target.Venue = seminarEvent.Venue.Trim();
            target.City = seminarEvent.City.Trim();
            target.StartsAtUtc = DateTime.SpecifyKind(seminarEvent.StartsAtUtc, DateTimeKind.Utc);
            target.EndsAtUtc = DateTime.SpecifyKind(seminarEvent.EndsAtUtc, DateTimeKind.Utc);
            target.RegistrationOpensAtUtc = seminarEvent.RegistrationOpensAtUtc is null
                ? null : DateTime.SpecifyKind(seminarEvent.RegistrationOpensAtUtc.Value, DateTimeKind.Utc);
            target.RegistrationClosesAtUtc = seminarEvent.RegistrationClosesAtUtc is null
                ? null : DateTime.SpecifyKind(seminarEvent.RegistrationClosesAtUtc.Value, DateTimeKind.Utc);
            target.Capacity = seminarEvent.Capacity;
            target.Status = seminarEvent.Status;
            if (target.Status == SeminarEventStatus.Cancelled)
                target.ReservedSeats = 0;
            target.SeoTitle = seminarEvent.SeoTitle.Trim();
            target.SeoDescription = seminarEvent.SeoDescription.Trim();
            target.UpdatedAtUtc = DateTime.UtcNow;
            target.PublishedAtUtc = target.Status is SeminarEventStatus.Published or SeminarEventStatus.Completed
                ? wasPublished ? stored!.PublishedAtUtc ?? DateTime.UtcNow : DateTime.UtcNow
                : null;

            if (stored is not null && stored.Speakers.Count > 0)
                db.Set<SeminarEventSpeaker>().RemoveRange(stored.Speakers);

            await db.SaveAsync();
            if (!wasCancelled && target.Status == SeminarEventStatus.Cancelled)
            {
                var statusChangedAtUtc = DateTime.UtcNow;
                await db.Query<SeminarRegistration>()
                    .Where(item => item.SeminarEventId == target.Id && item.Status != SeminarRegistrationStatus.Cancelled)
                    .ExecuteUpdateAsync(update => update
                        .SetProperty(item => item.Status, SeminarRegistrationStatus.Cancelled)
                        .SetProperty(item => item.StatusChangedAtUtc, statusChangedAtUtc)
                        .SetProperty(item => item.UpdatedAtUtc, statusChangedAtUtc));
            }
            foreach (var (speakerId, index) in uniqueSpeakerIds.Select((id, index) => (id, index)))
            {
                db.Set<SeminarEventSpeaker>().Add(new SeminarEventSpeaker
                {
                    SeminarEventId = target.Id,
                    SeminarSpeakerId = speakerId,
                    SortOrder = index + 1
                });
            }
            await db.SaveAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteSeminarAsync(int id)
    {
        var seminarEvent = db.Set<SeminarEvent>().SingleOrDefault(item => item.Id == id)
            ?? throw new InvalidOperationException("رویداد پیدا نشد.");
        if (db.Query<SeminarRegistration>().Any(item => item.SeminarEventId == id))
            throw new InvalidOperationException("رویدادی که ثبت‌نام دارد حذف نمی‌شود؛ وضعیت آن را لغوشده کنید.");
        db.Set<SeminarEvent>().Remove(seminarEvent);
        await db.SaveAsync();
    }

    public IReadOnlyList<SeminarSpeaker> GetSpeakers(bool activeOnly = false)
    {
        IQueryable<SeminarSpeaker> query = db.Query<SeminarSpeaker>().AsNoTracking().Include(item => item.PhotoMedia);
        if (activeOnly)
            query = query.Where(item => item.IsActive);
        return query.OrderBy(item => item.Name).ToList();
    }

    public SeminarSpeaker? GetSpeaker(int id) => db.Query<SeminarSpeaker>()
        .Include(item => item.PhotoMedia)
        .SingleOrDefault(item => item.Id == id);

    public void SaveSpeaker(SeminarSpeaker speaker)
    {
        if (speaker.PhotoMediaId is not null && !db.Query<MediaAsset>().Any(item => item.Id == speaker.PhotoMediaId))
            throw new InvalidOperationException("تصویر انتخاب‌شده پیدا نشد.");
        var stored = speaker.Id > 0 ? db.Set<SeminarSpeaker>().SingleOrDefault(item => item.Id == speaker.Id) : null;
        if (speaker.Id > 0 && stored is null)
            throw new InvalidOperationException("سخنران پیدا نشد.");
        var target = stored ?? db.Set<SeminarSpeaker>().Add(new SeminarSpeaker()).Entity;
        target.Name = speaker.Name.Trim();
        target.JobTitle = speaker.JobTitle.Trim();
        target.Bio = speaker.Bio.Trim();
        target.PhotoMediaId = speaker.PhotoMediaId;
        target.IsActive = speaker.IsActive;
        db.Save();
    }

    public void DeactivateSpeaker(int id)
    {
        var speaker = db.Set<SeminarSpeaker>().SingleOrDefault(item => item.Id == id)
            ?? throw new InvalidOperationException("سخنران پیدا نشد.");
        speaker.IsActive = false;
        db.Save();
    }

    public bool CanRegister(SeminarEvent seminarEvent, DateTime? nowUtc = null)
    {
        var now = nowUtc ?? DateTime.UtcNow;
        return seminarEvent.Status == SeminarEventStatus.Published &&
               seminarEvent.StartsAtUtc > now &&
               (seminarEvent.RegistrationOpensAtUtc is null || seminarEvent.RegistrationOpensAtUtc <= now) &&
               (seminarEvent.RegistrationClosesAtUtc ?? seminarEvent.StartsAtUtc) > now &&
               seminarEvent.ReservedSeats < seminarEvent.Capacity;
    }

    public async Task<string> RegisterAsync(int seminarEventId, SeminarRegistration registration, CancellationToken cancellationToken = default)
    {
        var normalizedPhone = NormalizePhone(registration.Phone);
        await using var transaction = await db.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            var seminarEvent = db.Query<SeminarEvent>().AsNoTracking().SingleOrDefault(item => item.Id == seminarEventId);
            if (seminarEvent is null || !CanRegister(seminarEvent, now))
                throw new InvalidOperationException("ثبت‌نام این رویداد در حال حاضر باز نیست یا ظرفیت آن تکمیل شده است.");

            var seatsUpdated = await db.Query<SeminarEvent>()
                .Where(item => item.Id == seminarEventId && item.Status == SeminarEventStatus.Published &&
                               item.StartsAtUtc > now && item.ReservedSeats < item.Capacity &&
                               (item.RegistrationOpensAtUtc == null || item.RegistrationOpensAtUtc <= now) &&
                               (item.RegistrationClosesAtUtc == null || item.RegistrationClosesAtUtc > now))
                .ExecuteUpdateAsync(update => update.SetProperty(item => item.ReservedSeats, item => item.ReservedSeats + 1), cancellationToken);
            if (seatsUpdated == 0)
                throw new InvalidOperationException("ظرفیت رویداد هم‌اکنون تکمیل شده است.");

            // The conditional event update takes a row lock until commit, serializing duplicate
            // phone checks for this event and preventing two concurrent requests from reserving twice.
            var existing = db.Set<SeminarRegistration>().SingleOrDefault(item =>
                item.SeminarEventId == seminarEventId && item.NormalizedPhone == normalizedPhone);
            if (existing is not null && existing.Status != SeminarRegistrationStatus.Cancelled)
                throw new InvalidOperationException("با این شماره قبلاً برای این رویداد ثبت‌نام انجام شده است.");

            if (existing is null)
            {
                existing = new SeminarRegistration { SeminarEventId = seminarEventId, NormalizedPhone = normalizedPhone };
                db.Set<SeminarRegistration>().Add(existing);
            }
            existing.TrackingCode = "SEM-" + Guid.NewGuid().ToString("N")[..16].ToUpperInvariant();
            existing.ContactName = registration.ContactName.Trim();
            existing.Phone = NormalizePhoneDigits(registration.Phone);
            existing.City = registration.City.Trim();
            existing.Company = registration.Company.Trim();
            existing.JobTitle = registration.JobTitle.Trim();
            existing.Notes = registration.Notes.Trim();
            existing.Status = SeminarRegistrationStatus.Pending;
            existing.CreatedAtUtc = now;
            existing.UpdatedAtUtc = now;
            existing.StatusChangedAtUtc = null;
            await db.SaveAsync();
            await transaction.CommitAsync();
            return existing.TrackingCode;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public IReadOnlyList<SeminarRegistration> GetRegistrations(int? seminarEventId = null, SeminarRegistrationStatus? status = null)
    {
        var query = BuildRegistrationsQuery(seminarEventId, status).Include(item => item.SeminarEvent);
        return query.OrderByDescending(item => item.CreatedAtUtc)
            .ThenByDescending(item => item.Id)
            .ToList();
    }

    public IReadOnlyList<SeminarRegistration> GetRegistrationsPage(
        int? seminarEventId,
        SeminarRegistrationStatus? status,
        int page,
        int pageSize)
    {
        var safePageSize = Math.Clamp(pageSize, 1, 100);
        var safePage = Math.Clamp(page, 1, int.MaxValue / safePageSize);
        return BuildRegistrationsQuery(seminarEventId, status)
            .Include(item => item.SeminarEvent)
            .OrderByDescending(item => item.CreatedAtUtc)
            .ThenByDescending(item => item.Id)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToList();
    }

    public int CountRegistrations(int? seminarEventId = null, SeminarRegistrationStatus? status = null) =>
        BuildRegistrationsQuery(seminarEventId, status).Count();

    private IQueryable<SeminarRegistration> BuildRegistrationsQuery(
        int? seminarEventId,
        SeminarRegistrationStatus? status)
    {
        IQueryable<SeminarRegistration> query = db.Query<SeminarRegistration>().AsNoTracking();
        if (seminarEventId is not null)
            query = query.Where(item => item.SeminarEventId == seminarEventId.Value);
        if (status is not null)
            query = query.Where(item => item.Status == status.Value);
        return query;
    }

    public async Task ChangeRegistrationStatusAsync(int registrationId, SeminarRegistrationStatus status, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(status))
            throw new InvalidOperationException("وضعیت ثبت‌نام معتبر نیست.");

        await using var transaction = await db.BeginTransactionAsync();
        try
        {
            var registration = db.Query<SeminarRegistration>().AsNoTracking()
                .SingleOrDefault(item => item.Id == registrationId)
                ?? throw new InvalidOperationException("ثبت‌نام پیدا نشد.");
            if (registration.Status == status)
            {
                await transaction.CommitAsync();
                return;
            }

            if (registration.Status == SeminarRegistrationStatus.Attended && status == SeminarRegistrationStatus.Cancelled)
                throw new InvalidOperationException("ثبت حضور نهایی را نمی‌توان به لغو تبدیل کرد.");

            var wasReserved = registration.Status != SeminarRegistrationStatus.Cancelled;
            var willBeReserved = status != SeminarRegistrationStatus.Cancelled;
            if (!wasReserved && willBeReserved)
            {
                var seatsUpdated = await db.Query<SeminarEvent>()
                    .Where(item => item.Id == registration.SeminarEventId &&
                                   (item.Status == SeminarEventStatus.Published || item.Status == SeminarEventStatus.Completed) &&
                                   item.ReservedSeats < item.Capacity)
                    .ExecuteUpdateAsync(update => update.SetProperty(item => item.ReservedSeats, item => item.ReservedSeats + 1), cancellationToken);
                if (seatsUpdated == 0)
                    throw new InvalidOperationException("ظرفیت رویداد تکمیل است و ثبت‌نام لغوشده را نمی‌توان دوباره فعال کرد.");
            }

            var updated = await db.Query<SeminarRegistration>()
                .Where(item => item.Id == registrationId && item.Status == registration.Status)
                .ExecuteUpdateAsync(update => update
                    .SetProperty(item => item.Status, status)
                    .SetProperty(item => item.UpdatedAtUtc, DateTime.UtcNow)
                    .SetProperty(item => item.StatusChangedAtUtc, DateTime.UtcNow), cancellationToken);
            if (updated == 0)
                throw new InvalidOperationException("این ثبت‌نام هم‌زمان تغییر کرده است؛ صفحه را تازه کنید.");

            if (wasReserved && !willBeReserved)
            {
                var seatsUpdated = await db.Query<SeminarEvent>()
                    .Where(item => item.Id == registration.SeminarEventId && item.ReservedSeats > 0)
                    .ExecuteUpdateAsync(update => update.SetProperty(item => item.ReservedSeats, item => item.ReservedSeats - 1), cancellationToken);
                if (seatsUpdated == 0)
                    throw new InvalidOperationException("شمارنده ظرفیت با ثبت‌نام‌ها هم‌خوانی ندارد.");
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static string NormalizeSlug(string slug) => slug.Trim().ToLowerInvariant();

    private static string NormalizePhone(string phone)
    {
        if (!PhoneCharacters.IsMatch(phone.Trim()))
            throw new InvalidOperationException("شماره موبایل معتبر وارد کنید.");
        var normalized = NormalizePhoneDigits(phone);
        if (normalized.Length is < 7 or > 15)
            throw new InvalidOperationException("شماره موبایل باید بین ۷ تا ۱۵ رقم باشد.");
        return normalized;
    }

    private static string NormalizePhoneDigits(string phone)
    {
        var digits = new StringBuilder(phone.Length);
        foreach (var character in phone)
        {
            var value = char.GetNumericValue(character);
            if (value is >= 0 and <= 9 && value == Math.Truncate(value))
                digits.Append((char)('0' + (int)value));
        }
        return digits.ToString();
    }
}
