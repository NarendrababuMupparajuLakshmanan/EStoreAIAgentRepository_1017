using Microsoft.EntityFrameworkCore;
using ProductAPI.Application;
using ProductAPI.Core.Repository;
using ProductAPI.Infrastrcture;
using ProductAPI.Infrastrcture.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

//Add Swashe Buckle to Services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.RegisterServices();

builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddDbContext<ProductAPIDBContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("EStoreAIConnection"));
});
    

var app = builder.Build();

app.UseRouting();

app.MapControllers();

app.UseSwagger();
app.UseSwaggerUI();

//enable swagger as a default page
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "My Product API V1");

    // Make Swagger the default page
    c.RoutePrefix = string.Empty;
});

app.Run();
