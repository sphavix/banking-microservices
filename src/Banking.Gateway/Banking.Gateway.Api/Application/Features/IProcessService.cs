using Banking.Gateway.Api.Application.Models;

namespace Banking.Gateway.Api.Application.Features
{
    public interface IProcessService
    {
        Task Execute(EndpointModel model);
    }
}