using BookCatalog.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Api.Features.Genres;

public static class UpdateGenre
{
    public record Request(string Name);

    public static void Map(WebApplication app)
    {
        app.MapPut("/genres/{id}", async (int id, Request request, AppDbContext db) =>
        {
            var genre = await db.Genres.FirstOrDefaultAsync(g => g.Id == id);
            if (genre is null)
                return Results.NotFound();

            genre.Name = request.Name;
            await db.SaveChangesAsync();

            return Results.Ok(new { genre.Id, genre.Name });
        });
    }
}