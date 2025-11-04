namespace UniversitasBackend.Models
{
    public class UserProfile
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string NamaLengkap { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string NoTelepon { get; set; } = string.Empty;
        public string Alamat { get; set; } = string.Empty;
        public string Role { get; set; } = "Administrator";
        public string Jabatan { get; set; } = "Admin";
        public string? PhotoUrl { get; set; }
        public DateTime TerakhirLogin { get; set; } = DateTime.Now;
        public int TotalTransaksi { get; set; } = 0;
        public int TotalPesanan { get; set; } = 0;
        public string BergabungSejak { get; set; } = "2024";
    }
}