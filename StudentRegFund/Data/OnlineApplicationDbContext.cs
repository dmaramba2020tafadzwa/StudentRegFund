using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentRegFund.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Data
{
    public class OnlineApplicationDbContext :  IdentityDbContext<ApplicationUser>
    {
        public OnlineApplicationDbContext(DbContextOptions<OnlineApplicationDbContext> options)
            :base(options)
        {

        }        
         public virtual DbSet<RequiredRegirationAmount> RequiredRegirationAmounts { get; set; }
        public virtual DbSet<Alert> Alerts { get; set; }
        public virtual DbSet<Duedate> Duedates { get; set; }
        public DbSet<FinancialStruggling> FinancialStrugglings { get; set; }
        public DbSet<LoanApplication> LoanApplications { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<FinancialInstitution> FinancialInstitutions { get; set; }
        public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }
        public virtual DbSet<PaymentCategory> PaymentCategories { get; set; }
       public virtual DbSet<PaymentRecord> PaymentRecords { get; set; }
        public virtual DbSet<TemporarySaving> TemporarySavings { get; set; }
        public virtual DbSet<Saving> Savings { get; set; }
        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<Transaction> Transactions { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
          //  //modelBuilder.Seed();
          //  modelBuilder.Entity<ApplicationUser>()
          //.HasOne<Student>()
          //  .WithOne()
          //  .HasForeignKey<ApplicationUser>(u => u.StudentId);
        }
    }
}
