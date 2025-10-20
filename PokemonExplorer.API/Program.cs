using Microsoft.OpenApi.Models;
using PokemonExplorer.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Pokemon API", Version = "v1" });
});
builder.Services.AddControllers();

builder.Services.AddHttpClient<IPokeMonClient, PokeMonClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["PokeApi:BaseUrl"]!);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
