using BlazingPizza;
using System.Collections.Generic;
using System.Linq;

// GANTI "BlazingPizza" dengan namespace yang sesuai dengan struktur folder Anda.
namespace MyBlazorHybridApp640.Shared.Models
{
    /// <summary>
    /// Represents a customized pizza as part of an order
    /// </summary>
    public class Pizza
    {
        public const int DefaultSize = 12;
        public const int MinimumSize = 9;
        public const int MaximumSize = 17;

        public int Id { get; set; }

        public int OrderId { get; set; }

        // Peringatan hilang: Properti Special harus dijamin tidak null saat constructor keluar.
        // Kita gunakan operator '!' (null-forgiving operator) untuk memberitahu compiler bahwa ini
        // akan diinisialisasi atau dijamin ada nanti dalam siklus hidup aplikasi.
        // Opsi yang lebih umum di model Blazor awal adalah:
        public PizzaSpecial Special { get; set; } = default!;

        public int SpecialId { get; set; }

        public int Size { get; set; }

        // Peringatan hilang: Menginisialisasi list dengan list kosong
        public List<PizzaTopping> Toppings { get; set; } = new();

        public double GetBasePrice()
        {
            return ((double)Size / (double)DefaultSize) * Special.BasePrice;
        }

        // Perhitungan harga total akan diperbarui nanti di modul
        public double GetTotalPrice()
        {
            return GetBasePrice();
        }

        public string GetFormattedTotalPrice()
        {
            return GetTotalPrice().ToString("0.00");
        }
    }
}