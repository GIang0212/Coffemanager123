namespace CoffeManager.Data
{
    using CoffeManager.Models;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;

    public class CafeDbContext : DbContext
    {
        public CafeDbContext(DbContextOptions<CafeDbContext> options) : base(options) { }

        public DbSet<Branch> Branches { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<CafeTable> CafeTables { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<Invoice> Invoices { get; set; }

        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<InventoryTransaction> InventoryTransactions { get; set; }

        public DbSet<Expense> Expenses { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
