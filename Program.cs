using community_api.Data;
using community_api.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors();
builder.Services.AddDbContext<CommunityContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CommunityContext>();
    context.Database.EnsureCreated();
    if (!context.Categories.Any())
    {
        context.Categories.AddRange(
            new Category { Name = "Träning" },
            new Category { Name = "Mode" },
            new Category { Name = "Hälsa" },
            new Category { Name = "Mat" },
            new Category { Name = "Resor" }
        );
        context.SaveChanges();
    }
}

app.UseCors(b => b.AllowAnyMethod().AllowAnyHeader().AllowAnyOrigin());
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
