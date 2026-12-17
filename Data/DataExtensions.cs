using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data
{
    // class to handle database stuff and connections
    public static class DataExtensions
    {
        // static function to help with database updating to be more automatic
        public static void MigrateDb(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
            dbContext.Database.Migrate();
        }

        public static void AddGameStoreDb(this WebApplicationBuilder builder)
        {
            // add DbContext using dependency injection to connect to DB
            var connString = builder.Configuration.GetConnectionString("GameStore"); // grab connection string from appsettings.json
             
            builder.Services.AddSqlite<GameStoreContext>( //Add SQL COntext is registering dbContext
                connString,
                optionsAction: options => options.UseSeeding((context, _) =>
                {
                    if (!context.Set<Genre>().Any())
                    {
                        context.Set<Genre>().AddRange(
                            new Genre { Name = "Fighting" },
                            new Genre { Name = "RPG" },
                            new Genre { Name = "Platformer" },
                            new Genre { Name = "Racing" },
                            new Genre { Name = "Sports" }
                        );
                        context.SaveChanges();
                    }
                })
                ); // register connection
        }
    }
}