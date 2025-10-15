using System.ComponentModel.DataAnnotations;

namespace MyBlazorHybridApp640.Shared.Models
{
    /// <summary>
    /// Represents a customer address
    /// </summary>
    public class Address
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tolong masukkan nama.")]
        [StringLength(100, ErrorMessage = "Nama terlalu panjang.")]
        // FIX: Menggunakan 'required' untuk mengatasi peringatan nullability CS8618
        public required string Name { get; set; }

        [Required(ErrorMessage = "Tolong masukkan baris alamat 1.")]
        [StringLength(100, ErrorMessage = "Alamat terlalu panjang.")]
        public required string Line1 { get; set; }

        [StringLength(100, ErrorMessage = "Alamat terlalu panjang.")]
        public string? Line2 { get; set; } // Dibuat nullable karena opsional

        [Required(ErrorMessage = "Tolong masukkan kota.")]
        [StringLength(50, ErrorMessage = "Kota terlalu panjang.")]
        public required string City { get; set; }

        [Required(ErrorMessage = "Tolong masukkan wilayah/provinsi.")]
        [StringLength(20, ErrorMessage = "Wilayah terlalu panjang.")]
        public required string Region { get; set; }

        [Required(ErrorMessage = "Tolong masukkan kode pos.")]
        [StringLength(20, ErrorMessage = "Kode pos terlalu panjang.")]
        public required string PostalCode { get; set; }
    }
}
