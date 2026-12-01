using Microsoft.AspNetCore.Mvc;
using Service.Dto;
using Service.Interface;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Authorization;

namespace CarditCardProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // דורש Token לצורך גישה
    public class InvoicesController : ControllerBase
    {
        private readonly IInvoiceService _service;

        public InvoicesController(IInvoiceService service)
        {
            _service = service;
        }

        // 1. שליפת כל החשבוניות (כללי)
        [HttpGet]
        public async Task<ActionResult<List<InvoiceDto>>> Get()
        {
            var result = await _service.GetAll();
            return Ok(result);
        }

        // 2. שליפת חשבוניות לפי מזהה משתמש (זה מה שהיה חסר וגרם ל-404)
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<InvoiceDto>>> GetByUserId(int userId)
        {
            var allInvoices = await _service.GetAll();
            // סינון בשרת כדי להחזיר רק מה ששייך למשתמש
            var userInvoices = allInvoices.Where(i => i.UserId == userId).ToList();

            return Ok(userInvoices);
        }

        // 3. שליפת חשבונית בודדת לפי ID
        [HttpGet("{id}")]
        public async Task<ActionResult<InvoiceDto>> GetById(int id)
        {
            var result = await _service.GetById(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        // 4. סריקת חשבונית חדשה (AI)
        [HttpPost("scan")]
        public async Task<IActionResult> ScanInvoice(IFormFile file, [FromForm] int userId)
        {
            if (file == null || file.Length == 0) return BadRequest("No file uploaded");

            var resultDto = await _service.ScanInvoice(file, userId);

            if (resultDto == null) return StatusCode(500, "AI Analysis or Saving failed");

            return Ok(resultDto);
        }

        // 5. הוספת חשבונית ידנית
        [HttpPost]
        public async Task<ActionResult<InvoiceDto>> Post([FromBody] InvoiceDto dto)
        {
            if (dto == null) return BadRequest();
            var result = await _service.Add(dto);
            return Ok(result);
        }

        // 6. עדכון חשבונית קיימת (לצורך העריכה בטבלה)
        [HttpPut("{id}")]
        public async Task<ActionResult<InvoiceDto>> Put(int id, [FromBody] InvoiceDto dto)
        {
            var result = await _service.Update(id, dto);
            if (result == null) return NotFound($"Invoice with ID {id} not found");
            return Ok(result);
        }

        // 7. מחיקת חשבונית
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.Delete(id);
            if (!success) return BadRequest("שגיאה במחיקת החשבונית");
            return NoContent();
        }

        // 8. אישור קטגוריה ידני (במידה וה-AI לא זיהה)
        [HttpPost("confirm-category")]
        public async Task<IActionResult> ConfirmCategory(int invoiceId, int categoryId, int userId)
        {
            var result = await _service.FinalizeInvoiceCategory(invoiceId, categoryId, userId);
            if (result) return Ok(new { message = "החשבונית שויכה והתקציב עודכן בהצלחה" });
            return BadRequest("שגיאה באישור החשבונית");
        }
        [AllowAnonymous]
        [HttpGet("download/{id}")]
        public async Task<IActionResult> GetInvoiceFile(int id, [FromServices] IWebHostEnvironment env)
        {
            // 1. קבלת הנתונים (עם await!)
            var invoice = await _service.GetById(id);

            if (invoice == null || string.IsNullOrEmpty(invoice.InvoiceFilePath))
                return NotFound("לא נמצא נתיב לקובץ");

            // 2. הפיכת הנתיב היחסי לנתיב מלא בשרת
            // אם הקבצים שמורים בתוך wwwroot/invoices
            string webRootPath = env.WebRootPath;
            string fullPath = Path.Combine(webRootPath, invoice.InvoiceFilePath.TrimStart('~', '/'));

            // 3. בדיקה שהקובץ קיים פיזית
            if (!System.IO.File.Exists(fullPath))
                return NotFound($"הקובץ לא נמצא בנתיב: {fullPath}");

            // 4. קריאת הקובץ והחזרתו
            var fileBytes = await System.IO.File.ReadAllBytesAsync(fullPath);

            // זיהוי סוג הקובץ (Content Type)
            string contentType = fullPath.EndsWith(".pdf") ? "application/pdf" : "image/jpeg";

            return File(fileBytes, contentType, Path.GetFileName(fullPath));
        }
    }
}