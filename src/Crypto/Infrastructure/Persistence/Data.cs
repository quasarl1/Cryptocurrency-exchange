using CryptoExchange.Data.Configurations;
using CryptoExchange.Events;
using CryptoExchange.Models;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
namespace CryptoExchange.Data
{
    public class DataBase : DbContext
    {

        public DataBase(DbContextOptions<DataBase> options) : base(options){}
        public DbSet<User> users {get;set;}
        public DbSet<Account> accounts {get;set;}
        public DbSet<AuthUser> authUsers {get;set;}
        public DbSet<UserAuditLogs> logs {get;set;}
        public DbSet<OutboxMessage> outboxMessages {get;set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        
            modelBuilder.ApplyConfiguration(new AuthUserConfiguration());
            modelBuilder.ApplyConfiguration(new OutBoxConfiguration());
            modelBuilder.ApplyConfiguration(new AuditConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
        }
    }
}