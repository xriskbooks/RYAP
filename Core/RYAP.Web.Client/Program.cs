using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using RYAP.Core;
using RYAP.Web.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddHttpClient<IJokeService, HttpJokeService>(client =>
    client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress));

builder.Services.AddHttpClient<IContactService, HttpContactService>(client =>
    client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress));

// The captain's log, kept in the browser.
builder.Services.AddScoped<LogBook>();

await builder.Build().RunAsync();
