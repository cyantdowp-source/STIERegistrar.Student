using System.Text.RegularExpressions;
using MongoDB.Bson;
using MongoDB.Driver;
using STIERegistrar.Helpers;
using STIERegistrar.Models;

namespace STIERegistrar.Services
{
    public class RequestService
    {
        public const int MaxCopies = 10;

        private readonly MongoDbContext _db = MongoDbContext.Instance;

        public async Task<List<Request>> GetByStudentAsync(ObjectId studentId)
        {
            return await _db.Requests.Find(r => r.StudentId == studentId)
                .SortByDescending(r => r.CreatedAt).ToListAsync();
        }

        public async Task<Request> GetByTrackingNumberAsync(ObjectId studentId, string trackingNumber)
        {
            if (string.IsNullOrWhiteSpace(trackingNumber)) return null;
            string tracking = trackingNumber.Trim().ToUpper();

            return await _db.Requests
                .Find(r => r.StudentId == studentId && r.TrackingNumber == tracking)
                .FirstOrDefaultAsync();
        }

        public async Task<Request> GetByIdAsync(ObjectId id)
        {
            return await _db.Requests.Find(r => r.Id == id).FirstOrDefaultAsync();
        }

        public static FilterDefinition<Request> ToMongoFilter(RequestFilter f)
        {
            var b = Builders<Request>.Filter;
            var parts = new List<FilterDefinition<Request>>();

            if (!string.IsNullOrWhiteSpace(f.Status))
                parts.Add(b.Eq(r => r.Status, f.Status));

            if (f.From.HasValue)
                parts.Add(b.Gte(r => r.CreatedAt, f.From.Value.Date.ToUniversalTime()));

            if (f.To.HasValue)
                parts.Add(b.Lt(r => r.CreatedAt, f.To.Value.Date.AddDays(1).ToUniversalTime()));

            if (f.StudentId.HasValue)
                parts.Add(b.Eq(r => r.StudentId, f.StudentId.Value));

            if (!string.IsNullOrWhiteSpace(f.DocumentName))
            {
                string documentName = f.DocumentName;
                parts.Add(b.Or(
                    b.Eq(r => r.DocumentName, documentName),
                    b.ElemMatch(r => r.Items, i => i.DocumentName == documentName)));
            }

            if (!string.IsNullOrWhiteSpace(f.StudentOrTracking))
            {
                var text = new BsonRegularExpression(Regex.Escape(f.StudentOrTracking.Trim()), "i");
                parts.Add(b.Or(b.Regex(r => r.TrackingNumber, text), b.Regex(r => r.StudentName, text)));
            }

            return parts.Count == 0 ? b.Empty : b.And(parts);
        }

        public async Task<List<Request>> GetFilteredAsync(RequestFilter filter)
        {
            return await _db.Requests
                .Find(ToMongoFilter(filter ?? new RequestFilter()))
                .SortByDescending(r => r.IsRush)
                .ThenByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<long> CountByStatusAsync(string status)
        {
            return await _db.Requests.CountDocumentsAsync(r => r.Status == status);
        }

        public async Task<long> CountRushAsync()
        {
            var closed = new[] { RequestStatus.Released, RequestStatus.Rejected };
            return await _db.Requests.CountDocumentsAsync(Builders<Request>.Filter.And(
                Builders<Request>.Filter.Eq(r => r.IsRush, true),
                Builders<Request>.Filter.Nin(r => r.Status, closed)));
        }

        public async Task<Request> CreateAsync(Student student, List<(Document Document, int Copies)> lines,
                                               string purpose, bool isRush)
        {
            if (student == null) throw new ArgumentException("No student record is linked to this account.");

            return await InsertNewAsync(student, lines, purpose, isRush,
                student.FullName, "Student", "Request submitted");
        }

        public async Task<string> AddByRegistrarAsync(Student student, Document document,
                                                      int copies, string purpose, bool isRush)
        {
            if (student == null) return "Please choose a student.";

            try
            {
                var lines = new List<(Document Document, int Copies)> { (document, copies) };
                await InsertNewAsync(student, lines, purpose, isRush,
                    Session.UserName, Session.Role, "Added by the registrar");
                return null;
            }
            catch (ArgumentException ex)
            {
                return ex.Message;
            }
        }

        public async Task<string> ChangeStatusAsync(Request request, string newStatus, string remarks)
        {
            if (request == null) return "Request not found.";
            if (!Session.IsRegistrarOrAdmin) return "Only the registrar can change the status of a request.";

            Request latest = await GetByIdAsync(request.Id);
            if (latest == null) return "This request no longer exists.";
            if (latest.Status == RequestStatus.Released || latest.Status == RequestStatus.Rejected)
                return "This request is already closed.";

            if (newStatus == RequestStatus.Rejected)
            {
                if (string.IsNullOrWhiteSpace(remarks)) return "Please write the reason in Remarks first.";
            }
            else if (newStatus != RequestStatus.GetNext(latest.Status))
            {
                return "The next step for this request is \"" + RequestStatus.GetNext(latest.Status)
                    + "\". Reload the request and try again.";
            }

            var update = Builders<Request>.Update
                .Set(r => r.Status, newStatus)
                .Set(r => r.UpdatedAt, DateTime.UtcNow);
            if (newStatus == RequestStatus.ReadyForPickup)
                update = update.Set(r => r.ReadyAlertShown, false);

            var result = await _db.Requests.UpdateOneAsync(
                r => r.Id == latest.Id && r.Status == latest.Status, update);
            if (result.ModifiedCount == 0)
                return "Someone else just changed this request. Reload it and try again.";

            if (newStatus == RequestStatus.Approved)
                await SetPendingPaymentAsync(latest.Id, PaymentStates.Verified);
            else if (newStatus == RequestStatus.Rejected)
                await SetPendingPaymentAsync(latest.Id, PaymentStates.Rejected);

            await _db.StatusHistory.InsertOneAsync(new StatusHistory
            {
                RequestId = latest.Id,
                Status = newStatus,
                ChangedByName = Session.UserName,
                ChangedByRole = Session.Role,
                Remarks = remarks
            });

            return null;
        }

        public async Task DeleteAsync(ObjectId id)
        {
            await _db.Payments.DeleteManyAsync(p => p.RequestId == id);
            await _db.StatusHistory.DeleteManyAsync(h => h.RequestId == id);
            await _db.Requests.DeleteOneAsync(r => r.Id == id);
        }

        public async Task MarkReadyAlertShownAsync(ObjectId id)
        {
            await _db.Requests.UpdateOneAsync(r => r.Id == id,
                Builders<Request>.Update.Set(r => r.ReadyAlertShown, true));
        }

        private async Task SetPendingPaymentAsync(ObjectId requestId, string status)
        {
            var update = Builders<Payment>.Update.Set(p => p.PaymentStatus, status);
            if (status == PaymentStates.Verified)
            {
                update = update
                    .Set(p => p.VerifiedAt, DateTime.UtcNow)
                    .Set(p => p.VerifiedByName, Session.UserName);
            }

            await _db.Payments.UpdateManyAsync(
                p => p.RequestId == requestId && p.PaymentStatus == PaymentStates.Pending, update);
        }

        private static List<RequestItem> BuildItems(List<(Document Document, int Copies)> lines, string purpose)
        {
            if (lines == null || lines.Count == 0)
                throw new ArgumentException("Please choose at least one document.");
            if (string.IsNullOrWhiteSpace(purpose))
                throw new ArgumentException("Purpose is required.");

            var items = new List<RequestItem>();
            foreach (var line in lines)
            {
                if (line.Document == null) throw new ArgumentException("Please choose a document.");
                if (line.Copies < 1 || line.Copies > MaxCopies)
                    throw new ArgumentException("Copies must be from 1 to " + MaxCopies + ".");
                if (items.Any(i => i.DocumentId == line.Document.Id))
                    throw new ArgumentException("Each document can only be chosen once per request.");

                items.Add(new RequestItem
                {
                    DocumentId = line.Document.Id,
                    DocumentName = line.Document.Name,
                    Copies = line.Copies,
                    UnitFee = line.Document.BaseFee
                });
            }
            return items;
        }

        private async Task<Request> InsertNewAsync(Student student, List<(Document Document, int Copies)> lines,
                                                   string purpose, bool isRush,
                                                   string byName, string byRole, string remarks)
        {
            List<RequestItem> items = BuildItems(lines, purpose);

            decimal subtotal = items.Sum(i => i.LineTotal);
            decimal rushFee = isRush ? lines.Max(l => l.Document.RushFee) : 0m;

            for (int attempt = 0; attempt < 5; attempt++)
            {
                var request = new Request
                {
                    TrackingNumber = await NextTrackingNumberAsync(),
                    StudentId = student.Id,
                    StudentName = student.FullName,
                    DocumentId = items[0].DocumentId,
                    DocumentName = Request.BuildDocumentName(items),
                    Items = items,
                    Copies = items.Sum(i => i.Copies),
                    Purpose = purpose.Trim(),
                    IsRush = isRush,
                    DocumentFee = items[0].UnitFee,
                    RushFee = rushFee,
                    TotalAmount = subtotal + rushFee,
                    Status = RequestStatus.Pending,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                try
                {
                    await _db.Requests.InsertOneAsync(request);
                }
                catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
                {
                    continue;
                }

                await _db.StatusHistory.InsertOneAsync(new StatusHistory
                {
                    RequestId = request.Id,
                    Status = RequestStatus.Pending,
                    ChangedByName = byName,
                    ChangedByRole = byRole,
                    Remarks = remarks
                });

                return request;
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