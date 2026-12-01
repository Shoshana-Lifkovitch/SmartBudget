using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Entities
{
    public class Invoice
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public virtual User User { get; set; }
        public string? InvoiceNumber { get; set; } // מספר החשבונית (למשל: "10234")

        // נתונים "קשיחים" מהנייר
        public string? VendorName { get; set; }
        public string? VatId { get; set; } // ח.פ
        public decimal TotalAmount { get; set; }
        public DateTime InvoiceDate { get; set; }

        // נתונים טכניים
        public string? InvoiceFilePath { get; set; } // הקובץ עצמו
         // למניעת כפילות מיילים
    }
}
