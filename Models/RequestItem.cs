using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace STIERegistrar.Models
{
    public class RequestItem
    {
        public ObjectId DocumentId { get; set; }
        public string DocumentName { get; set; }
        public int Copies { get; set; } = 1;
        public decimal UnitFee { get; set; }

        [BsonIgnore]
        public decimal LineTotal { get { return UnitFee * Copies; } }
    }
}