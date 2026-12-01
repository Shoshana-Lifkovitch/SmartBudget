using Microsoft.EntityFrameworkCore;
using Repository.Entities;

namespace Repository.interfaces
{
    public interface IContext
    {
        DbSet<User> Users { get; }
        DbSet<Alert> Alerts { get; }
        DbSet<Category> Categories { get; }
        DbSet<Expense> Expenses { get; }
        DbSet<Invoice> Invoices { get; }
        DbSet<MonthlyBudget> MonthlyBudgets { get; }
        DbSet<VendorRule> VendorRules { get; }
        DbSet<DefaultCategory> DefaultCategories { get; }

        void save();
    }
}