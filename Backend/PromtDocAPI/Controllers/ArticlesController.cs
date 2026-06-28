using Infrastructure.Dtos;
using Microsoft.AspNetCore.Mvc;
using WebsiteGenerator.Data;

namespace PromtDocAPI.Controllers
{
    [ApiController]
    [Route("api/articles")]
    public class ArticlesController : Controller
    {
        private readonly LlmDataService _service;

        public ArticlesController(LlmDataService service)
        {
            _service = service;
        }

        [HttpGet("{articleId:int}")]
        public async Task<ActionResult<ArticlePageDto>> GetArticle(int articleId)
        {
            try
            {
                var result = await _service.GetArticlePageAsync(articleId);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
