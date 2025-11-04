namespace UniversitasBackend.Models
{
    public class Menu
    {
        public int Id { get; set; }
        public string NamaMenu { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public string Deskripsi { get; set; } = string.Empty;
        public decimal Harga { get; set; }
        public int Stok { get; set; }
        public string? ImageUrl { get; set; }
    }
}