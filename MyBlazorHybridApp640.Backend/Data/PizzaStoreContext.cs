using Microsoft.EntityFrameworkCore;
using MyBlazorHybridApp640.Shared.Models;

namespace MyBlazorHybridApp640.Backend.Data
{
    public class PizzaStoreContext : DbContext
    {
        public PizzaStoreContext(DbContextOptions<PizzaStoreContext> options)
            : base(options) { }

        public DbSet<PizzaSpecial> Specials => Set<PizzaSpecial>();
    }
}
