using MyBlazorHybridApp640.Shared.Models;

namespace MyBlazorHybridApp640.Backend.Data
{
    public static class SeedData
    {
        public static void Initialize(PizzaStoreContext context)
        {
            if (context.Specials.Any()) return;

            context.Specials.AddRange(
                // PERBAIKAN: Tambahkan path 'img/pizzas/' di depan nama file.
                new PizzaSpecial { Name = "THE BACONATORIZOR", Description = "It has EVERY kind of bacon", BasePrice = 11.99, ImageUrl = "img/pizzas/bacon.jpg" },
                new PizzaSpecial { Name = "BUFFALO CHICKEN", Description = "Spicy chicken, hot sauce and bleu cheese", BasePrice = 12.75, ImageUrl = "img/pizzas/meaty.jpg" },
                new PizzaSpecial { Name = "VEGGIE DELIGHT", Description = "It's like salad, but on a pizza", BasePrice = 11.5, ImageUrl = "img/pizzas/salad.jpg" },
                new PizzaSpecial { Name = "MARGHERITA", Description = "Traditional Italian pizza with tomatoes and basil", BasePrice = 9.99, ImageUrl = "img/pizzas/margherita.jpg" },
                new PizzaSpecial { Name = "CLASSIC PEPPERONI", Description = "It's the pizza you grew up with!", BasePrice = 10.5, ImageUrl = "img/pizzas/pepperoni.jpg" }
            );


            context.SaveChanges();
        }
    }
}