using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Mowgli.Core.Entities;
using Mowgli.Core.Interfaces;

namespace Mowgli.Admin.Pages.Articles;

[Authorize(Roles = "Admin")]
public class PreviewModel : PageModel
{
    private readonly IArticleService _articles;

    public PreviewModel(IArticleService articles) => _articles = articles;

    public Article? Article { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Article = await _articles.GetByIdAsync(id);
        return Page();
    }
}
