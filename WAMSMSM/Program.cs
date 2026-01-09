using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WAMSMSM;
using WAMSMSM.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HttpClient for API calls
// If running in development, you may need to configure the API base address
var apiBaseAddress = builder.Configuration["ApiBaseAddress"] ?? "http://localhost:5079";
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseAddress) });

builder.Services.AddScoped<ValueModelService>();

await builder.Build().RunAsync();
