using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Dto;
using Service.Interface;

namespace CarditCardProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MonthlyBudgetsController : ControllerBase
    {
        private readonly IMonthlyService _service;
        public MonthlyBudgetsController(IMonthlyService service) => _service = service;

        [HttpGet]
        public ActionResult<List<MonthlyBudgetDto>> Get() => Ok(_service.GetAll());

        [HttpPost]
        public ActionResult Post([FromBody] MonthlyBudgetDto dto) => Ok(_service.Add(dto));

        [HttpDelete("{id}")]
        public ActionResult Delete(int id) { _service.Delete(id); return NoContent(); }
   
        //[HttpPatch("{id}/limitBudget")] // הכתובת תהיה api/vendor/5/category
        //public ActionResult UpdateLimit(int id, [FromBody] decimal budgetlimit)
        //{
        //    _service.UpdateBudgetLimit(id, budgetlimit);
        //    return NoContent();
        //}
        
        [HttpPut]
        public ActionResult Put([FromBody] MonthlyBudgetDto dto)
        {
            // כאן אנחנו מעדכנים לפי UserId, CategoryId, Month ו-Year 
            // כי ה-ID של הרשומה עצמה לא תמיד ידוע ב-Frontend
            _service.UpdateBudgetLimit(dto.Id, dto.BudgetLimit);
            return NoContent();
        }

        [HttpGet("user/{userId}")]
        public ActionResult<List<MonthlyBudgetDto>> GetByUserId(int userId)
        {
            var budgets = _service.GetByUserId(userId);

            // אם לא נמצאו תקציבים, נחזיר רשימה ריקה עם סטטוס 200 (או NotFound, תלוי בהעדפה שלך)
            return Ok(budgets);
        }

    }

}
