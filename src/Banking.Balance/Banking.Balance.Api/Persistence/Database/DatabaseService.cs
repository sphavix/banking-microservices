using Banking.Balance.Api.Application.Interfaces;
using Banking.Balance.Api.Domain.Entities.Balance;
using Microsoft.EntityFrameworkCore;

namespace Banking.Balance.Api.Persistence.Database
{
    public class DatabaseService : DbContext, IDatabaseService
    {
        public DatabaseService(DbContextOptions<DatabaseService> options) : base(options)
        {
        }

        public DbSet<BalanceEntity> Balance { get; set; }

        public async Task<bool> SaveAsync()
        {
            return await base.SaveChangesAsync() > 0;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
