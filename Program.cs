using System.Data.Common;
using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// where we define the different services
builder.Services.AddValidation(); // register validation service
// add DbContext using dependency injection to connect to DB
var connString = "Data Source=GameStore.db";
builder.Services.AddSqlite<GameStoreContext>(connString); // register connection

var app = builder.Build();

// where we define endpoints
app.MapGamesEndpoints();

// run latest migration when the application runs
app.MigrateDb();

app.Run();
