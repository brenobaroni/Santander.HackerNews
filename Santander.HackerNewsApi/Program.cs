using Santander.HackerNews.Application.UseCases;
using Santander.HackerNews.Domain.Interfaces;
using Santander.HackerNews.Infrastructure.Clients;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

#region BaseServices
builder.Services.AddControllers();
builder.Services.AddMemoryCache();
#endregion

#region Services
builder.Services.AddHttpClient<IHackerNewsClient, HackerNewsClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("Urls:HackerNews") ?? "");
});
builder.Services.AddScoped<GetBestStoriesUseCase>();
#endregion

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.MapScalarApiReference(options =>
{
    options.Title = "Santander HackerNews API";
    options.Theme = ScalarTheme.DeepSpace;
    options.DarkMode = true;
});

app.Run();
