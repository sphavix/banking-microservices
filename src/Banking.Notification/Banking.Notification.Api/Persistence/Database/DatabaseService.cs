using Banking.Notification.Api.Application.Interfaces;
using Banking.Notification.Api.Domain.Entities;
using Microsoft.Azure.Cosmos;

namespace Banking.Notification.Api.Persistence.Database
{
    public class DatabaseService : IDatabaseService
    {
        private readonly CosmosClient cosmosClient;
        private readonly Container container;

        public DatabaseService(IConfiguration configuration)
        {
            var connectionString = configuration["NOTIFICATION_DB_CONNECTION_STRING"];
            var databaseName = configuration["NOTIFICATION_DB_NAME"];
            var containerName = configuration["NOTIFICATION_DB_CONTAINER_NAME"];

            cosmosClient = new CosmosClient(connectionString);
            container = cosmosClient.GetContainer(databaseName, containerName);
        }

        public async Task<bool> AddAsync(NotificationEntity notification)
        {
            notification.Id = Guid.NewGuid().ToString();
            notification.NotificationDate = DateTime.UtcNow;

            var response = await container.CreateItemAsync(notification, new PartitionKey(notification.CorrelationId));
            if(response.StatusCode == System.Net.HttpStatusCode.Created)
            {
                return true;
            }
            return false;
        }

        public async Task<List<NotificationEntity>> GetAllAsync()
        {
            var notifications = container.GetItemQueryIterator<NotificationEntity>("SELECT * FROM c"); // Create a query iterator to retrieve all items from the container
            var results = new List<NotificationEntity>();

            while(notifications.HasMoreResults) // Check if there are more results to read
            {
                var response = await notifications.ReadNextAsync(); // Read the next page of results
                results.AddRange(response); // Add the retrieved items to the results list
            }

            return results;
        }
    }
}
