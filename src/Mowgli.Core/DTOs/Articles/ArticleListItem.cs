namespace Mowgli.Core.DTOs.Articles;

public class ArticleListItem
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Annotation { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public DateTime? PublishedAt { get; set; }
    public string AuthorName { get; set; } = null!;
}
