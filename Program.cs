using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WhiteKeyNamesTrainer;
using WhiteKeyNamesTrainer.Services;
using Radzen;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Radzen services
builder.Services.AddRadzenComponents();

// App services
builder.Services.AddScoped<WhiteKeyService>();
builder.Services.AddScoped<MidiInteropService>();

await builder.Build().RunAsync();
