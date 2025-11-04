using UniversitasBackend.Models;
using MongoDB.Driver;

namespace UniversitasBackend.Services
{
    public class MahasiswaService
    {
        private readonly IMongoCollection<Mahasiswa> _mahasiswa;

        public MahasiswaService(IConfiguration config)
        {
            var connectionString = config.GetConnectionString("MongoDb");
            var databaseName = config["DatabaseName"];

            if (string.IsNullOrEmpty(connectionString))
                throw new Exception("MongoDB connection string tidak ditemukan di appsettings.json");
            if (string.IsNullOrEmpty(databaseName))
                throw new Exception("Nama database tidak ditemukan di appsettings.json");

            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);
            _mahasiswa = database.GetCollection<Mahasiswa>("mahasiswa");
        }

        public List<Mahasiswa> Get() => _mahasiswa.Find(_ => true).ToList();

        public Mahasiswa? Get(string id) => string.IsNullOrEmpty(id) ? null : _mahasiswa.Find(m => m.Id == id).FirstOrDefault();

        public Mahasiswa Create(Mahasiswa m)
        {
            if (m == null) throw new ArgumentNullException(nameof(m));
            _mahasiswa.InsertOne(m);
            return m;
        }

        public void Update(string id, Mahasiswa m)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentNullException(nameof(id));
            if (m == null) throw new ArgumentNullException(nameof(m));
            var result = _mahasiswa.ReplaceOne(ma => ma.Id == id, m);
            if (result.MatchedCount == 0) throw new KeyNotFoundException($"Mahasiswa dengan Id '{id}' tidak ditemukan.");
        }

        public void Remove(string id)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentNullException(nameof(id));
            var result = _mahasiswa.DeleteOne(ma => ma.Id == id);
            if (result.DeletedCount == 0) throw new KeyNotFoundException($"Mahasiswa dengan Id '{id}' tidak ditemukan.");
        }
    }
}
