using BlogAPI.API.Middleware;
using BlogAPI.Application.Interfaces;
using BlogAPI.Application.Services;
using BlogAPI.Domain.Interfaces;
using BlogAPI.Infrastructure.Persistence;
using BlogAPI.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure EF Core In-Memory
builder.Services.AddDbContext<BlogDbContext>(options =>
    options.UseInMemoryDatabase("BlogDb"));

// Dependency Injection
builder.Services.AddScoped<IBlogRepository, BlogRepository>();
builder.Services.AddScoped<IBlogService, BlogService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlerMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BlogDbContext>();
    SeedData(context);
}

app.Run();

void SeedData(BlogDbContext context)
{
    if (context.BlogPosts.Any()) return;

    context.BlogPosts.AddRange(
        new BlogAPI.Domain.Entities.BlogPost
        {
            Id = Guid.NewGuid(),
            Title = "Welcome to Clean Architecture",
            Content = "This is the first post in our Blog API.",
            Slug = "welcome-to-clean-architecture",
            Tags = new List<string> { "DotNet", "CleanArchitecture" }
        },
        new BlogAPI.Domain.Entities.BlogPost
        {
            Id = Guid.NewGuid(),
            Title = "Using EF Core In-Memory",
            Content = "Learn how to use EF Core with an in-memory database.",
            Slug = "ef-core-in-memory",
            Tags = new List<string> { "EFCore", "Database" }
        },
        new BlogAPI.Domain.Entities.BlogPost
        {
            Id = Guid.NewGuid(),
            Title = "SOLID Principles in C#",
            Content = "A guide to SOLID principles for better code.",
            Slug = "solid-principles-csharp",
            Tags = new List<string> { "SOLID", "CSharp" }
        }
    );
    context.SaveChanges();
}
