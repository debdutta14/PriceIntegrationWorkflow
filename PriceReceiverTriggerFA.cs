using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Microsoft.Extensions.Configuration;
// using Microsoft.Azure.Cosmos.Linq;
using Azure.Messaging.ServiceBus;


//using PriceMs.DTO;
using PriceMS.Transformer;

namespace PriceMS.Function;

public class PriceReceiverTriggerFA
{
    private readonly ILogger<PriceReceiverTriggerFA> _logger;
    private readonly IPriceTransFormerService _priceTransFormerService;
    private readonly ServiceBusSender _sender;

    public PriceReceiverTriggerFA(ILogger<PriceReceiverTriggerFA> logger, IPriceTransFormerService priceTransFormerService, ServiceBusClient client)
    {
        _logger = logger;
        _priceTransFormerService = priceTransFormerService;
        _sender = client.CreateSender("sbq-pl-a-001-01");
    }

    [Function("PriceReceiverTriggerFA")]
    public async Task<HttpResponseData> PriceMSInputAdaptor([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData req)
    {
        if (req.Body == null)
        {
            var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
            await badResponse.WriteAsJsonAsync("Request or Request Body can't be null.");
        }

        string? reqPayload = await req.ReadAsStringAsync();
        //List<InputDTO>? inputPayload = JsonConvert.DeserializeObject<List<InputDTO>>(reqPayload!);

        HttpResponseData response;
        try
        {
            ServiceBusMessage message = new ServiceBusMessage(reqPayload);
            await _sender.SendMessageAsync(message);
            response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync("Message Send Successfully");
            return response;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception.Message);
        }
        response = req.CreateResponse(HttpStatusCode.BadRequest);
        await response.WriteAsJsonAsync("Not able to send the message to the queue");
        return response;
    }
}