namespace Banking.Gateway.Api.Application.External.ServiceBusSender
{
    public interface IServiceBusSenderService
    {
        Task ExecuteEvents(object eventModel, string subscription);
    }
}
