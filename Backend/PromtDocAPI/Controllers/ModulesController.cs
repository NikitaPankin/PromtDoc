using Infrastructure.Dtos;
using Microsoft.AspNetCore.Mvc;
using WebsiteGenerator.Data;

namespace PromtDocAPI.Controllers
{
    [ApiController]
    [Route("api/modules")]
    public class ModulesController : Controller
    {
        private readonly LlmDataService _service;

        public ModulesController(LlmDataService service)
        {
            _service = service;
        }

        [HttpGet("{moduleId:int}")]
        public async Task<ActionResult<ModulePageDto>> GetModule(int moduleId)
        {
            try
            {
                var result = await _service.GetModulePageAsync(moduleId);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
