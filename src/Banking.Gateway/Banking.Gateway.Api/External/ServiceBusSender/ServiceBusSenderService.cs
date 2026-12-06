using Azure.Messaging.ServiceBus;
using Banking.Gateway.Api.Application.External.ServiceBusSender;
using System.Text.Json;

namespace Banking.Gateway.Api.External.ServiceBusSender
{
    public class ServiceBusSenderService : IServiceBusSenderService
    {
        private readonly ServiceBusClient _client;
        private readonly string _topicName;

        public ServiceBusSenderService(IConfiguration configuration)
        {
            _client = new ServiceBusClient(configuration["SERVICEBUSCONSTR"]);
            _topicName = configuration["SERVICEBUSTOPIC"];
        }

        public async Task ExecuteEvents(object eventModel, string subscription)
        {
            await using var sender = _client.CreateSender(_topicName);
            string messageBody = JsonSerializer.Serialize(eventModel);

            ServiceBusMessage message = new ServiceBusMessage(messageBody);
            message.ContentType = "application/json";
            message.Subject = subscription;

            await sender.SendMessageAsync(message);
        }
    }
}
