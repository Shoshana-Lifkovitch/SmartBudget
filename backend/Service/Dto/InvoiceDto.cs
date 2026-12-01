using Microsoft.AspNetCore.Http;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Service.Dto
{
    public class InvoiceDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
           
            public string VendorName { get; set; }

            public decimal TotalAmount { get; set; }

            public string VatId { get; set; }

            public DateTime InvoiceDate { get; set; }

            public string InvoiceFilePath { get; set; }
            public int? CategoryId { get; set; }
            public bool RequiresManualMapping { get; set; }
            public string AiSuggestedCategory { get; set; }

    }
    }