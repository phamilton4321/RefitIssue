using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Refit;
using Refit.Sdk;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

var apiServerUri = new Uri(builder.HostEnvironment.BaseAddress);
builder.Services.AddRefitGeneratedClient<ICommonRepo>()
    .ConfigureHttpClient(c => c.BaseAddress = apiServerUri);

await builder.Build().RunAsync();