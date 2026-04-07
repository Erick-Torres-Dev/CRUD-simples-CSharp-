using Microsoft.Extensions.FileSystemGlobbing.Internal.Patterns;
using Person.Data;
using Person.Models;
using Microsoft.EntityFrameworkCore; // 

namespace Person.Routes;

public static class PersonRoute
{
    public static void PersonRoutes(this WebApplication app)
    {
        var route = app.MapGroup(prefix: "person");

        route.MapPost(pattern: "",
        async (PersonRequest req, PersonContext context) =>

        {
            var person = new PersonModel(req.name);
            await context.AddAsync(person);
            await context.SaveChangesAsync();
        }
        );

        route.MapGet(pattern: "", async (PersonContext context) => // 
        {
            var people = await context.People.ToListAsync(); // 
            return Results.Ok(people);
        }
        );
        route.MapPut(pattern: "{id:guid}",
    async (Guid id, PersonRequest req, PersonContext context) =>
    {
        var person = await context.People.FirstOrDefaultAsync(x => x.Id == id);

        if (person == null)
            return Results.NotFound();

        // Remove o antigo
        context.People.Remove(person);

        // Cria um novo com o mesmo ID
        var updatedPerson = new PersonModel(req.name)
        {
            Id = id
        };

        await context.People.AddAsync(updatedPerson);
        await context.SaveChangesAsync();

        return Results.Ok(updatedPerson);
    });
        route.MapDelete(pattern: "{id:guid}",
        async (Guid id, PersonContext context) =>
        {
            var person = await context.People.FirstOrDefaultAsync(x => x.Id == id);

            if (person == null)
                return Results.NotFound();

            context.People.Remove(person);
            await context.SaveChangesAsync();

            return Results.NoContent();
        });
    }

    // app.MapPost(pattern; "person", () =>)
    // app.MapGet(pattern; "person", () =>)
    // app.MapDelete(pattern; "person", () =>)

    //app.MapGet(pattern: "/", () => Results.Redirect(url:"/Person"));
    //app.MapGet(pattern: "person", () => new PersonModel(name: "Erick"));

}