using Microsoft.AspNetCore.Mvc;
using Service.Dto;
using Service.Interface;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarditCardProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet(Name = "GetAllUsers")]
        public ActionResult<List<UserDto>> Get() => Ok(_userService.GetAll());

        [HttpGet("{id}", Name = "GetUserById")]
        public ActionResult<UserDto> Get(int id) => Ok(_userService.GetById(id));

        [HttpPost]
        public ActionResult Post([FromBody] UserRegisterDto value)
        {
            var newUser = _userService.Add(value);

        
            return CreatedAtAction("Get", new { id = newUser.Id }, newUser);
            
        }

        [HttpPut("{id}/update-email-settings")]
        public IActionResult UpdateEmailSettings(int id, [FromBody] EmailSettingsUpdateDto settings)
        {
            // אנחנו לא מעדכנים כלום ב-Controller, רק קוראים ל-Service
            _userService.UpdateEmailCredentials(id, settings);
            return Ok(new { message = "Email settings updated successfully" });
        }

        [HttpPut("{id}/update-Monthly-settings")]
        public IActionResult UpdateMonthlyCredentials(int id, [FromBody] MonthlySettingsUpdateDto settings)
        {
            // אנחנו לא מעדכנים כלום ב-Controller, רק קוראים ל-Service
            _userService.UpdateMonthlyCredentials(id, settings);
            return Ok(new { message = "MonthlyBudget settings updated successfully" });
        }

        //[HttpPut("{id}")]
        [HttpPut("update-profile/{id}")]
        public ActionResult Put(int id, [FromBody] UserRegisterDto value)
        {
            _userService.Update(id, value);
            return NoContent();
        }

        // --- המתודה החדשה עבור הגדרות המייל ---
        

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            _userService.Delete(id);
            return NoContent();
        }
    }
}