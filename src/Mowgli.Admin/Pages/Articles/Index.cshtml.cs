using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Mowgli.Core.Entities;
using Mowgli.Core.Interfaces;

namespace Mowgli.Admin.Pages.Articles;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly IArticleService _articles;

    public IndexModel(IArticleService articles) => _articles = articles;

    public IEnumerable<Article> Articles { get; set; } = [];
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; } = 1;

    public async Task OnGetAsync([FromQuery] int page = 1)
    {
        CurrentPage = page;
        var (items, total) = await _articles.GetAllAsync(page, 10);
        Articles = items;
        TotalPages = (int)Math.Ceiling(total / 10.0);
    }

    public async Task<IActionResult> OnPostTogglePublishAsync([FromBody] TogglePublishRequest req)
    {
        await _articles.SetPublishedAsync(req.Id, req.Published);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostDeleteAsync([FromBody] DeleteRequest req)
    {
        await _articles.DeleteAsync(req.Id);
        return new OkResult();
    }
}

public record TogglePublishRequest(int Id, bool Published);
public record DeleteRequest(int Id);
