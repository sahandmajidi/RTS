using Entities.Administration;
using Microsoft.AspNetCore.Mvc.Filters;

namespace RTS.Infrastructure;

public interface IRtsAdminAuditService
{
    void Record(PageHandlerExecutingContext executingContext, PageHandlerExecutedContext executedContext);
    IReadOnlyList<AdminOperationAudit> GetRecent(int count = 100);
}
