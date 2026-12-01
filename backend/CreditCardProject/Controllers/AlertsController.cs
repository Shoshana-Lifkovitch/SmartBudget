using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Dto;
using Service.Interface;
using Service.Services;

namespace CarditCardProject.Controllers
{
    [Route("api/Notifications")] // הגדרה מפורשת כדי להתאים ל-Service ב-React
    [ApiController]
    [Authorize]
    public class AlertsController : ControllerBase
    {
        private readonly IAlertService _service;

        public AlertsController(IAlertService service) => _service = service;

        // שליפת כל ההתראות
        [HttpGet]
        public ActionResult<List<AlertDto>> Get() => Ok(_service.GetAll());

       
        // עדכון סטטוס קריאה - זה מה שפותר את שגיאת ה-405
        [HttpPut("{id}/mark-as-read")]
        public ActionResult MarkAsRead(int id)
        {
            _service.MarkAsRead(id); // ודאי שקיימת פונקציה כזו ב-Service שלך
            return Ok(new { message = "Notification marked as read" });
        }

        // מחיקת התראה
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            _service.Delete(id);
            return NoContent();
        }
        [HttpGet("user/{userId}")]
        public IActionResult GetAllByUserId(int userId)
        {
            var alerts = _service.GetAllByUserId(userId);
            return Ok(alerts);
        }
    }
}

