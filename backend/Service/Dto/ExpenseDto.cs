using Repository.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Dto
{
    public class ExpenseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int? InvoiceId { get; set; }

        public string? VendorName { get; set; }   // <--- השם שחולץ מהחשבונית
        public string? CategoryName { get; set; } // <--- השם שחולץ מהקטגוריה
        public int? CategoryId { get; set; }

        public decimal FinalAmount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string UserNote { get; set; }
        public bool IsAutoCategorized { get; set; }
    }
}
