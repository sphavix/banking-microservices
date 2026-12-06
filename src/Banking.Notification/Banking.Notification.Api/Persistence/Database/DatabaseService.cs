using Banking.Notification.Api.Application.Interfaces;
using Microsoft.Azure.Cosmos;

namespace Banking.Notification.Api.Persistence.Database
{
    public class DatabaseService : IDatabaseService
    {
        private readonly CosmosClient cosmosClient;
        private readonly Container container;

        public DatabaseService(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("CosmosDb");
            cosmosClient = new CosmosClient(connectionString);
            var databaseName = configuration["CosmosDb:DatabaseName"];
            var containerName = configuration["CosmosDb:ContainerName"];
            container = cosmosClient.GetContainer(databaseName, containerName);
        }
    }
}
