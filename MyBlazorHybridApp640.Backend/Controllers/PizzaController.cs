using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBlazorHybridApp640.Backend.Data;
using MyBlazorHybridApp640.Shared.Models;

namespace MyBlazorHybridApp640.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Route ini akan menjadi "api/Pizza"
    public class PizzaController : ControllerBase
    {
        private readonly PizzaStoreContext _context;
        public PizzaController(PizzaStoreContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PizzaSpecial>>> GetSpecials()
        {
            // Mengambil daftar spesial pizza dari database
            return await _context.Specials.OrderBy(p => p.BasePrice).ToListAsync();
        }
    }
}
