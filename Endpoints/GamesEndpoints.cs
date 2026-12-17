using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Endpoints
{
    public static class GamesEndpoints
    {
        // define constats 
        private const string GetGameEndpointName = "GetGame";

        public static void MapGamesEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/games");
            // GET /games
            group.MapGet("/", async (GameStoreContext dbContext) 
                => await dbContext.Games
                    .Include(game => game.Genre) // as EF Core to load up certain data from Db ahead of time
                    .Select(game => new GameSummaryDto(
                        game.Id,
                        game.Name,
                        game.Genre!.Name, // we can ignore
                        game.Price, 
                        game.ReleaseDate
                    ))
                    .AsNoTracking() // EF core tracking removed --> faster
                    .ToListAsync() //returns a task of list of DTOs
                );

            //  GET /games/{id}
            group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
            {
                // var game = games.Find(game => game.Id == id);
                var game = await dbContext.Games.FindAsync(id);

                return game is null ? Results.NotFound() : Results.Ok(
                    new GameDetailsDto(
                        game.Id,
                        game.Name,
                        game.GenreId,
                        game.Price,
                        game.ReleaseDate
                    )
                );
            })
            .WithName(GetGameEndpointName); // way to name a route to reference in other endpoints


            // POST /games
            group.MapPost("/", async (CreateGameDto newGame, GameStoreContext dbContext) =>
            {
                // GameDto game = new(
                //     games.Count + 1,
                //     newGame.Name,
                //     newGame.Genre,
                //     newGame.Price,
                //     newGame.ReleaseDate
                // );
                // games.Add(game);

                //  Dependency injection way: Created actual game model
                Game game = new()
                {
                    Name = newGame.Name,
                    GenreId = newGame.GenreId,
                    Price = newGame.Price,
                    ReleaseDate = newGame.ReleaseDate
                };

                dbContext.Add(game); // tells EF core that a new game needs to be added to db, not added yet 
                await dbContext.SaveChangesAsync();
                
                // define DTO to return 
                GameDetailsDto gameDto = new(
                    game.Id,
                    game.Name, 
                    game.GenreId, 
                    game.Price, game.ReleaseDate
                );

                // way of returning the object we just created by returning a DTO
                return Results.CreatedAtRoute(GetGameEndpointName, new { id = gameDto.Id }, gameDto);
            });

            // PUT /games/{id}
            group.MapPut("/{id}", async (int id, UpdateGameDto updatedGame, GameStoreContext dbContext) =>
            {
                // var index = games.FindIndex(game => game.Id == id);
                var existingGame = await dbContext.Games.FindAsync(id);


                if (existingGame is null)
                {
                    return Results.NotFound();
                }

                existingGame.Name = updatedGame.Name;
                existingGame.GenreId = updatedGame.GenreId;
                existingGame.Price = updatedGame.Price;
                existingGame.ReleaseDate = updatedGame.ReleaseDate;

                await dbContext.SaveChangesAsync();

                return Results.NoContent();
            });

            // DELETE /games/{id}
            group.MapDelete("/{id}", async (int id, GameStoreContext dbContext) =>
            {
                // games.RemoveAll(game => game.Id == id);
                // could return some error if didnt exist but dont need to convention is just to delete
                await dbContext.Games.Where(game => game.Id == id).ExecuteDeleteAsync(); // deletes all games that have that id
                // one call to the database that deletes the data
                return Results.NoContent();

            });
        }
    }
}