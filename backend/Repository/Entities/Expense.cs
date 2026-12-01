using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Entities
{
    public class Expense
    {
        [Key]
        public int Id { get; set; }

        // קישור לחשבונית - מכאן נדע את שם החנות, הח"פ והקובץ
        public int? InvoiceId { get; set; }
        [ForeignKey("InvoiceId")]
        public virtual Invoice SourceInvoice { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        // סיווג סופי
        public int? CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }
        public decimal FinalAmount { get; set; } // כמה באמת ירד מהתקציב
        public DateTime TransactionDate { get; set; } // מתי זה נספר בתקציב

        public string UserNote { get; set; }
        public bool IsAutoCategorized { get; set; } = true;
        public string RawCategoryFromApi { get; set; }
    }
}