using K1.Lab.PersonApi.EndPoint.DataAccess;
using K1.Lab.PersonApi.EndPoint.Dto;
using K1.Lab.PersonApi.EndPoint.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace K1.Lab.PersonApi.EndPoint;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddAuthorization();

        builder.Services.AddDbContext<PersonDbContext>(options
            => options.UseInMemoryDatabase("PersonDb"));

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseAuthorization();
        
        app.MapGet("/api/v1/person/{personId:guid}", async (
            [FromServices] PersonDbContext dbContext, [FromRoute] Guid personId) =>
        {

            var person = await dbContext.Persons.FindAsync(personId);

            return person is null ? Results.NotFound() : Results.Ok(person);

        });

        app.MapPost("/api/v1/person", async (
            [FromServices] PersonDbContext dbContext, [FromBody] CreatePersonRequestDto request) =>
        {

            var person = new Person(request.FirstName, request.LastName);

            await dbContext.Persons.AddAsync(person);
            await dbContext.SaveChangesAsync();

            return Results.Created($"/api/v1/person/{person.Id}", null);

        });

        app.MapPut("/api/v1/person/{personId:guid}", async (
            [FromServices] PersonDbContext dbContext,
            [FromRoute] Guid personId,
            [FromBody] UpdatePersonRequestDto request) =>
        {
            var person = await dbContext.Persons.FindAsync(personId);

            if (person is null)
            {
                return Results.NotFound();
            }

            if (!string.IsNullOrWhiteSpace(request.FirstName))
            {
                person.ChangeFirstName(request.FirstName);
            }

            if (!string.IsNullOrWhiteSpace(request.LastName))
            {
                person.ChangeLastName(request.LastName);
            }

            await dbContext.SaveChangesAsync();

            return Results.Ok();

        });

        app.Run();
    }
}
