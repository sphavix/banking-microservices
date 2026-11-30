using Banking.Balance.Api.Domain.Entities.Balance;
using Microsoft.EntityFrameworkCore;

namespace Banking.Balance.Api.Application.Interfaces
{
    public interface IDatabaseService
    {
       DbSet<BalanceEntity> Balance { get; set; }

        Task<bool> SaveAsync();
    }
}
