using BookCatalog.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.Api.Features.Genres;

public static class CreateGenre
{
    public record Request(string Name);
    public static void Map(WebApplication app)
    {
        app.MapPost("/genres", async ([FromBody] Request request, AppDbContext db) =>
        {
            var genre = new Genre { Name = request.Name };
            db.Genres.Add(genre);
            await db.SaveChangesAsync();
            return Results.Created($"/genres/{genre.Id}", genre);
        });
    }
}