using Remp.DataAccess.Collections;

namespace Remp.Repository.Interfaces;

public interface IAuditLogRepository
{
    Task LogUserActivityAsync(UserActivityLog log);
    Task LogCaseHistroyAsync(CaseHistory log);
}
