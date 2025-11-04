using MongoDB.Driver;
using UniversitasBackend.Models;

namespace UniversitasBackend.Services
{
    public class UserService
    {
        private readonly IMongoCollection<User> _users;

        public UserService(IConfiguration config)
        {
            var connectionString = config.GetConnectionString("MongoDb");
            var databaseName = config["DatabaseName"];
            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);
            _users = database.GetCollection<User>("users");
        }

        public User? Authenticate(string username, string password)
        {
            Console.WriteLine("===========================================");
            Console.WriteLine($"[AUTH] Input Username: '{username}' ({username?.Length ?? 0} chars)");
            Console.WriteLine($"[AUTH] Input Password: '{password}' ({password?.Length ?? 0} chars)");

            // Trim input
            username = username?.Trim() ?? "";
            password = password?.Trim() ?? "";

            Console.WriteLine($"[AUTH] After Trim Username: '{username}' ({username.Length} chars)");
            Console.WriteLine($"[AUTH] After Trim Password: '{password}' ({password.Length} chars)");

            // Get all users for debugging
            var allUsers = _users.Find(_ => true).ToList();
            Console.WriteLine($"[DB] Total users in database: {allUsers.Count}");

            if (allUsers.Count == 0)
            {
                Console.WriteLine("[DB] ERROR: No users found in database!");
                return null;
            }

            // Log all users in DB
            foreach (var u in allUsers)
            {
                Console.WriteLine($"[DB] User found - Username: '{u.Username}' ({u.Username?.Length ?? 0} chars), Password: '{u.Password}' ({u.Password?.Length ?? 0} chars)");
            }

            // Find user (case-insensitive)
            var user = allUsers.FirstOrDefault(u => 
                string.Equals(u.Username?.Trim(), username, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                Console.WriteLine($"[AUTH] User NOT FOUND for username: '{username}'");
                Console.WriteLine("===========================================");
                return null;
            }

            Console.WriteLine($"[AUTH] User FOUND: '{user.Username}'");

            // Check password
            var dbPassword = user.Password?.Trim() ?? "";
            Console.WriteLine($"[AUTH] Comparing passwords...");
            Console.WriteLine($"[AUTH] DB Password: '{dbPassword}' ({dbPassword.Length} chars)");
            Console.WriteLine($"[AUTH] Input Password: '{password}' ({password.Length} chars)");
            Console.WriteLine($"[AUTH] Match: {dbPassword == password}");

            if (dbPassword != password)
            {
                Console.WriteLine("[AUTH] Password MISMATCH!");
                Console.WriteLine("===========================================");
                return null;
            }

            Console.WriteLine("[AUTH] Login SUCCESS!");
            Console.WriteLine("===========================================");
            return user;
        }

        public List<User> Get() => _users.Find(_ => true).ToList();
    }
}