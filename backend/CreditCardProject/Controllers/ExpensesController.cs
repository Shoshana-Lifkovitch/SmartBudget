using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Dto;
using Service.Interface;

[Route("api/[controller]")]
[ApiController]
[Authorize]

public class ExpensesController : ControllerBase
{
    private readonly IExpenseService _service;

    // הזרקה רק של ה-Service
    public ExpensesController(IExpenseService service) => _service = service;

    [HttpGet]
    public ActionResult<List<ExpenseDto>> Get()
    {
        // הקריאה ל-GetAll עכשיו מחזירה דאטה עם שמות קטגוריה מוכנים
        return Ok(_service.GetAll());
    }
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<List<ExpenseDto>>> GetByUserId(int userId)
    {
        var all = _service.GetAll();
        // מסנן את ההוצאות רק של המשתמש שביקש
        var userExpenses = all.Where(e => e.UserId == userId).ToList();
        return Ok(userExpenses);
    }

    [HttpPost]
    public ActionResult Post([FromBody] ExpenseDto dto) => Ok(_service.Add(dto));

    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        _service.Delete(id);
        return NoContent();
    }
   
[HttpPut("{id}")]
public ActionResult Update(int id, [FromBody] ExpenseUpdateDto updateDto)
{
    // שולחים ל-Service רק את מה שצריך
    _service.UpdateCategory(id, updateDto.CategoryId);
    return Ok();
}
}