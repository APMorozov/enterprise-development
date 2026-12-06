using Blazorise;
using Blazorise.Bootstrap5;
using Blazorise.Icons.FontAwesome;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using DryCleaner.Wasm;
using DryCleaner.Wasm.Api;
using DryCleaner.Wasm.Auth;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddSingleton<ClientAuthenticationStateProvider>();
builder.Services.AddSingleton<AuthenticationStateProvider>(services =>
    services.GetRequiredService<ClientAuthenticationStateProvider>());
builder.Services.AddSingleton<BearerTokenHandler>();
builder.Services.AddSingleton(services =>
    new HttpClient(services.GetRequiredService<BearerTokenHandler>()));
builder.Services.AddSingleton<DryCleanerApiWrapper>();

builder.Services.AddBlazorise(options => options.Immediate = true)
    .AddBootstrap5Providers()
    .AddFontAwesomeIcons();

await builder.Build().RunAsync();
