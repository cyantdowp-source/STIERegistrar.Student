using MongoDB.Driver;
using STIERegistrar.Helpers;
using STIERegistrar.Models;

namespace STIERegistrar.Services
{
    public class ReportService
    {
        private readonly MongoDbContext _db = MongoDbContext.Instance;

        public async Task<ReportSummary> GetSummaryAsync(RequestFilter filter)
        {
            List<Request> list = await LoadAsync(filter);

            var summary = new ReportSummary
            {
                TotalRequests = list.Count,
                TotalFeesCollected = list.Where(r => FeesCollected(r.Status)).Sum(r => r.TotalAmount)
            };

            var top = ItemNames(list)
                .GroupBy(n => n)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.Name)
                .FirstOrDefault();

            if (top != null)
            {
                summary.MostRequestedDocument = top.Name;
                summary.MostRequestedCount = top.Count;
            }
            return summary;
        }

        public async Task<List<DocumentCount>> GetDocumentCountsAsync(RequestFilter filter)
        {
            List<Request> list = await LoadAsync(filter);

            return ItemNames(list)
                .GroupBy(n => n)
                .Select(g => new DocumentCount { DocumentName = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.DocumentName)
                .ToList();
        }

        public async Task<List<StatusCount>> GetStatusCountsAsync(RequestFilter filter)
        {
            List<Request> list = await LoadAsync((filter ?? new RequestFilter()).WithoutStatus());

            return RequestStatus.All
                .Select(s => new StatusCount { Status = s, Count = list.Count(r => r.Status == s) })
                .ToList();
        }

        private async Task<List<Request>> LoadAsync(RequestFilter filter)
        {
            return await _db.Requests
                .Find(RequestService.ToMongoFilter(filter ?? new RequestFilter()))
                .ToListAsync();
        }

        private static IEnumerable<string> ItemNames(List<Request> list)
        {
            return list.SelectMany(r => r.EffectiveItems.Select(i => i.DocumentName));
        }

        private static bool FeesCollected(string status)
        {
            return status == RequestStatus.Approved
                || status == RequestStatus.Processing
                || status == RequestStatus.ReadyForPickup
                || status == RequestStatus.Released;
        }
    }
}