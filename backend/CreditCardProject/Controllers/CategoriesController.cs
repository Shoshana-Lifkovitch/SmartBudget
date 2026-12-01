using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Dto;
using Service.Interface;

namespace CarditCardProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;
        public CategoriesController(ICategoryService service) => _service = service;
         
        [HttpGet]
        public ActionResult<List<CategoryDto>> Get() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public ActionResult<CategoryDto> Get(int id) => Ok(_service.GetById(id));

        [HttpGet("user/{userId}")]
        public ActionResult<List<CategoryDto>> GetByUserId(int userId) => Ok(_service.GetByUserId(userId));

        [HttpPost]
        public ActionResult Post([FromBody] CategoryDto dto) => Ok(_service.Add(dto));

        // הוספת פונקציית ה-Update
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] CategoryDto dto)
        {
            // ודאי שה-Service שלך יודע לקבל גם ID וגם DTO
            var updatedCategory = _service.Update(id, dto);

            if (updatedCategory == null)
            {
                return NotFound($"Category with ID {id} not found.");
            }

            return Ok(updatedCategory);
        }
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            {
                _service.Delete(id);
                // מחזירים 200 OK עם הודעת הצלחה (אופציונלי, אפשר גם NoContent)
                return Ok(new { message = "הקטגוריה נמחקה בהצלחה" });
            }
            catch (Exception ex)
            {
                // כאן אנחנו תופסים את ה-Exception שזרקנו ב-Service
                // ומחזירים אותו כ-BadRequest (400) עם האובייקט שה-React מצפה לו
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}