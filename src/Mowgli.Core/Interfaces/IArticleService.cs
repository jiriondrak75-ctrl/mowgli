using Mowgli.Core.DTOs.Articles;
using Mowgli.Core.Entities;

namespace Mowgli.Core.Interfaces;

public interface IArticleService
{
    Task<(IEnumerable<ArticleListItem> Items, int Total)> GetPublishedAsync(int page, int pageSize);
    Task<ArticleDetail?> GetBySlugAsync(string slug);
    Task<Article> CreateAsync(Article article);
    Task<Article?> UpdateAsync(Article article);
    Task<bool> DeleteAsync(int id);
    Task<bool> SetPublishedAsync(int id, bool published);
    Task<IEnumerable<ArticleListItem>> GetRecentAsync(int count);
    Task<(IEnumerable<Article> Items, int Total)> GetAllAsync(int page, int pageSize);
    Task<Article?> GetByIdAsync(int id);
}
