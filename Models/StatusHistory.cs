using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace STIERegistrar.Models
{
    public class StatusHistory
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public ObjectId RequestId { get; set; }
        public string Status { get; set; }
        public string ChangedByName { get; set; }
        public string ChangedByRole { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
        public string Remarks { get; set; }
    }
}
