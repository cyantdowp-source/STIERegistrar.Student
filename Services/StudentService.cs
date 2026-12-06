using System.Text.RegularExpressions;
using MongoDB.Bson;
using MongoDB.Driver;
using STIERegistrar.Helpers;
using STIERegistrar.Models;

namespace STIERegistrar.Services
{
    public class StudentService
    {
        private readonly MongoDbContext _db = MongoDbContext.Instance;

        public async Task<List<Student>> GetAllAsync(string search = null)
        {
            FilterDefinition<Student> filter = FilterDefinition<Student>.Empty;

            if (!string.IsNullOrWhiteSpace(search))
            {
                var text = new BsonRegularExpression(Regex.Escape(search.Trim()), "i");
                filter = Builders<Student>.Filter.Or(
                    Builders<Student>.Filter.Regex(s => s.StudentNumber, text),
                    Builders<Student>.Filter.Regex(s => s.FullName, text));
            }

            return await _db.Students.Find(filter).SortBy(s => s.FullName).ToListAsync();
        }

        public async Task<Student> GetByIdAsync(ObjectId id)
        {
            return await _db.Students.Find(s => s.Id == id).FirstOrDefaultAsync();
        }

        public async Task<long> CountAsync()
        {
            return await _db.Students.CountDocumentsAsync(FilterDefinition<Student>.Empty);
        }

        public async Task<string> AddAsync(Student student)
        {
            string error = await ValidateAsync(student);
            if (error != null) return error;

            student.CreatedAt = DateTime.UtcNow;
            await _db.Students.InsertOneAsync(student);
            return null;
        }

        public async Task<string> UpdateAsync(Student student)
        {
            string error = await ValidateAsync(student);
            if (error != null) return error;

            await _db.Students.ReplaceOneAsync(s => s.Id == student.Id, student);

            await _db.Requests.UpdateManyAsync(r => r.StudentId == student.Id,
                Builders<Request>.Update.Set(r => r.StudentName, student.FullName));

            await _db.Users.UpdateManyAsync(u => u.StudentId == student.Id,
                Builders<User>.Update
                    .Set(u => u.FullName, student.FullName)
                    .Set(u => u.StudentNumber, student.StudentNumber));

            return null;
        }

        public async Task<string> DeleteAsync(ObjectId id)
        {
            if (await _db.Requests.CountDocumentsAsync(r => r.StudentId == id) > 0)
                return "This student has requests, so the record cannot be deleted.";

            if (await _db.Users.CountDocumentsAsync(u => u.StudentId == id) > 0)
                return "This student has a user account. Delete the account first.";

            await _db.Students.DeleteOneAsync(s => s.Id == id);
            return null;
        }

        private async Task<string> ValidateAsync(Student student)
        {
            student.StudentNumber = (student.StudentNumber ?? "").Trim();
            student.FullName = (student.FullName ?? "").Trim();
            student.Program = (student.Program ?? "").Trim().ToUpper();
            student.Email = string.IsNullOrWhiteSpace(student.Email) ? null : student.Email.Trim().ToLower();

            string error = Validator.FirstError(
                Validator.StudentNumber(student.StudentNumber),
                Validator.Required(student.FullName, "Full name"),
                Validator.Required(student.Program, "Program"));
            if (error != null) return error;

            if (student.YearLevel < 1 || student.YearLevel > 6) return "Year level must be from 1 to 6.";

            if (student.Email != null)
            {
                error = Validator.Email(student.Email);
                if (error != null) return error;
            }

            if (await _db.Students.Find(s => s.StudentNumber == student.StudentNumber && s.Id != student.Id).AnyAsync())
                return "A student with that number already exists.";

            return null;
        }
    }
}