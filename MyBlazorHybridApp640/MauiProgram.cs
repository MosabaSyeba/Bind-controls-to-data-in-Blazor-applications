using Microsoft.Extensions.Logging;
using MyBlazorHybridApp640.Services;
using MyBlazorHybridApp640.Shared.Services;
// WAJIB 1: Agar kelas Pizza/Order terbaca
using MyBlazorHybridApp640.Shared.Models;
// WAJIB 2: Untuk memastikan semua metode ekstensi Blazor Hybrid/MAUI diimpor
using Microsoft.AspNetCore.Components.WebView.Maui;


namespace MyBlazorHybridApp640
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            // Add device-specific services used by the MyBlazorHybridApp640.Shared project
            builder.Services.AddSingleton<IFormFactor, FormFactor>();

            // FIX: Kita hanya memanggil AddMauiBlazorWebView()
            // dan mengandalkan ProjectReference (yang sudah ada di .csproj) 
            // untuk memuat konten statis. Menghindari AddAdditionalContentAssemblies 
            // yang menimbulkan error pada versi Anda.
            builder.Services.AddMauiBlazorWebView();


#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
