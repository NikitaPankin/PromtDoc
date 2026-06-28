using Infrastructure.Dtos;
using Microsoft.AspNetCore.Mvc;
using WebsiteGenerator.Data;

namespace PromtDocAPI.Controllers
{
    [ApiController]
    [Route("api/tenants")]
    public class TenantsController : Controller
    {
        private readonly LlmDataService _service;

        public TenantsController(LlmDataService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<TenantListItemDto>>> GetTenants()
        {
            var result = await _service.GetTenantsAsync();
            return Ok(result);
        }

        [HttpGet("{tenantDomain}")]
        public async Task<ActionResult<TenantPageDto>> GetTenant(string tenantDomain)
        {
            try
            {
                var result = await _service.GetTenantPageAsync(tenantDomain);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("{tenantDomain}/courses/{courseId:int}")]
        public async Task<ActionResult<CoursePageDto>> GetCourse(string tenantDomain, int courseId)
        {
            try
            {
                var result = await _service.GetCoursePageAsync(tenantDomain, courseId);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
