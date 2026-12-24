using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Remp.DataAccess.Collections;

[BsonIgnoreExtraElements]
public class UserActivityLog
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    public string? UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? Detail { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
