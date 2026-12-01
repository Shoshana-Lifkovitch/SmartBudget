using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public bool IsAdmin { get; set; } = false;

        [Required]
        public string PasswordHash { get; set; }

        public string Name { get; set; }

        // הכנסה ברירת מחדל
        [Column(TypeName = "decimal(18,2)")]
        public decimal MonthlyIncome { get; set; }
        public bool HasEmailIntegration { get; set; } = false;
        public string? EmailHost { get; set; } // הוספת ?
        public int EmailPort { get; set; } = 993;
        public string? EmailAppPassword { get; set; } // הוספת ?
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // קשרים לטבלאות אחרות
        public virtual ICollection<Category> Categories { get; set; }
        public virtual ICollection<Expense> Expenses { get; set; }
        public virtual ICollection<Alert> Alerts { get; set; }
    }
}
