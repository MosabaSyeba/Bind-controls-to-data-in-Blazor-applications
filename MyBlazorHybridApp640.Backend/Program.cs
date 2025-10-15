using Microsoft.EntityFrameworkCore;
using MyBlazorHybridApp640.Backend.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. SERVICES: Tambahkan dukungan untuk API Controllers
builder.Services.AddControllers();

// 2. Tambahkan Swagger (Untuk memastikan API terlihat)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Database context dengan SQLite
builder.Services.AddDbContext<PizzaStoreContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("PizzaConnection")
        ?? "Data Source=pizza.db"));

var app = builder.Build();

// 4. MIDDLEWARE: Konfigurasi Pipeline

if (app.Environment.IsDevelopment())
{
    // Middleware Swagger di Dev
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// WAJIB: Middleware untuk Routing (harus ada sebelum MapControllers)
app.UseRouting();

// WAJIB: Middleware untuk Authorization (jika digunakan)
app.UseAuthorization();

// 5. ENDPOINT: Mapping Controllers
app.MapControllers(); // <-- INI YANG MENGAKTIFKAN /api/PizzaSpecials

// 6. Database Seeding (Wajib di akhir)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PizzaStoreContext>();
    db.Database.EnsureCreated();
    SeedData.Initialize(db);
}

app.Run();
