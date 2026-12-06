using Banking.Transfer.Api.Domain.Entities.Transfers;
using Microsoft.EntityFrameworkCore;

namespace Banking.Transfer.Api.Application.Interfaces
{
    public interface IDatabaseService
    {
        DbSet<TransferEntity> Transfer { get; set; }

        Task<bool> SaveAsync();
    }
}
