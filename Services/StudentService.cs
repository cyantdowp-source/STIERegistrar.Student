using MongoDB.Bson;
using MongoDB.Driver;
using STIERegistrar.Helpers;
using STIERegistrar.Models;

namespace STIERegistrar.Services
{
    public class StudentService
    {
        private readonly MongoDbContext _db = MongoDbContext.Instance;

        public async Task<List<Student>> GetAllAsync()
        {
            return await _db.Students.Find(FilterDefinition<Student>.Empty)
                .SortBy(s => s.FullName).ToListAsync();
        }

        public async Task<Student> GetByIdAsync(ObjectId id)
        {
            return await _db.Students.Find(s => s.Id == id).FirstOrDefaultAsync();
        }
    }
}
