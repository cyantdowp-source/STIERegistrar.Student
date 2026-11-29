using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace STIERegistrar.Models
{
    /// <summary>A document the registrar offers (Transcript of Records, etc.) and its fee.</summary>
    public class Document
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Fee { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public override string ToString()
        {
            return Name;
        }
    }
}
