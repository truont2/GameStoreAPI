using System.Data.Common;
using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Endpoints;
using GameStore.Api.Models;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// where we define the different services
builder.Services.AddValidation(); // register validation service
builder.AddGameStoreDb(); // connect to database using extension method

var app = builder.Build();

// where we define endpoints
app.MapGamesEndpoints();
app.MapGenresEndpoints();

// run latest migration when the application runs
app.MigrateDb();

app.Run();
