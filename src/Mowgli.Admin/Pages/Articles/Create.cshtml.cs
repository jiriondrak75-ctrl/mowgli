using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Mowgli.Core.Entities;
using Mowgli.Core.Interfaces;

namespace Mowgli.Admin.Pages.Articles;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly IArticleService _articles;

    public CreateModel(IArticleService articles) => _articles = articles;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required]
        public string Title { get; set; } = null!;

        [Required, MaxLength(500)]
        public string Annotation { get; set; } = null!;

        public string ContentHtml { get; set; } = string.Empty;
        public bool IsPublished { get; set; }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var authorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        // ContentHtml comes from the Quill editor (trusted internal source).
        var article = new Article
        {
            Title = Input.Title,
            Annotation = Input.Annotation,
            ContentHtml = Input.ContentHtml,
            IsPublished = Input.IsPublished,
            AuthorId = authorId
        };

        await _articles.CreateAsync(article);
        return RedirectToPage("Index");
    }
}
