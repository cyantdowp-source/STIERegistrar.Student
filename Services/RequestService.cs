using MongoDB.Bson;
using MongoDB.Driver;
using STIERegistrar.Helpers;
using STIERegistrar.Models;

namespace STIERegistrar.Services
{

    public class RequestService
    {
        /// <summary>Extra fee for rush processing (same amount as the sample data).</summary>
        public const decimal RushFee = 150m;

        /// <summary>Most copies a student can ask for in one request.</summary>
        public const int MaxCopies = 10;

        private readonly MongoDbContext _db = MongoDbContext.Instance;

        public async Task<List<Request>> GetByStudentAsync(ObjectId studentId)
        {
            return await _db.Requests.Find(r => r.StudentId == studentId)
                .SortByDescending(r => r.CreatedAt).ToListAsync();
        }

        /// <summary>
        /// Finds one request by tracking number. It only looks at this student's
        /// requests, so nobody can open another student's request.
        /// </summary>
        public async Task<Request> GetByTrackingNumberAsync(ObjectId studentId, string trackingNumber)
        {
            if (string.IsNullOrWhiteSpace(trackingNumber)) return null;
            string tracking = trackingNumber.Trim().ToUpper();

            return await _db.Requests
                .Find(r => r.StudentId == studentId && r.TrackingNumber == tracking)
                .FirstOrDefaultAsync();
        }

        /// <summary>Saves a new request (status Pending) and gives it a tracking number.</summary>
        public async Task<Request> CreateAsync(Student student, Document document,
                                               int copies, string purpose, bool isRush)
        {
            if (student == null) throw new ArgumentException("No student record is linked to this account.");
            if (document == null) throw new ArgumentException("Please choose a document.");
            if (copies < 1 || copies > MaxCopies)
                throw new ArgumentException("Copies must be from 1 to " + MaxCopies + ".");
            if (string.IsNullOrWhiteSpace(purpose)) throw new ArgumentException("Purpose is required.");

            decimal rushFee = isRush ? RushFee : 0m;
            for (int attempt = 0; attempt < 5; attempt++)
            {
                var request = new Request
                {
                    TrackingNumber = await NextTrackingNumberAsync(),
                    StudentId = student.Id,
                    StudentName = student.FullName,
                    DocumentId = document.Id,
                    DocumentName = document.Name,
                    Copies = copies,
                    Purpose = purpose.Trim(),
                    IsRush = isRush,
                    DocumentFee = document.Fee,
                    RushFee = rushFee,
                    TotalAmount = Request.ComputeTotal(document.Fee, copies, isRush, rushFee),
                    Status = RequestStatus.Pending,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                try
                {
                    await _db.Requests.InsertOneAsync(request);
                    return request;
                }
                catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
                {
                }
            }

            throw new InvalidOperationException("Could not create a tracking number. Please try again.");
        }

        private async Task<string> NextTrackingNumberAsync()
        {
            string prefix = "OSDR-" + DateTime.Now.Year + "-";

            Request last = await _db.Requests
                .Find(Builders<Request>.Filter.Regex(r => r.TrackingNumber, new BsonRegularExpression("^" + prefix)))
                .SortByDescending(r => r.TrackingNumber)
                .Limit(1)
                .FirstOrDefaultAsync();

            int next = 1;
            if (last != null && int.TryParse(last.TrackingNumber.Substring(prefix.Length), out int lastNumber))
                next = lastNumber + 1;

            return prefix + next.ToString("D5");
        }
    }
}