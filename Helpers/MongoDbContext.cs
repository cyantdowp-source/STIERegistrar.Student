using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Driver;
using STIERegistrar.Models;

namespace STIERegistrar.Helpers
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public IMongoCollection<User> Users { get; }
        public IMongoCollection<Student> Students { get; }
        public IMongoCollection<Request> Requests { get; }
        public IMongoCollection<Document> Documents { get; }
        public IMongoCollection<Payment> Payments { get; }
        public IMongoCollection<StatusHistory> StatusHistory { get; }

        private static MongoDbContext _instance;
        public static MongoDbContext Instance
        {
            get
            {
                if (_instance == null) _instance = new MongoDbContext();
                return _instance;
            }
        }

        private MongoDbContext()
        {
            string connection = "mongodb://localhost:27017";
            string dbName = "STIERegistrar_DB";

            try
            {
                string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (File.Exists(path))
                {
                    using JsonDocument json = JsonDocument.Parse(File.ReadAllText(path));
                    if (json.RootElement.TryGetProperty("MongoConnection", out var c))
                        connection = c.GetString();
                    if (json.RootElement.TryGetProperty("DatabaseName", out var d))
                        dbName = d.GetString();
                }
            }
            catch
            {
            }

            var client = new MongoClient(connection);
            _database = client.GetDatabase(dbName);

            Users = _database.GetCollection<User>("Users");
            Students = _database.GetCollection<Student>("Students");
            Requests = _database.GetCollection<Request>("Requests");
            Documents = _database.GetCollection<Document>("Documents");
            Payments = _database.GetCollection<Payment>("Payments");
            StatusHistory = _database.GetCollection<StatusHistory>("StatusHistory");
        }

        public async Task InitializeAsync()
        {
            await Users.Indexes.CreateOneAsync(new CreateIndexModel<User>(
                Builders<User>.IndexKeys.Ascending(u => u.Email),
                new CreateIndexOptions<User>
                {
                    Unique = true,
                    PartialFilterExpression = Builders<User>.Filter.Type(u => u.Email, BsonType.String)
                }));

            await Users.Indexes.CreateOneAsync(new CreateIndexModel<User>(
                Builders<User>.IndexKeys.Ascending(u => u.StudentNumber),
                new CreateIndexOptions<User>
                {
                    Unique = true,
                    PartialFilterExpression = Builders<User>.Filter.Type(u => u.StudentNumber, BsonType.String)
                }));

            await Students.Indexes.CreateOneAsync(new CreateIndexModel<Student>(
                Builders<Student>.IndexKeys.Ascending(s => s.StudentNumber),
                new CreateIndexOptions { Unique = true }));

            await Requests.Indexes.CreateOneAsync(new CreateIndexModel<Request>(
                Builders<Request>.IndexKeys.Ascending(r => r.TrackingNumber),
                new CreateIndexOptions { Unique = true }));

            await Documents.Indexes.CreateOneAsync(new CreateIndexModel<Document>(
                Builders<Document>.IndexKeys.Ascending(d => d.Name),
                new CreateIndexOptions { Unique = true }));

            await Payments.Indexes.CreateOneAsync(new CreateIndexModel<Payment>(
                Builders<Payment>.IndexKeys.Ascending(p => p.RequestId)));

            await StatusHistory.Indexes.CreateOneAsync(new CreateIndexModel<StatusHistory>(
                Builders<StatusHistory>.IndexKeys.Ascending(h => h.RequestId)));

            await SeedDocumentsAsync();
            await SeedAsync();
            await RelinkRequestDocumentsAsync();
            await SeedRegistrarAsync();
            await SeedAdminAsync();
        }

        private async Task RelinkRequestDocumentsAsync()
        {
            List<Document> docs = await Documents.Find(FilterDefinition<Document>.Empty).ToListAsync();
            foreach (Document d in docs)
            {
                await Requests.UpdateManyAsync(
                    r => r.DocumentName == d.Name && r.DocumentId != d.Id,
                    Builders<Request>.Update.Set(r => r.DocumentId, d.Id));
            }
        }

        private async Task SeedAdminAsync()
        {
            var filter = Builders<User>.Filter.Eq(u => u.Role, "Admin");
            if (await Users.CountDocumentsAsync(filter) > 0) return;

            await Users.InsertOneAsync(new User
            {
                FullName = "System Administrator",
                Email = "admin@campus.edu",
                Role = "Admin",
                PasswordHash = PasswordHelper.Hash("admin123")
            });
        }

        private async Task SeedRegistrarAsync()
        {
            var filter = Builders<User>.Filter.Eq(u => u.Role, "Registrar");
            if (await Users.CountDocumentsAsync(filter) > 0) return;

            await Users.InsertOneAsync(new User
            {
                FullName = "Registrar Office",
                Email = "registrar@campus.edu",
                Role = "Registrar",
                PasswordHash = PasswordHelper.Hash("registrar123")
            });
        }

        private async Task SeedDocumentsAsync()
        {
            if (await Documents.CountDocumentsAsync(FilterDefinition<Document>.Empty) > 0) return;
            await Documents.InsertManyAsync(new[]
            {
                NewDocument("Transcript of Records", "Official record of all your subjects and grades.", 250),
                NewDocument("Certificate of Enrollment", "Proof that you are currently enrolled.", 100),
                NewDocument("Good Moral Certificate", "Certifies your conduct while studying at the school.", 100),
                NewDocument("Certificate of Grades", "Your grades for a chosen term.", 100),
                NewDocument("Honorable Dismissal", "Needed when transferring to another school.", 200),
                NewDocument("Certified True Copy", "Certified copy of a document on file.", 50)
            });
        }

        private Document NewDocument(string name, string description, decimal fee)
        {
            return new Document { Name = name, Description = description, BaseFee = fee };
        }

        private async Task SeedAsync()
        {
            if (await Users.CountDocumentsAsync(FilterDefinition<User>.Empty) > 0) return;
            var student = new Student
            {
                StudentNumber = "02000394483",
                FullName = "Sean Samonte",
                Program = "BSIT",
                YearLevel = 3,
                Email = "sean@campus.edu"
            };
            await Students.InsertOneAsync(student);
            await Users.InsertOneAsync(new User
            {
                FullName = "Sean Samonte",
                Email = "sean@campus.edu",
                StudentNumber = "02000394483",
                StudentId = student.Id,
                Role = "Student",
                PasswordHash = PasswordHelper.Hash("student123")
            });
            List<Document> docs = await Documents.Find(FilterDefinition<Document>.Empty).ToListAsync();
            ObjectId IdOf(string name) => docs.FirstOrDefault(d => d.Name == name)?.Id ?? ObjectId.GenerateNewId();
            await Requests.InsertManyAsync(new[]
            {
                NewSample(student, "OSDR-2026-00001", IdOf("Transcript of Records"), "Transcript of Records", 250, 1, false, RequestStatus.Processing, 2),
                NewSample(student, "OSDR-2026-00002", IdOf("Certificate of Enrollment"), "Certificate of Enrollment", 100, 1, true, RequestStatus.ReadyForPickup, 5),
                NewSample(student, "OSDR-2026-00003", IdOf("Good Moral Certificate"), "Good Moral Certificate", 100, 2, false, RequestStatus.Released, 20)
            });
        }

        private Request NewSample(Student s, string tracking, ObjectId documentId, string document, decimal fee,
                                  int copies, bool rush, string status, int daysAgo)
        {
            decimal rushFee = rush ? 150m : 0m;
            return new Request
            {
                TrackingNumber = tracking,
                StudentId = s.Id,
                StudentName = s.FullName,
                DocumentId = documentId,
                DocumentName = document,
                Copies = copies,
                Purpose = "Sample data",
                IsRush = rush,
                DocumentFee = fee,
                RushFee = rushFee,
                TotalAmount = Request.ComputeTotal(fee, copies, rush, rushFee),
                Status = status,
                CreatedAt = DateTime.UtcNow.AddDays(-daysAgo),
                UpdatedAt = DateTime.UtcNow.AddDays(-daysAgo)
            };
        }
    }
}