using Microsoft.EntityFrameworkCore;
using Mowgli.Core.DTOs.Articles;
using Mowgli.Core.Entities;
using Mowgli.Core.Interfaces;
using Mowgli.Infrastructure.Data;
using Mowgli.Infrastructure.Helpers;

namespace Mowgli.Infrastructure.Services;

public class ArticleService : IArticleService
{
    private readonly AppDbContext _db;

    public ArticleService(AppDbContext db) => _db = db;

    public async Task<(IEnumerable<ArticleListItem> Items, int Total)> GetPublishedAsync(int page, int pageSize)
    {
        var query = _db.Articles
            .Include(a => a.Author)
            .Where(a => a.IsPublished)
            .OrderByDescending(a => a.PublishedAt);

        var total = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => ToListItem(a))
            .ToListAsync();

        return (items, total);
    }

    public async Task<ArticleDetail?> GetBySlugAsync(string slug)
    {
        var a = await _db.Articles.Include(a => a.Author)
            .FirstOrDefaultAsync(a => a.Slug == slug && a.IsPublished);

        return a == null ? null : ToDetail(a);
    }

    public async Task<Article> CreateAsync(Article article)
    {
        article.Slug = await UniqueSlugAsync(SlugHelper.Generate(article.Title));
        article.CreatedAt = DateTime.UtcNow;
        if (article.IsPublished) article.PublishedAt = DateTime.UtcNow;

        _db.Articles.Add(article);
        await _db.SaveChangesAsync();
        return article;
    }

    public async Task<Article?> UpdateAsync(Article article)
    {
        var existing = await _db.Articles.FindAsync(article.Id);
        if (existing == null) return null;

        var wasPublished = existing.IsPublished;
        existing.Title = article.Title;
        existing.Annotation = article.Annotation;
        existing.ContentHtml = article.ContentHtml;
        existing.IsPublished = article.IsPublished;
        existing.UpdatedAt = DateTime.UtcNow;

        if (!wasPublished && article.IsPublished)
            existing.PublishedAt = DateTime.UtcNow;
        else if (wasPublished && !article.IsPublished)
            existing.PublishedAt = null;

        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var a = await _db.Articles.FindAsync(id);
        if (a == null) return false;
        _db.Articles.Remove(a);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SetPublishedAsync(int id, bool published)
    {
        var a = await _db.Articles.FindAsync(id);
        if (a == null) return false;
        a.IsPublished = published;
        a.PublishedAt = published ? DateTime.UtcNow : null;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<ArticleListItem>> GetRecentAsync(int count)
    {
        return await _db.Articles
            .Include(a => a.Author)
            .Where(a => a.IsPublished)
            .OrderByDescending(a => a.PublishedAt)
            .Take(count)
            .Select(a => ToListItem(a))
            .ToListAsync();
    }

    public async Task<(IEnumerable<Article> Items, int Total)> GetAllAsync(int page, int pageSize)
    {
        var query = _db.Articles.Include(a => a.Author).OrderByDescending(a => a.CreatedAt);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<Article?> GetByIdAsync(int id)
        => await _db.Articles.Include(a => a.Author).FirstOrDefaultAsync(a => a.Id == id);

    private async Task<string> UniqueSlugAsync(string baseSlug)
    {
        var slug = baseSlug;
        var counter = 1;
        while (await _db.Articles.AnyAsync(a => a.Slug == slug))
            slug = $"{baseSlug}-{counter++}";
        return slug;
    }

    private static ArticleListItem ToListItem(Article a) => new()
    {
        Id = a.Id, Title = a.Title, Annotation = a.Annotation,
        Slug = a.Slug, PublishedAt = a.PublishedAt, AuthorName = a.Author.DisplayName
    };

    private static ArticleDetail ToDetail(Article a) => new()
    {
        Id = a.Id, Title = a.Title, Annotation = a.Annotation,
        ContentHtml = a.ContentHtml, Slug = a.Slug, IsPublished = a.IsPublished,
        CreatedAt = a.CreatedAt, PublishedAt = a.PublishedAt, UpdatedAt = a.UpdatedAt,
        AuthorId = a.AuthorId, AuthorName = a.Author.DisplayName
    };
}
