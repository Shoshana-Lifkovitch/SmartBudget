using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Repository.Entities
{
    public class VendorRule
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }
        public string VatId { get; set; }

        // זה השדה שצריך להיות המספר (ה-ID)
        public int? MappedCategoryId { get; set; }

        // וזה ה-Navigation Property (האובייקט המקושר)
        [ForeignKey("MappedCategoryId")]
        public virtual Category MappedCategory { get; set; }

        public int UserId { get; set; }
    }
    
}
