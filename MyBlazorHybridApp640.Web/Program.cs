using Microsoft.EntityFrameworkCore;
using MyBlazorHybridApp640.Backend.Data;
using MyBlazorHybridApp640.Shared.Services;
using MyBlazorHybridApp640.Web.Components;
using MyBlazorHybridApp640.Web.Services;
using System.Net.Http;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// --- 1. SERVICE CONTROLLERS DAN DATABASE ---
builder.Services.AddControllers();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddSingleton<IFormFactor, FormFactor>();

// Tambahkan DbContext
builder.Services.AddDbContext<PizzaStoreContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("PizzaConnection")
        ?? "Data Source=pizza.db"));

// HttpClient Configuration
var baseAddress = "https://localhost:7230/";
#if ANDROID
    baseAddress = "https://10.0.2.2:7230/";
#endif
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(baseAddress)
});

// --- 2. BUILD APP ---
var app = builder.Build();

// --- 3. MIDDLEWARE (Urutan Anti-forgery DIPERBAIKI) ---
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

// 1. Panggil Routing
app.UseRouting();
// 2. Panggil Authorization
app.UseAuthorization();
// 3. Panggil Antiforgery (Posisi yang Benar)
app.UseAntiforgery();

// 4. Konfigurasi File Statis (WAJIB untuk gambar di proyek Shared)
app.UseStaticFiles(); // Untuk wwwroot lokal (MyBlazorHybridApp640.Web)

// Konfigurasi File Provider untuk aset yang disematkan (dari MyBlazorHybridApp640.Shared)

// --- OPSI A: Coba Path Standard (Paling Umum) ---
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new EmbeddedFileProvider(
        typeof(MyBlazorHybridApp640.Shared._Imports).Assembly,
        "MyBlazorHybridApp640.Shared.wwwroot")
});


// --- 4. ENDPOINTS ---
app.MapControllers();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(
        typeof(MyBlazorHybridApp640.Shared._Imports).Assembly,
        typeof(MyBlazorHybridApp640.Web.Client._Imports).Assembly
    );

// --- 5. DATABASE SEEDING ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PizzaStoreContext>();
    db.Database.EnsureCreated();
    SeedData.Initialize(db);
}

app.Run();
