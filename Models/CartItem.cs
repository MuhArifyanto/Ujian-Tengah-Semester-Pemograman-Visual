namespace UniversitasBackend.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public int MenuId { get; set; }
        public string NamaMenu { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public decimal Harga { get; set; }
        public int Jumlah { get; set; }
        public string? ImageUrl { get; set; }
        
        public decimal Subtotal => Harga * Jumlah;
    }
}