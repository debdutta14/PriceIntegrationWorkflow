using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PriceMS.Transformer;
using Microsoft.Extensions.Azure; //Important
using Microsoft.Extensions.Configuration;

var builder = FunctionsApplication.CreateBuilder(args);

string connectionString = builder.Configuration["ServiceBusConnectionString"] ?? throw new InvalidOperationException("Serive Bus Connection String Unavailable");

builder.Services.AddAzureClients(clientBuilder => 
    clientBuilder.AddServiceBusClient(connectionString)
);

builder.Services.AddScoped<IPriceTransFormerService,PriceTransformerService>();

builder.Build().Run();
