using System;
using System.Collections.Generic;

// FIX 1: Ganti namespace lama ke namespace yang konsisten dengan proyek Anda
namespace MyBlazorHybridApp640.Shared.Models
{
    /// <summary>
    /// Represents an Order with its current status, calculated based on the time since creation.
    /// </summary>
    public class OrderWithStatus
    {
        public readonly static TimeSpan PreparationDuration = TimeSpan.FromSeconds(10);
        public readonly static TimeSpan DeliveryDuration = TimeSpan.FromMinutes(1); // Unrealistic, but more interesting to watch

        // FIX 2: Menggunakan 'required' untuk mengatasi peringatan nullability CS8618
        // Kelas Order sudah diimpor karena kita berada di namespace yang sama.
        public required Order Order { get; set; }

        // FIX 3: Menggunakan 'required' atau mendeklarasikan sebagai nullable string
        public required string StatusText { get; set; }

        public bool IsDelivered => StatusText == "Delivered";

        public static OrderWithStatus FromOrder(Order order)
        {
            // To simulate a real backend process, we fake status updates based on the amount
            // of time since the order was placed
            string statusText;
            var dispatchTime = order.CreatedTime.Add(PreparationDuration);

            if (DateTime.Now < dispatchTime)
            {
                statusText = "Preparing";
            }
            else if (DateTime.Now < dispatchTime + DeliveryDuration)
            {
                statusText = "Out for delivery";
            }
            else
            {
                statusText = "Delivered";
            }

            return new OrderWithStatus
            {
                Order = order,
                StatusText = statusText
            };
        }
    }
}
