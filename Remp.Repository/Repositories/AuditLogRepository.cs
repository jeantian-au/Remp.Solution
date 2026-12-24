using MongoDB.Driver;
using Remp.DataAccess.Collections;
using Remp.Repository.Interfaces;

namespace Remp.Repository.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly IMongoCollection<UserActivityLog> _userActivityLogs;
    public AuditLogRepository(IMongoDatabase database)
    {
        _userActivityLogs = database.GetCollection<UserActivityLog>("UserActivityLogs");
    }
    public Task LogUserActivityAsync(UserActivityLog log) => _userActivityLogs.InsertOneAsync(log);
}
