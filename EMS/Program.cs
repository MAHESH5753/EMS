using EMS;
using EMS.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Register HttpClient configured to call the API.

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7083/")
});
//
// Register Services
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<EmployeeService>();
//

await builder.Build().RunAsync();
