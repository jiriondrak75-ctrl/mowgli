namespace Mowgli.Core.Entities;

public class Article
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Annotation { get; set; } = null!;
    public string ContentHtml { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public bool IsPublished { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;
}
