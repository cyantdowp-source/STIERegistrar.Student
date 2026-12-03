using MongoDB.Bson;

namespace STIERegistrar.Models
{
    public class RequestFilter
    {
        public string Status { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public ObjectId? StudentId { get; set; }
        public string StudentOrTracking { get; set; }
        public string DocumentName { get; set; }

        public RequestFilter WithoutStatus()
        {
            return new RequestFilter
            {
                From = From,
                To = To,
                StudentId = StudentId,
                StudentOrTracking = StudentOrTracking,
                DocumentName = DocumentName
            };
        }
    }
}
