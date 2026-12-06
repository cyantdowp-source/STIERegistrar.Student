using MongoDB.Bson;
using MongoDB.Driver;
using STIERegistrar.Helpers;
using STIERegistrar.Models;

namespace STIERegistrar.Services
{
    public class UserService
    {
        private static readonly string[] Roles = { "Student", "Registrar", "Admin" };

        private readonly MongoDbContext _db = MongoDbContext.Instance;

        public async Task<List<User>> GetAllAsync(string role = null)
        {
            var filter = string.IsNullOrEmpty(role)
                ? FilterDefinition<User>.Empty
                : Builders<User>.Filter.Eq(u => u.Role, role);

            return await _db.Users.Find(filter).SortBy(u => u.FullName).ToListAsync();
        }

        public async Task<string> AddAsync(User user, string password)
        {
            string error = Validator.Password(password);
            if (error != null) return error;

            error = await ValidateAsync(user);
            if (error != null) return error;

            user.PasswordHash = PasswordHelper.Hash(password);
            user.CreatedAt = DateTime.UtcNow;
            await _db.Users.InsertOneAsync(user);
            return null;
        }

        public async Task<string> UpdateAsync(User user, string newPassword)
        {
            string error = null;
            if (!string.IsNullOrEmpty(newPassword))
            {
                error = Validator.Password(newPassword);
                if (error != null) return error;
            }

            error = await ValidateAsync(user);
            if (error != null) return error;

            User stored = await _db.Users.Find(u => u.Id == user.Id).FirstOrDefaultAsync();
            if (stored == null) return "This user no longer exists.";

            bool wasActiveAdmin = stored.Role == "Admin" && stored.IsActive;
            bool staysActiveAdmin = user.Role == "Admin" && user.IsActive;

            if (wasActiveAdmin && !staysActiveAdmin)
            {
                if (user.Id == Session.UserId)
                    return "You cannot remove your own admin access or deactivate your own account.";
                if (await OtherActiveAdminsAsync(user.Id) == 0)
                    return "There must be at least one active admin.";
            }

            if (!string.IsNullOrEmpty(newPassword))
                user.PasswordHash = PasswordHelper.Hash(newPassword);

            await _db.Users.ReplaceOneAsync(u => u.Id == user.Id, user);
            return null;
        }

        public async Task<string> DeleteAsync(ObjectId id)
        {
            if (id == Session.UserId) return "You cannot delete the account you are signed in with.";

            User user = await _db.Users.Find(u => u.Id == id).FirstOrDefaultAsync();
            if (user == null) return null;

            if (user.Role == "Admin" && user.IsActive && await OtherActiveAdminsAsync(id) == 0)
                return "There must be at least one active admin.";

            await _db.Users.DeleteOneAsync(u => u.Id == id);
            return null;
        }

        private async Task<long> OtherActiveAdminsAsync(ObjectId exceptId)
        {
            return await _db.Users.CountDocumentsAsync(
                u => u.Role == "Admin" && u.IsActive && u.Id != exceptId);
        }

        private async Task<string> ValidateAsync(User user)
        {
            user.FullName = (user.FullName ?? "").Trim();
            user.Email = string.IsNullOrWhiteSpace(user.Email) ? null : user.Email.Trim().ToLower();
            user.StudentNumber = string.IsNullOrWhiteSpace(user.StudentNumber) ? null : user.StudentNumber.Trim();

            if (!Roles.Contains(user.Role)) return "Please choose a role.";

            string error = Validator.Required(user.FullName, "Full name");
            if (error != null) return error;

            if (user.Role == "Student")
            {
                error = Validator.StudentNumber(user.StudentNumber);
                if (error != null) return error;

                if (user.Email != null)
                {
                    error = Validator.Email(user.Email);
                    if (error != null) return error;
                }

                Student student = await _db.Students
                    .Find(s => s.StudentNumber == user.StudentNumber).FirstOrDefaultAsync();
                if (student == null)
                    return "No student has that number. Add the student first under Students.";
                user.StudentId = student.Id;
            }
            else
            {
                error = Validator.Email(user.Email);
                if (error != null) return error;

                user.StudentNumber = null;
                user.StudentId = null;
            }

            if (user.Email != null &&
                await _db.Users.Find(u => u.Email == user.Email && u.Id != user.Id).AnyAsync())
                return "Another account already uses that email.";

            if (user.StudentNumber != null &&
                await _db.Users.Find(u => u.StudentNumber == user.StudentNumber && u.Id != user.Id).AnyAsync())
                return "Another account already uses that student number.";

            return null;
        }
    }
}