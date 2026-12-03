using MongoDB.Bson;
using MongoDB.Driver;
using STIERegistrar.Helpers;
using STIERegistrar.Models;

namespace STIERegistrar.Services
{
    public class PaymentService
    {
        private readonly MongoDbContext _db = MongoDbContext.Instance;

        public async Task<Payment> GetByRequestAsync(ObjectId requestId)
        {
            return await _db.Payments.Find(p => p.RequestId == requestId)
                .SortByDescending(p => p.SubmittedAt).FirstOrDefaultAsync();
        }

        public async Task AddAsync(Payment payment)
        {
            await _db.Payments.InsertOneAsync(payment);
        }
    }
}
