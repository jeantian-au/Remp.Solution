using MongoDB.Driver;
using Remp.DataAccess.Collections;
using Remp.Repository.Interfaces;

namespace Remp.Repository.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly IMongoCollection<UserActivityLog> _userActivityLogs;
    private readonly IMongoCollection<CaseHistory> _caseHistories;
    public AuditLogRepository(IMongoDatabase database)
    {
        _userActivityLogs = database.GetCollection<UserActivityLog>("UserActivityLogs");
        _caseHistories = database.GetCollection<CaseHistory>("CaseHistories");
    }
    public Task LogUserActivityAsync(UserActivityLog log) => _userActivityLogs.InsertOneAsync(log);
    public Task LogCaseHistroyAsync(CaseHistory log) => _caseHistories.InsertOneAsync(log);
}
