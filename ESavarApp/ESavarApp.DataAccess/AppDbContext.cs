using ESavarApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.DataAccess
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<CheckOutDB> CheckOuts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CheckOutDB>()
                .HasOne(c => c.BillingInfo)
                .WithMany()
                .HasForeignKey(c => c.BillingInfoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CheckOutDB>()
                .HasOne(c => c.ShippingInfo)
                .WithMany()
                .HasForeignKey(c => c.ShippingInfoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CheckOutDB>()
                .HasOne(c => c.PaymentInfo)
                .WithMany()
                .HasForeignKey(c => c.PaymentInfoId)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<Product> products { get; set; }

        public DbSet<Seller> Sellers { get; set; }

        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
    }
}
