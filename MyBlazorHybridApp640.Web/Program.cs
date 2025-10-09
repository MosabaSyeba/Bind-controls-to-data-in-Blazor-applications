using MyBlazorHybridApp640.Shared.Services;
using MyBlazorHybridApp640.Web.Components;
using MyBlazorHybridApp640.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents(); 
builder.Services.AddSingleton<IFormFactor, FormFactor>();

var app = builder.Build();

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
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode() 
    .AddAdditionalAssemblies(
        typeof(MyBlazorHybridApp640.Shared._Imports).Assembly
    );

app.Run();
