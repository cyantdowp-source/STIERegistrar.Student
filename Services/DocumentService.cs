using MongoDB.Driver;
using STIERegistrar.Helpers;
using STIERegistrar.Models;

namespace STIERegistrar.Services
{
    public class DocumentService
    {
        private readonly MongoDbContext _db = MongoDbContext.Instance;

        public async Task<List<Document>> GetActiveAsync()
        {
            return await GetAllAsync(true);
        }

        public async Task<List<Document>> GetAllAsync(bool onlyActive = false)
        {
            var filter = onlyActive
                ? Builders<Document>.Filter.Eq(d => d.IsActive, true)
                : FilterDefinition<Document>.Empty;

            return await _db.Documents.Find(filter).SortBy(d => d.Name).ToListAsync();
        }
    }
}