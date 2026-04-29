using Microsoft.AspNetCore.Mvc;
using Mowgli.Core.DTOs.Articles;
using Mowgli.Core.Interfaces;

namespace Mowgli.Api.Controllers;

[ApiController]
[Route("api/articles")]
public class ArticlesController : ControllerBase
{
    private readonly IArticleService _articles;

    public ArticlesController(IArticleService articles) => _articles = articles;

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var (items, total) = await _articles.GetPublishedAsync(page, pageSize);
        return Ok(new { items, total, page, pageSize });
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<ArticleDetail>> Detail(string slug)
    {
        var article = await _articles.GetBySlugAsync(slug);
        if (article == null) return NotFound();
        return Ok(article);
    }
}
