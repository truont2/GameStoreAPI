using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data
{
    // format is standard so dont need to worry but connect to db using dbcontextoptions
    public class GameStoreContext(DbContextOptions<GameStoreContext> options) : DbContext(options)
    {
       // define the properties to map objects to db tables
       public DbSet<Game> Games => Set<Game>();
       public DbSet<Genre> Genres => Set<Genre>();
    }
}