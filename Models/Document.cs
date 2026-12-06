using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace STIERegistrar.Models
{
    public class Document
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }

        [BsonElement("Fee")]
        public decimal BaseFee { get; set; }

        public decimal RushFee { get; set; } = 150m;
        [BsonElement("IsActive")]
        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public override string ToString()
        {
            return Name;
        }
    }
}