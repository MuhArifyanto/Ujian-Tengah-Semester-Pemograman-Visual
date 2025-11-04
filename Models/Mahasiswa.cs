using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.ComponentModel.DataAnnotations;

namespace UniversitasBackend.Models
{
    public class Mahasiswa
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("nim")]
        [Required(ErrorMessage = "NIM wajib diisi")]
        public string? Nim { get; set; }

        [BsonElement("nama")]
        [Required(ErrorMessage = "Nama wajib diisi")]
        public string? Nama { get; set; }

        [BsonElement("jurusan")]
        [Required(ErrorMessage = "Jurusan wajib diisi")]
        public string? Jurusan { get; set; }

        [BsonElement("angkatan")]
        [Required(ErrorMessage = "Angkatan wajib diisi")]
        [Range(2000, 2100, ErrorMessage = "Angkatan harus antara 2000-2100")]
        public int Angkatan { get; set; }

        [BsonElement("email")]
        [Required(ErrorMessage = "Email wajib diisi")]
        [EmailAddress(ErrorMessage = "Format email tidak valid")]
        public string? Email { get; set; }

        [BsonElement("alamat")]
        [Required(ErrorMessage = "Alamat wajib diisi")]
        public string? Alamat { get; set; }

        // Default value supaya Create tidak error
        [BsonElement("password")]
        public string Password { get; set; } = "default123";

        [BsonElement("telepon")]
        public string? Telepon { get; set; }

        [BsonElement("tanggalLahir")]
        public DateTime? TanggalLahir { get; set; } = DateTime.Now;

        [BsonElement("jenisKelamin")]
        public string? JenisKelamin { get; set; } = "L";

        [BsonElement("semester")]
        [Range(1, 14, ErrorMessage = "Semester harus antara 1-14")]
        public int Semester { get; set; } = 1;

        [BsonElement("ipk")]
        [Range(0, 4, ErrorMessage = "IPK harus antara 0-4")]
        public decimal IPK { get; set; } = 0.00m;

        [BsonElement("sksLulus")]
        [Range(0, 160, ErrorMessage = "SKS harus antara 0-160")]
        public int SKSLulus { get; set; } = 0;

        [BsonElement("status")]
        public string Status { get; set; } = "Aktif";

        [BsonElement("foto")]
        public string? Foto { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [BsonIgnore]
        public string? NewPassword { get; set; }

        [BsonIgnore]
        public string? ConfirmPassword { get; set; }
    }
}
