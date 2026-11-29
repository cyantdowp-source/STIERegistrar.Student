using MongoDB.Driver;
using STIERegistrar.Helpers;
using STIERegistrar.Models;

namespace STIERegistrar.Services
{
    public class DocumentService
    {
        private readonly MongoDbContext _db = MongoDbContext.Instance;

        /// <summary>All documents a student can request, A to Z.</summary>
        public async Task<List<Document>> GetActiveAsync()
        {
            return await _db.Documents.Find(d => d.IsActive)
                .SortBy(d => d.Name).ToListAsync();
        }
    }
}
