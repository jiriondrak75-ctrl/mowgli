using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Mowgli.Core.DTOs.Articles;
using Mowgli.Core.Interfaces;

namespace Mowgli.Web.Pages.Aktuality;

public class DetailModel : PageModel
{
    private readonly IArticleService _articles;

    public DetailModel(IArticleService articles) => _articles = articles;

    public ArticleDetail? Article { get; set; }

    public async Task<IActionResult> OnGetAsync(string slug)
    {
        Article = await _articles.GetBySlugAsync(slug);
        if (Article == null) return NotFound();
        return Page();
    }
}
