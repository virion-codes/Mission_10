using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddDbContext<BowlingLeagueContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("BowlingLeague")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();
app.UseHttpsRedirection();

app.MapGet("/api/bowlers", async (BowlingLeagueContext db) =>
{
    var marlinsOrSharks = new[] { "Marlins", "Sharks" };
    var list = await db.Bowlers
        .Include(b => b.Team)
        .Where(b => b.Team != null && marlinsOrSharks.Contains(b.Team.TeamName))
        .OrderBy(b => b.BowlerLastName)
        .ThenBy(b => b.BowlerFirstName)
        .ToListAsync();
    return list.Select(b => new BowlerDto(
        BowlerName: string.Join(" ", new[] { b.BowlerFirstName, b.BowlerMiddleInit, b.BowlerLastName }.Where(s => !string.IsNullOrEmpty(s))),
        TeamName: b.Team!.TeamName,
        Address: b.BowlerAddress ?? "",
        City: b.BowlerCity ?? "",
        State: b.BowlerState ?? "",
        Zip: b.BowlerZip ?? "",
        PhoneNumber: b.BowlerPhoneNumber ?? ""
    )).ToList();
})
.WithName("GetBowlers");

app.Run();