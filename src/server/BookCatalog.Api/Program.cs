using BookCatalog.Api.Data;
using BookCatalog.Api.Features.Genres;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => "API is running!");

app.MapGet("/db-check", async (AppDbContext db) =>
    new { books = await db.Books.CountAsync(), genres = await db.Genres.CountAsync() }
);

CreateGenre.Map(app);
GetGenres.Map(app);
// UpdateGenre.Map(app);
DeleteGenre.Map(app);

app.Run();