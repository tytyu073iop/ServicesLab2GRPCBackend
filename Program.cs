using WebApplication1;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

DBManager dbm = new();

var app = builder.Build();

app.UseCors("AllowFrontend");



app.MapGet("/", () => dbm.GetAllRosters());

app.MapPost("/", async (Roster roster) =>
{
    try
    {
        await dbm.AddRoster(roster);
        return Results.Created($"/roster/{roster.Playerid}", roster);
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
        return Results.Problem("Something unknown happend or you tried to add roster with uncompatable stats");
    }
});

app.Run("http://localhost:5268");
