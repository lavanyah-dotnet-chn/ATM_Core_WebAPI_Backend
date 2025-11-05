using System.Collections.Generic;
using System.Security.Principal;
using System.Transactions;
using ATM_Core_WebAPI_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace ATM_Core_WebAPI_Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<Models.Transaction> Transactions { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<Account>().HasIndex(a => a.AccountNumber).IsUnique();

        //    modelBuilder
        //        .Entity<Account>()
        //        .Property(a => a.CreatedDate)
        //        .HasDefaultValueSql("GETUTCDATE()");

        //    base.OnModelCreating(modelBuilder);
    }
}