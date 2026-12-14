using Microsoft.EntityFrameworkCore;
using ProductAPI.Infrastrcture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ProductAPIDBContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("EStoreAIConnection"));
});
    

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
