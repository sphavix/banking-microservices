using Banking.Transaction.Api.Domain.Entities.Transaction;
using Microsoft.EntityFrameworkCore;

namespace Banking.Transaction.Api.Application.Interfaces
{
    public interface IDatabaseService
    {
        DbSet<TransactionEntity> Transaction { get; set; }
        Task<bool> SaveAsync();
    }
}
