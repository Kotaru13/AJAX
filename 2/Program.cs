using LinkShortener;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContextFactory<LinksDbContext>(options => options.UseInMemoryDatabase("Links"));
builder.Services.AddSingleton<LinkStore>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Сервис сокращения ссылок", Version = "v1" }));

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/api/links", (CreateLinkRequest request, HttpContext context, LinkGenerator routes, LinkStore store) =>
{
    var url = request.Url?.Trim();
    if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
        (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
        string.IsNullOrEmpty(uri.Host) || url!.Any(char.IsControl))
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["url"] = ["Укажите абсолютный URL со схемой http или https."]
        });
    }

    var (code, created) = store.GetOrCreate(url);
    var shortUrl = routes.GetUriByName(context, "RedirectToLink", new { code })!;
    var response = new ShortLinkResponse(code, shortUrl);
    return created ? Results.Created(shortUrl, response) : Results.Ok(response);
})
    .WithSummary("Сократить URL или получить его существующий код")
    .Produces<ShortLinkResponse>(201).Produces<ShortLinkResponse>().ProducesValidationProblem();

app.MapGet("/{code:length(6)}", (string code, LinkStore store) =>
{
    var url = store.RecordVisit(code);
    if (url is null) return Results.NotFound();

    if (url.All(c => c > ' ' && c < 127)) return Results.Redirect(url);

    var destination = new Uri(url);
    // HTTP headers require an ASCII hostname, including for international domains.
    var location = new UriBuilder(destination) { Host = destination.IdnHost }.Uri.AbsoluteUri;
    return Results.Redirect(location);
})
    .WithName("RedirectToLink")
    .WithSummary("Перейти по короткой ссылке")
    .Produces(302).Produces(404);

app.MapGet("/api/links", (LinkStore store) => store.List())
    .WithSummary("Получить все ссылки с количеством переходов");

app.Run();
