using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repository.Entities;
using Service.Dto;
using Service.Interface;

namespace CarditCardProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VendorsController : ControllerBase
    {
        private readonly IVendorService _service;
        public VendorsController(IVendorService service) => _service = service;

        [HttpGet]
        public ActionResult<List<VendorRuleDto>> Get() => Ok(_service.GetAll());

        [HttpPost]
        public ActionResult Post([FromBody] VendorRuleDto dto) => Ok(_service.Add(dto));

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] VendorRuleDto dto)
        {
            _service.Update(id, dto);
            return NoContent();
        }
        [HttpPatch("{id}/category")] // הכתובת תהיה api/vendor/5/category
        public ActionResult UpdateCategory(int id, [FromBody] int newCategoryId)
        {
            _service.UpdateCategoryOnly(id, newCategoryId);
            return NoContent();
        }


    }
}
