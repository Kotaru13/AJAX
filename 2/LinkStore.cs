using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;

namespace LinkShortener;

public sealed class LinkStore(IDbContextFactory<LinksDbContext> factory)
{
    private const string Alphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
    // EF InMemory has no transactions. Keep each lookup and its write together.
    private readonly object gate = new();

    public (string Code, bool Created) GetOrCreate(string url)
    {
        lock (gate)
        {
            using var db = factory.CreateDbContext();
            var existing = db.Links.SingleOrDefault(link => link.Url == url);
            if (existing is not null) return (existing.ShortCode, false);

            string code;
            do
            {
                code = RandomNumberGenerator.GetString(Alphabet, 6);
            } while (db.Links.Find(code) is not null);

            db.Links.Add(new ShortLink { ShortCode = code, Url = url });
            db.SaveChanges();
            return (code, true);
        }
    }

    public string? RecordVisit(string code)
    {
        lock (gate)
        {
            using var db = factory.CreateDbContext();
            var link = db.Links.Find(code);
            if (link is null) return null;

            link.ClickCount++;
            db.SaveChanges();
            return link.Url;
        }
    }

    public List<ShortLink> List()
    {
        using var db = factory.CreateDbContext();
        return db.Links.AsNoTracking().OrderBy(link => link.ShortCode).ToList();
    }
}
