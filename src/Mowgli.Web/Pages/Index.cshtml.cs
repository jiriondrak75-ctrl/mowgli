using Microsoft.AspNetCore.Mvc.RazorPages;
using Mowgli.Core.DTOs.Articles;
using Mowgli.Core.Interfaces;

namespace Mowgli.Web.Pages;

public class IndexModel : PageModel
{
    private readonly IArticleService _articles;

    public IndexModel(IArticleService articles) => _articles = articles;

    public IEnumerable<ArticleListItem> RecentArticles { get; set; } = [];

    public async Task OnGetAsync()
    {
        RecentArticles = await _articles.GetRecentAsync(5);
    }
}
