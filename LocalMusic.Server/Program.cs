
using LocalMusic.Server.Services;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var trackService = new TrackService();

app.MapGet("/", () =>
{
    return "LocalMusic Server работает";
});

app.MapGet("/tracks", () =>
{
    
    return trackService.GetAll();
});

app.MapGet("/track/{id}", (int id) =>
{
    var track = trackService.GetById(id);
    if (track == null)
    {
        return Results.NotFound("Трек не найден");
    }
    return Results.Ok(track);
});
app.MapGet("/tracks/{id}/stream", (int id) =>
{
    var track = trackService.GetById(id);
    if (track == null) {
        return Results.NotFound("Трек не найден");
    }

    if (!File.Exists(track.FilePath)) {
        return Results.NotFound("Файл не найден");
    }
    return Results.File(
        track.FilePath,
        "audio/mpeg",
        enableRangeProcessing: true
        );
});
app.Run();
