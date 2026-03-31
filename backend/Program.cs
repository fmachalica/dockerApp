const string GetGameEndpointName = "GetGame";

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


List<GameDto> games = [
    new GameDto(1,"Chess","board games",52.99M,new DateOnly(1250,02,01)),
    new GameDto(2,"Monopoly","board games",49.99M,new DateOnly(2010,01,06))
];


// /games -> sciezka endpointu
// () => "test!" -> handler endpointu
// () -> funkcja nie przyjmuje parametrow
// => operator lambda 

// GET /games
app.MapGet("/games", () => games);


// GET /games/1
app.MapGet("/games/{id}",(int id) => games.Find(game => game.Id == id))
    .WithName(GetGameEndpointName);

// POST /games
app.MapPost("/games", (CreateGameDto newGame) =>
{
   GameDto game = new(
    games.Count + 1,
    newGame.Name,
    newGame.Genre,
    newGame.price,
    newGame.ReleaseDate
   );
   games.Add(game);
   return Results.CreatedAtRoute(GetGameEndpointName, new {id = game.Id}, game);
});


app.Run("http://0.0.0.0:5000");