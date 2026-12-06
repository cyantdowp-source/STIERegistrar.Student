using System.Text.RegularExpressions;
using MongoDB.Bson;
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
                ? Builders<Document>.Filter.Eq(d => d.IsAvailable, true)
                : FilterDefinition<Document>.Empty;

            return await _db.Documents.Find(filter).SortBy(d => d.Name).ToListAsync();
        }

        public async Task<string> AddAsync(Document doc)
        {
            string error = await ValidateAsync(doc);
            if (error != null) return error;

            doc.CreatedAt = DateTime.UtcNow;
            await _db.Documents.InsertOneAsync(doc);
            return null;
        }

        public async Task<string> UpdateAsync(Document doc)
        {
            string error = await ValidateAsync(doc);
            if (error != null) return error;

            await _db.Documents.ReplaceOneAsync(d => d.Id == doc.Id, doc);
            await RenameInRequestsAsync(doc);
            return null;
        }

        public async Task<string> DeleteAsync(ObjectId id)
        {
            bool used = await _db.Requests.Find(Builders<Request>.Filter.Or(
                Builders<Request>.Filter.Eq(r => r.DocumentId, id),
                Builders<Request>.Filter.ElemMatch(r => r.Items, i => i.DocumentId == id))).AnyAsync();

            if (used)
                return "This document is used by existing requests. Untick \"Available\" to hide it instead.";

            await _db.Documents.DeleteOneAsync(d => d.Id == id);
            return null;
        }

        private async Task RenameInRequestsAsync(Document doc)
        {
            var withItems = await _db.Requests
                .Find(Builders<Request>.Filter.ElemMatch(r => r.Items, i => i.DocumentId == doc.Id))
                .ToListAsync();

            foreach (Request r in withItems)
            {
                foreach (RequestItem item in r.Items.Where(i => i.DocumentId == doc.Id))
                    item.DocumentName = doc.Name;

                r.DocumentName = Request.BuildDocumentName(r.Items);
                await _db.Requests.ReplaceOneAsync(x => x.Id == r.Id, r);
            }

            var legacy = Builders<Request>.Filter.And(
                Builders<Request>.Filter.Eq(r => r.DocumentId, doc.Id),
                Builders<Request>.Filter.Size(r => r.Items, 0));

            await _db.Requests.UpdateManyAsync(legacy,
                Builders<Request>.Update.Set(r => r.DocumentName, doc.Name));
        }

        private async Task<string> ValidateAsync(Document doc)
        {
            doc.Name = (doc.Name ?? "").Trim();

            string error = Validator.Required(doc.Name, "Document name");
            if (error != null) return error;

            if (doc.BaseFee < 0 || doc.RushFee < 0) return "Fees cannot be negative.";

            var sameName = new BsonRegularExpression("^" + Regex.Escape(doc.Name) + "$", "i");
            bool exists = await _db.Documents.Find(Builders<Document>.Filter.And(
                Builders<Document>.Filter.Regex(d => d.Name, sameName),
                Builders<Document>.Filter.Ne(d => d.Id, doc.Id))).AnyAsync();

            if (exists) return "A document with that name already exists.";
            return null;
        }
    }
}