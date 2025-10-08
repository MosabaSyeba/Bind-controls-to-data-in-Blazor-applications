using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MyBlazorHybridApp640.Shared.Services;
using MyBlazorHybridApp640.Web.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Add device-specific services used by the MyBlazorHybridApp640.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();

await builder.Build().RunAsync();
