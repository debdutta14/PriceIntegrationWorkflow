using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Microsoft.Extensions.Configuration;
using Azure.Messaging.ServiceBus;
using Microsoft.Azure.Functions.Worker.Extensions.ServiceBus;
using PriceMs.DTO;

namespace PriceMS.Function;

public class PriceQueueTriggerFA
{
    private readonly ILogger<PriceQueueTriggerFA> _logger;
    private readonly ServiceBusReceiver _receiver;

    public PriceQueueTriggerFA(ILogger<PriceQueueTriggerFA> logger, ServiceBusClient client)
    {
        _logger = logger;
        _receiver = client.CreateReceiver("sbq-pl-a-001-01");
    }

    [Function("PriceQueueTriggerFA")]
    public async Task ConsumePriceMessage(
        [ServiceBusTrigger("sbq-pl-a-001-01", Connection ="ServiceBusConnectionString")]
        ServiceBusReceivedMessage message)
    {
        _logger.LogInformation("Received Message from Queue: {queueName}", "sbq-pl-a-001-01");

        if (message != null)
        {
            string messagePayload = message.Body.ToString();
            _logger.LogInformation("Message ID: {MessageId}", message.MessageId);
            _logger.LogInformation("Delivery Count: {DeliveryCount}", message.DeliveryCount);
            //_logger.LogInformation("Message: {message}", messagePayload);
        }
        else
        {
            _logger.LogError("Message Body is null");
        }

        List<InputDTO> priceDataList = JsonConvert.DeserializeObject<List<InputDTO>>(message!.Body.ToString()) ?? throw new NullReferenceException("Message Body can't be null.");

        //List<OutputDTO> transformedData = 



        await Task.CompletedTask;
    }
}