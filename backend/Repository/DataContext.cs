using Microsoft.EntityFrameworkCore;
using Repository.Entities;
using Repository.interfaces;

public class DataContext : DbContext, IContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options) { }

    // אלו הטבלאות האמיתיות ב-SQL
    public DbSet<User> Users { get; set; }
    public DbSet<Alert> Alerts { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<MonthlyBudget> MonthlyBudgets { get; set; }
    public DbSet<VendorRule> VendorRules { get; set; }
    public DbSet<DefaultCategory> DefaultCategories { get; set; }

    // מימוש הממשק - הופך את ה-DbSet לזמין עבור ה-Repositories
    DbSet<User> IContext.Users => Users;
    DbSet<Alert> IContext.Alerts => Alerts;
    DbSet<DefaultCategory> IContext.DefaultCategories => DefaultCategories;
    DbSet<Category> IContext.Categories => Categories;
    DbSet<Expense> IContext.Expenses => Expenses;
    DbSet<Invoice> IContext.Invoices => Invoices;
    DbSet<MonthlyBudget> IContext.MonthlyBudgets => MonthlyBudgets;
    DbSet<VendorRule> IContext.VendorRules => VendorRules;

    public void save() => SaveChanges();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // כאן נשאר הקוד של ה-Decimal שכתבת קודם
        modelBuilder.Entity<User>().Property(u => u.MonthlyIncome).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Expense>().Property(e => e.FinalAmount).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Invoice>().Property(i => i.TotalAmount).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<MonthlyBudget>().Property(m => m.BudgetLimit).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<MonthlyBudget>().Property(m => m.TotalSpentSoFar).HasColumnType("decimal(18,2)");

    
        base.OnModelCreating(modelBuilder);

       
        // פתרון ה-UserId1 והקשרים הכפולים:
        // אנחנו מגדירים במפורש את הקשר כדי ש-EF לא ימציא עמודות חדשות
        modelBuilder.Entity<Expense>()
            .HasOne(e => e.User)
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.NoAction); // מונע את הלולאה במחיקה

        modelBuilder.Entity<MonthlyBudget>()
            .HasOne(m => m.User)
            .WithMany()
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.NoAction); // מונע את הלולאה במחיקה

        // אם יש קשר בין Invoice ל-User, גם אותו כדאי להגדיר כ-NoAction
        modelBuilder.Entity<Invoice>()
            .HasOne(i => i.User)
            .WithMany()
            .HasForeignKey(i => i.UserId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
