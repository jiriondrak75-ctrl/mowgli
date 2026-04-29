namespace Mowgli.Core.DTOs.Articles;

public class ArticleDetail
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Annotation { get; set; } = null!;
    public string ContentHtml { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public bool IsPublished { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = null!;
}
