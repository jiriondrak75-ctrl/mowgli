using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Mowgli.Core.Entities;
using Mowgli.Core.Interfaces;

namespace Mowgli.Admin.Pages.Articles;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly IArticleService _articles;

    public EditModel(IArticleService articles) => _articles = articles;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        [Required, MaxLength(500)]
        public string Annotation { get; set; } = null!;

        public string ContentHtml { get; set; } = string.Empty;
        public bool IsPublished { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var article = await _articles.GetByIdAsync(id);
        if (article == null) return NotFound();

        Input = new InputModel
        {
            Id = article.Id,
            Title = article.Title,
            Annotation = article.Annotation,
            ContentHtml = article.ContentHtml,
            IsPublished = article.IsPublished
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        // ContentHtml comes from the Quill editor (trusted internal source).
        await _articles.UpdateAsync(new Article
        {
            Id = Input.Id,
            Title = Input.Title,
            Annotation = Input.Annotation,
            ContentHtml = Input.ContentHtml,
            IsPublished = Input.IsPublished
        });

        return RedirectToPage("Index");
    }
}
