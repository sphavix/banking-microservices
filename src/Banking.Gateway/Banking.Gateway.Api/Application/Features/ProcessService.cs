using Banking.Gateway.Api.Application.External.ServiceBusSender;
using Banking.Gateway.Api.Application.Models;
using Banking.Gateway.Api.Domain.Constants;

namespace Banking.Gateway.Api.Application.Features
{
    public class ProcessService(IServiceBusSenderService serviceBusSenderService) : IProcessService
    {
        private readonly IServiceBusSenderService _serviceBusSenderService = serviceBusSenderService;

        public async Task Execute(EndpointModel model)
        {
            var eventModel = new
            {
                CorrelationId = Guid.NewGuid().ToString(),
                Amount = model.Amount,
                SourceAccount = model.SourceAccount,
                DestinationAccount = model.DestinationAccount
            };

            await _serviceBusSenderService.ExecuteEvents(eventModel, SendSubscriptionConstants.TRANSACTION_INITIATED); // Send the event to the Service Bus with the specified subscription
        }
    }
}
