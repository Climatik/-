using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace Обувь.EF_model
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=EFmodel")
        {
        }

        public virtual DbSet<Category> Category { get; set; }
        public virtual DbSet<Manufactory> Manufactory { get; set; }
        public virtual DbSet<Order> Order { get; set; }
        public virtual DbSet<OrderDetail> OrderDetail { get; set; }
        public virtual DbSet<Pickpoint> Pickpoint { get; set; }
        public virtual DbSet<Product1> Product1 { get; set; }
        public virtual DbSet<Provider> Provider { get; set; }
        public virtual DbSet<Role> Role { get; set; }
        public virtual DbSet<Status> Status { get; set; }
        public virtual DbSet<sysdiagrams> sysdiagrams { get; set; }
        public virtual DbSet<Unit> Unit { get; set; }
        public virtual DbSet<User> User { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
                .HasMany(e => e.Product1)
                .WithRequired(e => e.Category)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Manufactory>()
                .HasMany(e => e.Product1)
                .WithRequired(e => e.Manufactory)
                .HasForeignKey(e => e.ManufaactoryID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Order>()
                .HasMany(e => e.OrderDetail)
                .WithRequired(e => e.Order)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Pickpoint>()
                .HasMany(e => e.Order)
                .WithRequired(e => e.Pickpoint)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Product1>()
                .Property(e => e.Cost)
                .HasPrecision(19, 4);

            modelBuilder.Entity<Product1>()
                .Property(e => e.Sale)
                .HasPrecision(4, 2);

            modelBuilder.Entity<Product1>()
                .Property(e => e.Stock)
                .HasPrecision(6, 2);

            modelBuilder.Entity<Product1>()
                .HasMany(e => e.OrderDetail)
                .WithRequired(e => e.Product1)
                .HasForeignKey(e => e.ProductID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Provider>()
                .HasMany(e => e.Product1)
                .WithRequired(e => e.Provider)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Role>()
                .HasMany(e => e.User)
                .WithRequired(e => e.Role)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Status>()
                .HasMany(e => e.Order)
                .WithRequired(e => e.Status)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Unit>()
                .HasMany(e => e.Product1)
                .WithRequired(e => e.Unit)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<User>()
                .HasMany(e => e.Order)
                .WithRequired(e => e.User)
                .WillCascadeOnDelete(false);
        }
    }
}
