using Repository.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class MonthlyBudget
{
    [Key]
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CategoryId { get; set; }

    public int Month { get; set; }
    public int Year { get; set; }

[Column(TypeName = "decimal(18,2)")]
public decimal CalculatedAmount { get; set; } // הסכום המחושב עד כה (למשל 800)
    public decimal BudgetLimit { get; set; } // היעד (למשל 1000)

    // זה השדה שאת מחפשת!
    public decimal TotalSpentSoFar { get; set; }
    public virtual User User { get; set; }
     
}