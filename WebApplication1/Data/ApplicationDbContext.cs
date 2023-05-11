using Coopzakat.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;


namespace WebApplication1.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<UserInfo> UserInfos { get; set; }


        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Transaction>()
               .HasOne(d => d.SenderBankAccount)
               .WithMany(ds => ds.TransactionsSent)
               .HasForeignKey(ds => ds.SenderBankAccountId);

            builder.Entity<Transaction>()
                .HasOne(s => s.ReceiverBankAccount)
                .WithMany(ds => ds.TransactionsReceived)
                .HasForeignKey(ds => ds.ReceiverBankAccountId);


            builder.Entity<User>()
                  .HasMany(pt => pt.Donations)
                  .WithOne(pt => pt.user)
                  .HasForeignKey(pt => pt.UserId)
                  .OnDelete(DeleteBehavior.Cascade);


            builder.Entity<User>()
                   .HasMany(pt => pt.BankAccounts)
                   .WithOne(pt => pt.User)
                   .HasForeignKey(pt => pt.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<UserInfo>()
            .HasOne(d => d.Donation)
            .WithOne(b=>b.userInfo)
            .HasForeignKey<Donation>(u => u.userInfoId);


            base.OnModelCreating(builder);
            
        }
       
    }
}

