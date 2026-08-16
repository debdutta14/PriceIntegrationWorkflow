using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Microsoft.Extensions.Configuration;
using Azure.Messaging.ServiceBus;
using Microsoft.Azure.Functions.Worker.Extensions.ServiceBus;
using PriceMS.DTO;
using PriceMS.Transformer;
using System.Xml.Linq;

namespace PriceMS.Function;

public class PriceQueueTriggerFA
{
    private readonly ILogger<PriceQueueTriggerFA> _logger;
    private readonly IPriceTransFormerService _priceTransFormerService;
    private readonly ServiceBusReceiver _receiver;
    private readonly ServiceBusSender _sender;

    public PriceQueueTriggerFA(ILogger<PriceQueueTriggerFA> logger, IPriceTransFormerService priceTransFormerService, ServiceBusClient client)
    {
        _logger = logger;
        _priceTransFormerService = priceTransFormerService;
        _receiver = client.CreateReceiver("sbq-pl-a-001-01");
        _sender = client.CreateSender("");
        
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

        List<XElement> transformedPayload = _priceTransFormerService.TransformPricePayload(priceDataList);

        // foreach(XElement payload in transformedPayload)
        // {
        //     _logger.LogInformation(payload.ToString());
        // }





        await Task.CompletedTask;
    }
}