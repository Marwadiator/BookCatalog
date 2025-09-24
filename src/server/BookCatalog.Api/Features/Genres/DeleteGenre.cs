using BookCatalog.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Api.Features.Genres;

public static class DeleteGenre
{
    public static void Map(WebApplication app)
    {
        app.MapDelete("/genres/{id}", async (int id, AppDbContext db) =>
        {
            var existingGenre = await db.Genres.FindAsync(id);
            if (existingGenre is null) return Results.NotFound();

            db.Genres.Remove(existingGenre);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}