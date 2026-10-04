using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Microsoft.Extensions.Configuration;
using Azure.Messaging.ServiceBus;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker.Extensions.ServiceBus;
using PriceMS.DTO;
using PriceMS.Transformer;
using System.Xml.Linq;
using Microsoft.AspNetCore.Http;

namespace PriceMS.Function;

public class PriceDBInsertFA
{
    private readonly ILogger<PriceDBInsertFA> _logger;
    private readonly ServiceBusReceiver _receiver;
    private readonly CosmosClient _cosmosClient;
    private readonly string databaseId;
    private readonly string containerId;

    public PriceDBInsertFA(ILogger<PriceDBInsertFA> logger, ServiceBusClient client, CosmosClient cosmosClient, IConfiguration configuration)
    {
        _logger = logger;
        _receiver = client.CreateReceiver("sbq-pl-a-001-02");
        _cosmosClient = cosmosClient;
        databaseId = configuration["CosmosDBDataBase"]!;
        containerId = configuration["CosmosDBContainer"]!;
    }

    [Function("PriceDBInsertFA")]
    public async Task insertToCosmosDB(
        [ServiceBusTrigger("sbq-pl-a-001-02", Connection ="ServiceBusConnectionString")]
        ServiceBusReceivedMessage message
    )
    {
        _logger.LogInformation("Message received from sbq-pl-a-001-02");
        XDocument document = XDocument.Parse(message.Body.ToString());

        string storeId = document.Root!.Element("Store")!.Element("ID")!.Value;
        string sku = document.Root!.Element("Item")!.Value;



        Price_Product_DTO cosmosRecord = new Price_Product_DTO
        {
            id = message.CorrelationId,
            rawPayload = message.Body.ToString(),
            recordType = message.ApplicationProperties["recordType"]?.ToString() ?? "",
            status = "Pending",
            retryCount = 0,
            batchNo = "",
            timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            markedForDelete = false,
            storeId = storeId,
            sku = sku
        };

        //cosmosDB
        try
        {
            var container = _cosmosClient.GetContainer(databaseId, containerId);
            await container.CreateItemAsync(cosmosRecord, new PartitionKey(cosmosRecord.id));
            _logger.LogInformation("Successfully inserted record in DB.");
        }
        catch(Exception ex)
        {
            _logger.LogError(ex.Message);
        }

    }
}