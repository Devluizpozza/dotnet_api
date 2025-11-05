namespace Person.Routes;
using Person.Models;
using Person.Request;
using Person.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;

public static class PersonRoute
{
  public static void PersonRoutes(this WebApplication app)
  {
    var route = app.MapGroup("person");

    route.MapPost("", async (PersonRequest req, PersonContext context, CancellationToken ct) =>
    {
      var personToSave = new Person(req.name);
      await context.AddAsync(personToSave, ct);
      await context.SaveChangesAsync();
    });

    route.MapGet("", async (PersonContext context, CancellationToken ct) =>
    {
      var people = await context.People.ToListAsync(ct);
      return Results.Ok(people);
    });

      route.MapGet("id:guid", async (Guid id, PersonContext context, CancellationToken ct) =>
    {
      var allPeoples = await context.People.ToListAsync(ct);
      var people = allPeoples.Where((poaple) => poaple.Id == id);
      return Results.Ok(people);
    });

    route.MapPut("{id:guid}", async (Guid id, PersonRequest req, PersonContext context, CancellationToken ct) =>
    {
      var person = await context.People.FirstOrDefaultAsync(x => x.Id == id);

      if (person == null) return Results.NotFound();

      person.changeName(req.name);
      await context.SaveChangesAsync(ct);
      return Results.Ok(person);
    });

        route.MapDelete("{id:guid}", async (Guid id, PersonContext context, CancellationToken ct) =>
    {
      var person = await context.People.FirstOrDefaultAsync(x => x.Id == id);

      if (person == null) return Results.NotFound();

      person.setInactive();
      await context.SaveChangesAsync(ct);
      return Results.Ok($"Usuário desativado {person}");
    });
  }
}