using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace STIERegistrar.Models
{

    public class User
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string StudentNumber { get; set; }

        public string PasswordHash { get; set; }

        public string Role { get; set; }

        public ObjectId? StudentId { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
