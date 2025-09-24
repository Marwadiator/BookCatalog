using BookCatalog.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Api.Features.Genres;

public static class GetGenres
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/genres", async (AppDbContext db) =>
        {
            var genres = await db.Genres.ToListAsync();
            return Results.Ok(genres);
        });
    }
}