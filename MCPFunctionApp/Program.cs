using MCPFunctionApp;
using MCPFunctionApp.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices(services =>
    {
        // Bypass local self-signed dev certificate validation errors for https://localhost:7022
        services.AddSingleton<HttpClient>(sp =>
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };
            return new HttpClient(handler);
        });

        services.AddSingleton<StudentApiService>();
    })
    .Build();

host.Run();