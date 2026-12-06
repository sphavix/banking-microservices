using Banking.Transfer.Api.Application.Interfaces;
using Banking.Transfer.Api.Domain.Entities.Transfers;
using Microsoft.EntityFrameworkCore;

namespace Banking.Transfer.Api.Persistence.Database
{
    public class DatabaseService : DbContext, IDatabaseService
    {
        public DatabaseService(DbContextOptions<DatabaseService> options) : base(options)
        {
        }

        public DbSet<TransferEntity> Transfer { get; set; }

        public async Task<bool> SaveAsync()
        {
            return await SaveChangesAsync() > 0;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
