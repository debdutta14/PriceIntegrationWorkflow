using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PriceMS.Transformer;
using Microsoft.Extensions.Azure; //Important
using Microsoft.Extensions.Configuration;
using Microsoft.Azure.Cosmos;

var builder = FunctionsApplication.CreateBuilder(args);

string SBconnectionString = builder.Configuration["ServiceBusConnectionString"] ?? throw new InvalidOperationException("Serive Bus Connection String Unavailable");
string DBconnectionString = builder.Configuration["CosmosDBConnectionString"] ?? throw new InvalidOperationException("CosmosDb connection string is missing");

builder.Services.AddAzureClients(clientBuilder => 
    clientBuilder.AddServiceBusClient(SBconnectionString)
);

builder.Services.AddSingleton<CosmosClient>(_ =>
    new CosmosClient(DBconnectionString));

builder.Services.AddScoped<IPriceTransFormerService,PriceTransformerService>();

builder.Build().Run();
