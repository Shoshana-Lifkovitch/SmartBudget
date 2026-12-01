using Service.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Interface
{
    public interface IInvoiceService
    {

            // CRUD רגיל
            Task<List<InvoiceDto>> GetAll();
            Task<InvoiceDto> GetById(int id);
            Task<InvoiceDto> Add(InvoiceDto invoice);
            Task<InvoiceDto> Update(int id, InvoiceDto invoice);
            Task<bool> Delete(int id);
        // בתוך הקובץ IInvoiceService.cs
            Task<InvoiceDto> ScanInvoice(IFormFile file, int userId);
        // סריקת חשבונית מהקובץ

        Task<bool> FinalizeInvoiceCategory(int invoiceId, int categoryId, int userId);
            // שמירת הקובץ בשרת
            string SaveFile(IFormFile file);
    }
}

