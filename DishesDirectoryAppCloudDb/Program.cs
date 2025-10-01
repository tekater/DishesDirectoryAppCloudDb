using DishesDirectoryAppCloudDb;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>();

var app = builder.Build();

app.MapGet("/api", () => new { Message = "Server is running!" });
app.MapGet("/api/ping", () => new { Message = "pong!" });

// 1.GET /api/dish
app.MapGet("/api/dish",async (ApplicationDbContext db) =>
{
    return await db.Dishes.ToListAsync();
});

// 2.GET /api/dish/{id}
app.MapGet("/api/dish/{id:int}", async (int id, ApplicationDbContext db) =>
{
    return await db.Dishes.FirstOrDefaultAsync(d =>d.Id == id);
});

// 3.POST /api/dish
app.MapGet("/api/dish", async (Dish dish, ApplicationDbContext db) =>
{
    await db.Dishes.AddAsync(dish);
    await db.SaveChangesAsync();
    return dish;
});

// 4.Delete /api/dish/{id}
app.MapGet("/api/dish/{id:int}", async (int id, ApplicationDbContext db) =>
{
    Dish? deleted = await db.Dishes.FirstOrDefaultAsync(d => d.Id == id);
    if(deleted != null)
    {
        db.Dishes.Remove(deleted);
        await db.SaveChangesAsync();
    }
});

app.Run();
