using Banking.Notification.Api.Domain.Entities;

namespace Banking.Notification.Api.Application.Interfaces
{
    public interface IDatabaseService
    {
        Task<List<NotificationEntity>> GetAllAsync();
        Task<bool> AddAsync(NotificationEntity notification);
    }
}
