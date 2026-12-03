using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace STIERegistrar.Models
{
    public static class PaymentStates
    {
        public const string Pending = "Pending";
        public const string Verified = "Verified";
        public const string Rejected = "Rejected";
    }

    public class Payment
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public ObjectId RequestId { get; set; }
        public ObjectId StudentId { get; set; }

        public string Method { get; set; }
        public string ReferenceNumber { get; set; }
        public decimal Amount { get; set; }
        public string ReceiptFileName { get; set; }

        public string PaymentStatus { get; set; } = PaymentStates.Pending;

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public DateTime? VerifiedAt { get; set; }
        public string VerifiedByName { get; set; }
    }
}
