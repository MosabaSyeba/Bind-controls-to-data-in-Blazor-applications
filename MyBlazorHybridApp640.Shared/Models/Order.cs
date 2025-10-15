using System;
using System.Collections.Generic;
using System.Linq;

namespace MyBlazorHybridApp640.Shared.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        // FIX: Menggunakan 'required' untuk mengatasi peringatan nullability CS8618
        public required string UserId { get; set; }

        public DateTime CreatedTime { get; set; }

        // FIX: Menggunakan 'required'
        public required Address DeliveryAddress { get; set; }

        // FIX: Menggunakan sintaks inisialisasi collection yang disederhanakan (new())
        public List<Pizza> Pizzas { get; set; } = new();

        public double GetTotalPrice() => Pizzas.Sum(p => p.GetTotalPrice());

        public string GetFormattedTotalPrice() => GetTotalPrice().ToString("0.00");
    }
}
