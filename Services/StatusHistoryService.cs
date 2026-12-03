using MongoDB.Bson;
using MongoDB.Driver;
using STIERegistrar.Helpers;
using STIERegistrar.Models;

namespace STIERegistrar.Services
{
    public class StatusHistoryService
    {
        private readonly MongoDbContext _db = MongoDbContext.Instance;

        public async Task<List<StatusHistory>> GetForRequestAsync(ObjectId requestId)
        {
            return await _db.StatusHistory.Find(h => h.RequestId == requestId)
                .SortByDescending(h => h.ChangedAt).ToListAsync();
        }

        public async Task AddAsync(StatusHistory entry)
        {
            await _db.StatusHistory.InsertOneAsync(entry);
        }
    }
}
