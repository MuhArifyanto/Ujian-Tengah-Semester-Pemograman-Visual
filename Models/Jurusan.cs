namespace UniversitasBackend.Models
{
    public class Jurusan
    {
        public int Id { get; set; }
        public string KodeJurusan { get; set; } = string.Empty;
        public string NamaJurusan { get; set; } = string.Empty;
        public string Fakultas { get; set; } = string.Empty;
        public string KetuaJurusan { get; set; } = string.Empty;
        public int JumlahMahasiswa { get; set; } = 0;
        public string? Deskripsi { get; set; }
    }
}