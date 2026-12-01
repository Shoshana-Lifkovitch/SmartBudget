using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repository.Entities;
using Repository.interfaces;

[Authorize(Policy = "AdminOnly")]
[Route("api/[controller]")]
[ApiController]
public class AdminController : ControllerBase
{
    private readonly IRepository<DefaultCategory> _defaultRepo;
    private readonly IRepository<User> _userRepo;

    public AdminController(IRepository<DefaultCategory> defaultRepo, IRepository<User> userRepo)
    {
        _defaultRepo = defaultRepo;
        _userRepo = userRepo;
    }

    [HttpPost("add-default-category")]
    public IActionResult AddDefault([FromBody] DefaultCategory dto)
    {
        // אין צורך יותר בבדיקת ה-if הידנית כאן! 
        // המערכת תחסום אוטומטית משתמש שאינו מנהל לפני שהקוד פה ירוץ.
        var result = _defaultRepo.AddItem(dto);
        return Ok(result);
    }

    [HttpGet("get-all-defaults")]
    public IActionResult GetAllDefaults()
    {
    
       return Ok(_defaultRepo.GetAll());
    }
    // פונקציית המחיקה החדשה
    [HttpDelete("delete-default-category/{id}")]
    public IActionResult DeleteDefault(int id)
    {
        // קודם נבדוק אם הפריט קיים (כדי שנוכל להחזיר תשובה הגיונית)
        var item = _defaultRepo.GetById(id);
        if (item == null)
        {
            return NotFound("הקטגוריה לא נמצאה.");
        }

        // קריאה לפונקציה (ללא השמה למשתנה)
        _defaultRepo.DeleteItem(id);

        // מחזירים אישור שהפעולה הסתיימה
        return Ok(true);
    }
}