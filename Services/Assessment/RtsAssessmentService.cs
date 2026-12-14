using System.Security.Cryptography;
using Entities.Assessment;
using Services.Common;

namespace Services.Assessment;

public sealed class RtsAssessmentService(IDb db) : IRtsAssessmentService
{
    public AssessmentTemplate? GetPublishedTemplate() => db.Query<AssessmentTemplate>()
        .SingleOrDefault(item => item.IsPublished);

    public AssessmentQuestionnaire? GetPublishedQuestionnaire()
    {
        var template = GetPublishedTemplate();
        if (template is null)
            return null;

        var sections = db.Query<AssessmentSection>()
            .Where(item => item.AssessmentTemplateId == template.Id && item.IsActive)
            .OrderBy(item => item.SortOrder)
            .ThenBy(item => item.Id)
            .ToList();
        var sectionIds = sections.Select(item => item.Id).ToArray();
        var questions = db.Query<AssessmentQuestion>()
            .Where(item => sectionIds.Contains(item.AssessmentSectionId) && item.IsActive)
            .OrderBy(item => item.SortOrder)
            .ThenBy(item => item.Id)
            .ToList();
        var questionIds = questions.Select(item => item.Id).ToArray();
        var options = db.Query<AssessmentOption>()
            .Where(item => questionIds.Contains(item.AssessmentQuestionId) && item.IsActive)
            .OrderBy(item => item.SortOrder)
            .ThenBy(item => item.Id)
            .ToList();

        var optionsByQuestion = options.GroupBy(item => item.AssessmentQuestionId)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<AssessmentOption>)group.ToList());
        var questionsBySection = questions.GroupBy(item => item.AssessmentSectionId)
            .ToDictionary(group => group.Key, group => group.ToList());

        return new AssessmentQuestionnaire
        {
            Template = template,
            Sections = sections.Select(section => new AssessmentQuestionnaireSection
            {
                Section = section,
                Questions = questionsBySection.GetValueOrDefault(section.Id, [])
                    .Select(question => new AssessmentQuestionnaireQuestion
                    {
                        Question = question,
                        Options = optionsByQuestion.GetValueOrDefault(question.Id, [])
                    })
                    .ToList()
            }).Where(section => section.Questions.Count > 0).ToList()
        };
    }

    public AssessmentPublicResult? GetPublicResult(string trackingCode)
    {
        var submission = db.Query<AssessmentSubmission>()
            .SingleOrDefault(item => item.TrackingCode == trackingCode);
        if (submission is null)
            return null;

        var scores = db.Query<AssessmentScore>()
            .Where(item => item.AssessmentSubmissionId == submission.Id)
            .OrderBy(item => item.Id)
            .ToList();

        return ToPublicResult(submission, scores);
    }

    public AssessmentTemplate GetTemplateForManagement() => db.Query<AssessmentTemplate>()
        .OrderByDescending(item => item.IsPublished)
        .ThenByDescending(item => item.Id)
        .FirstOrDefault() ?? new AssessmentTemplate();

    public IReadOnlyList<AssessmentSection> GetSectionsForManagement()
    {
        var template = GetTemplateForManagement();
        return template.Id == 0
            ? []
            : db.Query<AssessmentSection>()
                .Where(item => item.AssessmentTemplateId == template.Id)
                .OrderBy(item => item.SortOrder)
                .ThenBy(item => item.Id)
                .ToList();
    }

    public AssessmentSection? GetSectionForManagement(int id) => db.Query<AssessmentSection>()
        .SingleOrDefault(item => item.Id == id);

    public AssessmentQuestion? GetQuestionForManagement(int id) => db.Query<AssessmentQuestion>()
        .SingleOrDefault(item => item.Id == id);

    public IReadOnlyList<AssessmentOption> GetQuestionOptionsForManagement(int questionId) => db.Query<AssessmentOption>()
        .Where(item => item.AssessmentQuestionId == questionId)
        .OrderBy(item => item.SortOrder)
        .ThenBy(item => item.Id)
        .ToList();

    public IReadOnlyList<AssessmentQuestionManagementRow> GetQuestionsForManagement()
    {
        var sections = GetSectionsForManagement();
        var sectionById = sections.ToDictionary(item => item.Id);
        if (sectionById.Count == 0)
            return [];

        var sectionIds = sectionById.Keys.ToArray();
        var questions = db.Query<AssessmentQuestion>()
            .Where(item => sectionIds.Contains(item.AssessmentSectionId))
            .OrderBy(item => item.AssessmentSectionId)
            .ThenBy(item => item.SortOrder)
            .ThenBy(item => item.Id)
            .ToList();
        var questionIds = questions.Select(item => item.Id).ToArray();
        var counts = db.Query<AssessmentOption>()
            .Where(item => questionIds.Contains(item.AssessmentQuestionId) && item.IsActive)
            .GroupBy(item => item.AssessmentQuestionId)
            .Select(group => new { QuestionId = group.Key, Count = group.Count() })
            .ToDictionary(item => item.QuestionId, item => item.Count);

        return questions.Select(question => new AssessmentQuestionManagementRow
        {
            Question = question,
            Section = sectionById[question.AssessmentSectionId],
            OptionCount = counts.GetValueOrDefault(question.Id)
        }).ToList();
    }

    public IReadOnlyList<AssessmentSubmissionSummary> GetRecentSubmissions(int take = 200)
    {
        var submissions = db.Query<AssessmentSubmission>()
            .OrderByDescending(item => item.SubmittedAtUtc)
            .Take(Math.Clamp(take, 1, 500))
            .ToList();
        var submissionIds = submissions.Select(item => item.Id).ToArray();
        var scores = db.Query<AssessmentScore>()
            .Where(item => submissionIds.Contains(item.AssessmentSubmissionId))
            .OrderBy(item => item.Id)
            .ToList()
            .GroupBy(item => item.AssessmentSubmissionId)
            .ToDictionary(group => group.Key, group => group.ToList());
        var answers = db.Query<AssessmentAnswer>()
            .Where(item => submissionIds.Contains(item.AssessmentSubmissionId))
            .OrderBy(item => item.AssessmentSubmissionId)
            .ThenBy(item => item.Id)
            .ToList()
            .GroupBy(item => item.AssessmentSubmissionId)
            .ToDictionary(group => group.Key, group => group.ToList());
        var leads = db.Query<Lead>()
            .Where(item => item.AssessmentSubmissionId != null && submissionIds.Contains(item.AssessmentSubmissionId.Value))
            .ToList()
            .ToDictionary(item => item.AssessmentSubmissionId!.Value);
        var leadIds = leads.Values.Select(item => item.Id).ToArray();
        var followUps = db.Query<LeadActivity>()
            .Where(item => leadIds.Contains(item.LeadId) && item.Type == LeadActivityType.FollowUpTask && !item.IsCompleted)
            .ToList()
            .GroupBy(item => item.LeadId)
            .ToDictionary(group => group.Key, group => group.OrderBy(item => item.DueAtUtc).First());

        return submissions.Select(submission =>
        {
            var submissionScores = scores.GetValueOrDefault(submission.Id) ?? [];
            var lead = leads.GetValueOrDefault(submission.Id);
            var followUp = lead is null ? null : followUps.GetValueOrDefault(lead.Id);
            return new AssessmentSubmissionSummary
            {
                Submission = submission,
                Lead = lead,
                Sections = submissionScores.Select(item => new AssessmentSectionResult
                {
                    Title = item.SectionTitleSnapshot,
                    ScoreAverage = item.ScoreAverage,
                    Percent = item.Percent
                }).ToList(),
                Answers = (answers.GetValueOrDefault(submission.Id) ?? []).Select(item => new AssessmentAnswerSummary
                {
                    SectionTitle = item.SectionTitleSnapshot,
                    QuestionTitle = item.QuestionTitleSnapshot,
                    OptionTitle = item.OptionTitleSnapshot,
                    Score = item.Score
                }).ToList(),
                NextActionDueUtc = followUp?.DueAtUtc,
                HasOpenFollowUp = followUp is not null
            };
        }).ToList();
    }

    public async Task<AssessmentSubmitOutcome> SubmitAsync(AssessmentSubmitRequest request)
    {
        var template = GetPublishedTemplate();
        if (template is null)
            return AssessmentSubmitOutcome.Failure("در حال حاضر ارزیابی فعالی برای ثبت وجود ندارد.");

        var sections = db.Query<AssessmentSection>()
            .Where(item => item.AssessmentTemplateId == template.Id && item.IsActive)
            .OrderBy(item => item.SortOrder)
            .ThenBy(item => item.Id)
            .ToList();
        var sectionIds = sections.Select(item => item.Id).ToArray();
        var questions = db.Query<AssessmentQuestion>()
            .Where(item => sectionIds.Contains(item.AssessmentSectionId) && item.IsActive)
            .OrderBy(item => item.SortOrder)
            .ThenBy(item => item.Id)
            .ToList();
        if (template.Code == "factory-diagnostic-30" && questions.Count != 30)
            return AssessmentSubmitOutcome.Failure("پرسشنامه باید شامل ۳۰ سؤال فعال باشد؛ لطفاً با مدیر سایت تماس بگیرید.");
        var answersByQuestion = request.Answers.GroupBy(item => item.QuestionId).ToList();
        if (answersByQuestion.Any(group => group.Count() != 1))
            return AssessmentSubmitOutcome.Failure("یک سؤال بیش از یک بار پاسخ داده شده است.");

        var answerInputByQuestion = answersByQuestion.ToDictionary(group => group.Key, group => group.Single());
        var activeQuestionIds = questions.Select(item => item.Id).ToHashSet();
        if (answerInputByQuestion.Keys.Any(id => !activeQuestionIds.Contains(id)))
            return AssessmentSubmitOutcome.Failure("پرسشنامه تغییر کرده است؛ صفحه را تازه‌سازی و دوباره ارسال کنید.");
        if (questions.Any(question => (question.IsRequired || template.Code == "factory-diagnostic-30") &&
                                      (!answerInputByQuestion.TryGetValue(question.Id, out var answer) || answer.OptionId is null)))
            return AssessmentSubmitOutcome.Failure("به همه سؤال‌های الزامی پاسخ دهید.");

        var selectedOptionIds = answerInputByQuestion.Values
            .Where(item => item.OptionId.HasValue)
            .Select(item => item.OptionId!.Value)
            .Distinct()
            .ToArray();
        var selectedOptions = db.Query<AssessmentOption>()
            .Where(item => selectedOptionIds.Contains(item.Id) && item.IsActive)
            .ToList()
            .ToDictionary(item => item.Id);
        var questionById = questions.ToDictionary(item => item.Id);
        var sectionById = sections.ToDictionary(item => item.Id);
        var scoredAnswers = new List<(AssessmentQuestion Question, AssessmentSection Section, AssessmentOption Option)>();

        foreach (var answer in answerInputByQuestion.Values.Where(item => item.OptionId.HasValue))
        {
            if (!selectedOptions.TryGetValue(answer.OptionId!.Value, out var option) ||
                !questionById.TryGetValue(answer.QuestionId, out var question) ||
                option.AssessmentQuestionId != question.Id ||
                (template.Code == "factory-diagnostic-30" && option.Score is not (1 or 3 or 5)) ||
                !sectionById.TryGetValue(question.AssessmentSectionId, out var section))
            {
                return AssessmentSubmitOutcome.Failure("یکی از پاسخ‌ها معتبر نیست؛ صفحه را تازه‌سازی و دوباره ارسال کنید.");
            }

            scoredAnswers.Add((question, section, option));
        }

        var sectionScores = scoredAnswers.GroupBy(item => item.Section.Id)
            .Select(group =>
            {
                var weightTotal = group.Sum(item => item.Question.Weight);
                var average = group.Sum(item => item.Option.Score * item.Question.Weight) / weightTotal;
                var section = sectionById[group.Key];
                return new AssessmentScore
                {
                    AssessmentSectionId = section.Id,
                    SectionTitleSnapshot = section.Title,
                    ScoreAverage = decimal.Round(average, 2, MidpointRounding.AwayFromZero),
                    Percent = decimal.Round((template.Code == "factory-diagnostic-30" ? (average - 1m) / 4m : average / 5m) * 100m, 2, MidpointRounding.AwayFromZero),
                    SectionWeight = section.Weight
                };
            })
            .ToList();

        if (sectionScores.Count == 0 || sectionScores.Sum(item => item.SectionWeight) <= 0)
            return AssessmentSubmitOutcome.Failure("برای محاسبه نتیجه، دست‌کم به یک سؤال پاسخ دهید.");

        var overallPercent = template.Code == "factory-diagnostic-30"
            ? (scoredAnswers.Sum(item => item.Option.Score) - 30m) / 1.2m
            : sectionScores.Sum(item => item.Percent * item.SectionWeight) / sectionScores.Sum(item => item.SectionWeight);
        overallPercent = decimal.Round(overallPercent, 2, MidpointRounding.AwayFromZero);
        var resultTitle = overallPercent < template.NeedsAttentionBelowPercent
            ? "نیازمند بررسی و اقدام"
            : overallPercent < template.ReadyToGrowAtPercent
                ? "فرصت‌های بهبود مشخص است"
                : "پایه مناسبی برای رشد دارید";
        var submission = new AssessmentSubmission
        {
            TrackingCode = CreateTrackingCode(),
            AssessmentTemplateId = template.Id,
            TemplateTitleSnapshot = template.Title,
            ContactName = request.ContactName.Trim(),
            Phone = request.Phone.Trim(),
            FactoryName = request.FactoryName.Trim(),
            City = request.City.Trim(),
            BusinessType = request.BusinessType.Trim(),
            MonthlyCapacity = request.MonthlyCapacity,
            YearsOperating = request.YearsOperating,
            OverallScore = decimal.Round(scoredAnswers.Sum(item => item.Option.Score * item.Question.Weight) / scoredAnswers.Sum(item => item.Question.Weight), 2, MidpointRounding.AwayFromZero),
            OverallPercent = overallPercent,
            ResultTitle = resultTitle,
            SubmittedAtUtc = DateTime.UtcNow
        };

        await using var transaction = await db.BeginTransactionAsync();
        db.Set<AssessmentSubmission>().Add(submission);
        await db.SaveAsync();

        db.Set<AssessmentAnswer>().AddRange(scoredAnswers.Select(item => new AssessmentAnswer
        {
            AssessmentSubmissionId = submission.Id,
            AssessmentQuestionId = item.Question.Id,
            AssessmentOptionId = item.Option.Id,
            QuestionTitleSnapshot = item.Question.Title,
            SectionTitleSnapshot = item.Section.Title,
            OptionTitleSnapshot = item.Option.Title,
            Score = item.Option.Score,
            QuestionWeight = item.Question.Weight
        }));
        db.Set<AssessmentScore>().AddRange(sectionScores.Select(item => new AssessmentScore
        {
            AssessmentSubmissionId = submission.Id,
            AssessmentSectionId = item.AssessmentSectionId,
            SectionTitleSnapshot = item.SectionTitleSnapshot,
            ScoreAverage = item.ScoreAverage,
            Percent = item.Percent,
            SectionWeight = item.SectionWeight
        }));

        var lead = new Lead
        {
            AssessmentSubmissionId = submission.Id,
            ContactName = submission.ContactName,
            Phone = submission.Phone,
            Company = submission.FactoryName,
            City = submission.City,
            RequestType = LeadRequestType.Assessment,
            Source = "factory-assessment",
            Status = LeadStatus.New,
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Set<Lead>().Add(lead);
        await db.SaveAsync();

        db.Set<LeadActivity>().Add(new LeadActivity
        {
            LeadId = lead.Id,
            Type = LeadActivityType.AssessmentReceived,
            Description = $"نتیجه ارزیابی {submission.TrackingCode} دریافت شد.",
            CreatedAtUtc = DateTime.UtcNow
        });
        db.Set<LeadActivity>().Add(new LeadActivity
        {
            LeadId = lead.Id,
            Type = LeadActivityType.FollowUpTask,
            Description = "بررسی نتیجه ارزیابی و تماس با متقاضی.",
            CreatedAtUtc = DateTime.UtcNow,
            DueAtUtc = DateTime.UtcNow.AddDays(1)
        });
        await db.SaveAsync();
        await transaction.CommitAsync();

        return AssessmentSubmitOutcome.Success(ToPublicResult(submission, sectionScores));
    }

    public void SaveTemplate(AssessmentTemplate template)
    {
        if (string.IsNullOrWhiteSpace(template.Title))
            throw new InvalidOperationException("عنوان قالب ارزیابی الزامی است.");
        if (template.NeedsAttentionBelowPercent is < 0 or > 100 ||
            template.ReadyToGrowAtPercent is < 0 or > 100 ||
            template.NeedsAttentionBelowPercent >= template.ReadyToGrowAtPercent)
            throw new InvalidOperationException("مرزهای نتیجه باید بین صفر تا ۱۰۰ و با ترتیب افزایشی باشند.");

        var stored = db.Set<AssessmentTemplate>().SingleOrDefault(item => item.Id == template.Id);
        if (stored is null)
            throw new InvalidOperationException("قالب ارزیابی پیدا نشد.");

        if (template.IsPublished)
            EnsurePublishedTemplateHasValidQuestions(stored.Id);

        stored.Title = template.Title.Trim();
        stored.Introduction = template.Introduction.Trim();
        stored.NeedsAttentionBelowPercent = template.NeedsAttentionBelowPercent;
        stored.ReadyToGrowAtPercent = template.ReadyToGrowAtPercent;
        stored.IsPublished = template.IsPublished;
        stored.UpdatedAtUtc = DateTime.UtcNow;
        db.Save();
    }

    public void SaveSection(AssessmentSection section)
    {
        var template = GetTemplateForManagement();
        if (template.Id == 0)
            throw new InvalidOperationException("قالب ارزیابی هنوز ساخته نشده است.");
        if (section.Weight <= 0)
            throw new InvalidOperationException("وزن محور باید بزرگ‌تر از صفر باشد.");
        if (string.IsNullOrWhiteSpace(section.Title))
            throw new InvalidOperationException("عنوان محور الزامی است.");

        var stored = section.Id > 0
            ? db.Set<AssessmentSection>().SingleOrDefault(item => item.Id == section.Id)
            : null;
        if (section.Id > 0 && stored is null)
            throw new InvalidOperationException("محور ارزیابی پیدا نشد.");
        if (stored is not null && stored.AssessmentTemplateId != template.Id)
            throw new InvalidOperationException("محور به قالب دیگری تعلق دارد.");

        if (stored is not null && stored.IsActive && !section.IsActive && template.IsPublished)
            EnsurePublishedTemplateHasValidQuestions(template.Id, excludedSectionId: stored.Id);

        var code = stored?.Code ?? section.Code.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(code) || db.Query<AssessmentSection>().Any(item =>
                item.AssessmentTemplateId == template.Id && item.Code == code && item.Id != section.Id))
            throw new InvalidOperationException("کد محور خالی یا تکراری است.");

        var target = stored ?? db.Set<AssessmentSection>().Add(new AssessmentSection()).Entity;
        target.AssessmentTemplateId = template.Id;
        target.Code = code;
        target.Title = section.Title.Trim();
        target.Description = section.Description.Trim();
        target.SortOrder = section.SortOrder;
        target.Weight = section.Weight;
        target.IsActive = section.IsActive;
        db.Save();
    }

    public void SaveQuestion(AssessmentQuestion question, IReadOnlyCollection<AssessmentOption> options)
    {
        if (string.IsNullOrWhiteSpace(question.Title))
            throw new InvalidOperationException("متن سؤال الزامی است.");
        if (question.Weight <= 0)
            throw new InvalidOperationException("وزن سؤال باید بزرگ‌تر از صفر باشد.");
        if (options.Count(item => item.IsActive) < 2)
            throw new InvalidOperationException("برای هر سؤال دست‌کم دو گزینه فعال لازم است.");
        if (options.Any(item => item.Score is < 1 or > 5 || string.IsNullOrWhiteSpace(item.Title)))
            throw new InvalidOperationException("متن گزینه و امتیاز بین ۱ تا ۵ الزامی است.");

        var section = db.Query<AssessmentSection>().SingleOrDefault(item => item.Id == question.AssessmentSectionId);
        if (section is null)
            throw new InvalidOperationException("محور انتخاب‌شده پیدا نشد.");
        var template = GetTemplateForManagement();
        if (section.AssessmentTemplateId != template.Id)
            throw new InvalidOperationException("سؤال باید به محوری از قالب فعال مدیریت متصل باشد.");

        var stored = question.Id > 0
            ? db.Set<AssessmentQuestion>().SingleOrDefault(item => item.Id == question.Id)
            : null;
        if (question.Id > 0 && stored is null)
            throw new InvalidOperationException("سؤال ارزیابی پیدا نشد.");
        if (stored is not null)
        {
            var oldSection = db.Query<AssessmentSection>().Single(item => item.Id == stored.AssessmentSectionId);
            if (oldSection.AssessmentTemplateId != section.AssessmentTemplateId)
                throw new InvalidOperationException("سؤال نمی‌تواند به قالب دیگری منتقل شود.");
        }

        List<AssessmentOption> oldOptions = stored is null
            ? []
            : db.Set<AssessmentOption>().Where(item => item.AssessmentQuestionId == stored.Id).ToList();
        var oldById = oldOptions.ToDictionary(item => item.Id);
        var submittedIds = options.Where(item => item.Id > 0).Select(item => item.Id).ToHashSet();
        if (submittedIds.Any(id => !oldById.ContainsKey(id)))
            throw new InvalidOperationException("یکی از گزینه‌ها متعلق به این سؤال نیست.");
        if (template.IsPublished && stored is { IsActive: true } && !question.IsActive)
            EnsurePublishedTemplateHasValidQuestions(template.Id, excludedQuestionId: stored.Id);

        var target = stored ?? db.Set<AssessmentQuestion>().Add(new AssessmentQuestion()).Entity;
        target.AssessmentSectionId = section.Id;
        target.Title = question.Title.Trim();
        target.Prompt = question.Prompt.Trim();
        target.SortOrder = question.SortOrder;
        target.Weight = question.Weight;
        target.IsRequired = question.IsRequired;
        target.IsActive = question.IsActive;
        db.Save();

        foreach (var oldOption in oldOptions.Where(item => !submittedIds.Contains(item.Id)))
            oldOption.IsActive = false;

        var sort = 0;
        foreach (var option in options)
        {
            var optionTarget = option.Id > 0 ? oldById[option.Id] : db.Set<AssessmentOption>().Add(new AssessmentOption()).Entity;
            optionTarget.AssessmentQuestionId = target.Id;
            optionTarget.Title = option.Title.Trim();
            optionTarget.Score = option.Score;
            optionTarget.SortOrder = sort++ * 10;
            optionTarget.IsActive = option.IsActive;
        }

        db.Save();
    }

    public void SetSectionEnabled(int id, bool enabled)
    {
        var section = db.Set<AssessmentSection>().SingleOrDefault(item => item.Id == id)
                      ?? throw new InvalidOperationException("محور ارزیابی پیدا نشد.");
        if (!enabled && section.IsActive && GetTemplateForManagement().IsPublished)
            EnsurePublishedTemplateHasValidQuestions(section.AssessmentTemplateId, excludedSectionId: section.Id);
        section.IsActive = enabled;
        db.Save();
    }

    public void SetQuestionEnabled(int id, bool enabled)
    {
        var question = db.Set<AssessmentQuestion>().SingleOrDefault(item => item.Id == id)
                       ?? throw new InvalidOperationException("سؤال ارزیابی پیدا نشد.");
        var section = db.Query<AssessmentSection>().Single(item => item.Id == question.AssessmentSectionId);
        if (!enabled && question.IsActive && GetTemplateForManagement().IsPublished)
            EnsurePublishedTemplateHasValidQuestions(section.AssessmentTemplateId, excludedQuestionId: question.Id);
        question.IsActive = enabled;
        db.Save();
    }

    public void UpdateLeadStatus(int leadId, LeadStatus status, string performedBy)
    {
        if (!Enum.IsDefined(status))
            throw new InvalidOperationException("وضعیت پیگیری معتبر نیست.");

        var lead = db.Set<Lead>().SingleOrDefault(item => item.Id == leadId)
                   ?? throw new InvalidOperationException("سرنخ پیدا نشد.");
        if (lead.Status == status)
            return;

        var previousStatus = lead.Status;
        lead.Status = status;
        db.Set<LeadActivity>().Add(new LeadActivity
        {
            LeadId = lead.Id,
            Type = LeadActivityType.StatusChanged,
            Description = $"وضعیت از {previousStatus} به {status} تغییر کرد.",
            PerformedBy = performedBy.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        });
        db.Save();
    }

    private static AssessmentPublicResult ToPublicResult(AssessmentSubmission submission, IReadOnlyList<AssessmentScore> scores) => new()
    {
        TrackingCode = submission.TrackingCode,
        TemplateTitle = submission.TemplateTitleSnapshot,
        ResultTitle = submission.ResultTitle,
        OverallScore = submission.OverallScore,
        OverallPercent = submission.OverallPercent,
        SubmittedAtUtc = submission.SubmittedAtUtc,
        Sections = scores.Select(item => new AssessmentSectionResult
        {
            Title = item.SectionTitleSnapshot,
            ScoreAverage = item.ScoreAverage,
            Percent = item.Percent
        }).ToList()
    };

    private static string CreateTrackingCode() => $"ARS-{Convert.ToHexString(RandomNumberGenerator.GetBytes(10))}";

    private void EnsurePublishedTemplateHasValidQuestions(int templateId, int? excludedSectionId = null, int? excludedQuestionId = null)
    {
        var activeSectionIds = db.Query<AssessmentSection>()
            .Where(item => item.AssessmentTemplateId == templateId && item.IsActive && item.Id != excludedSectionId)
            .Select(item => item.Id)
            .ToArray();
        var activeQuestions = db.Query<AssessmentQuestion>()
            .Where(item => activeSectionIds.Contains(item.AssessmentSectionId) && item.IsActive && item.Id != excludedQuestionId)
            .ToList();
        if (activeQuestions.Count == 0)
            throw new InvalidOperationException("قالب منتشرشده باید دست‌کم یک سؤال فعال داشته باشد.");

        var questionIds = activeQuestions.Select(item => item.Id).ToArray();
        var optionCounts = db.Query<AssessmentOption>()
            .Where(item => questionIds.Contains(item.AssessmentQuestionId) && item.IsActive)
            .GroupBy(item => item.AssessmentQuestionId)
            .Select(group => new { QuestionId = group.Key, Count = group.Count() })
            .ToDictionary(item => item.QuestionId, item => item.Count);
        if (activeQuestions.Any(item => optionCounts.GetValueOrDefault(item.Id) < 2))
            throw new InvalidOperationException("هر سؤال فعال در قالب منتشرشده باید دست‌کم دو گزینه فعال داشته باشد.");
    }
}
