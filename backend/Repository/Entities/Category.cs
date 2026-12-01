using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Entities
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } // e.g., "Food", "Clothing"

        public string ColorHex { get; set; } // e.g., "#FF5733" for UI

        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
        public virtual ICollection<Expense> Expenses { get; set; }
        public virtual ICollection<MonthlyBudget> MonthlyBudgets { get; set; }
    }
}
