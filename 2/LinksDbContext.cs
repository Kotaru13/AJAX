using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace LinkShortener;

public sealed class LinksDbContext(DbContextOptions<LinksDbContext> options) : DbContext(options)
{
    public DbSet<ShortLink> Links => Set<ShortLink>();
}

public sealed class ShortLink
{
    [Key]
    public required string ShortCode { get; init; }
    public required string Url { get; init; }
    public long ClickCount { get; set; }
}

public sealed record CreateLinkRequest(string? Url);
public sealed record ShortLinkResponse(string ShortCode, string ShortUrl);
