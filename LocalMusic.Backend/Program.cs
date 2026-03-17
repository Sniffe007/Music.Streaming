using LocalMusic.Backend.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowAnyOrigin();
    });
});

builder.Services.AddHttpClient<JamendoService>();

var app = builder.Build();

app.UseCors();

app.MapGet("/api/jamendo/search", async (string query, JamendoService jamendoService) =>
{
    var tracks = await jamendoService.SearchTracksAsync(query);
    return Results.Ok(tracks);
});

app.Run("http://127.0.0.1:5029");