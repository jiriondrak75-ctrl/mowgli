using Microsoft.AspNetCore.Mvc.RazorPages;
using Mowgli.Core.DTOs.Articles;
using Mowgli.Core.Interfaces;

namespace Mowgli.Web.Pages.Aktuality;

public class AktualityIndexModel : PageModel
{
    private readonly IArticleService _articles;

    public AktualityIndexModel(IArticleService articles) => _articles = articles;

    public IEnumerable<ArticleListItem> Articles { get; set; } = [];
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }

    public async Task OnGetAsync(int page = 1)
    {
        CurrentPage = page;
        var (items, total) = await _articles.GetPublishedAsync(page, 10);
        Articles = items;
        TotalPages = (int)Math.Ceiling(total / 10.0);
    }
}
