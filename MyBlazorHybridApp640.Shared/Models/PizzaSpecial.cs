using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// FIX 1: Ganti namespace
namespace MyBlazorHybridApp640.Shared.Models
{
    public class PizzaSpecial
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double BasePrice { get; set; }
        public string Description { get; set; } = string.Empty;

        // FIX 2: Ini adalah properti yang digunakan untuk menampilkan gambar!
        // Jalur harus dalam format: "img/pizzas/namafile.jpg"
        public string ImageUrl { get; set; } = string.Empty;

        public string GetFormattedBasePrice() => BasePrice.ToString("0.00");
    }
}
