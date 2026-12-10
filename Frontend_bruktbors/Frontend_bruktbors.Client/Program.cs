using Frontend_bruktbors.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;


var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthenticationStateDeserialization();

// HttpClient mot API-et. Base-URL-en leses fra wwwroot/appsettings.json ("ApiBaseUrl").
string apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("ApiBaseUrl mangler i wwwroot/appsettings.json");

builder.Services.AddScoped(sp => new HttpClient(
    new TokenHandler(sp.GetRequiredService<AuthenticationStateProvider>())
        { InnerHandler = new HttpClientHandler() })
{
    BaseAddress = new Uri(apiBaseUrl)
});
await builder.Build().RunAsync();
