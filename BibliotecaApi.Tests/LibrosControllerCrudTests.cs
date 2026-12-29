using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaApi.Api.Controllers;
using BibliotecaApi.Api.Data;
using BibliotecaApi.Api.Models;

namespace BibliotecaApi.Tests;

public class LibrosControllerCrudTests
{
    // Cada test usa su propia base en memoria. Se abre un contexto nuevo por paso
    // para comprobar lo que quedó guardado y no lo que está en seguimiento.
    private readonly string _baseDeDatos = Guid.NewGuid().ToString();

    private LibraryContext CrearContexto() =>
        new(new DbContextOptionsBuilder<LibraryContext>()
            .UseInMemoryDatabase(_baseDeDatos)
            .Options);

    private static Libro CrearLibro(int id = 0, string titulo = "Clean Code") => new()
    {
        Id = id,
        Titulo = titulo,
        Autor = "Robert Martin",
        ISBN = "978-0-132-35088-4",
        AnioPublicacion = 2008
    };

    private async Task<int> GuardarLibro()
    {
        await using var context = CrearContexto();
        var libro = CrearLibro();
        context.Libros.Add(libro);
        await context.SaveChangesAsync();
        return libro.Id;
    }

    [Fact]
    public async Task GetLibro_ReturnsLibro_WhenExists()
    {
        var id = await GuardarLibro();
        await using var context = CrearContexto();

        var result = await new LibrosController(context).GetLibro(id);

        Assert.Equal("Clean Code", result.Value?.Titulo);
    }

    [Fact]
    public async Task GetLibro_ReturnsNotFound_WhenDoesNotExist()
    {
        await using var context = CrearContexto();

        var result = await new LibrosController(context).GetLibro(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task PostLibro_ReturnsCreated_AndSavesLibro()
    {
        await using var context = CrearContexto();

        var result = await new LibrosController(context).PostLibro(CrearLibro());

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(LibrosController.GetLibro), created.ActionName);
        await using var verificacion = CrearContexto();
        Assert.Equal(1, await verificacion.Libros.CountAsync());
    }

    [Fact]
    public async Task PutLibro_ReturnsNoContent_AndUpdatesLibro()
    {
        var id = await GuardarLibro();
        await using var context = CrearContexto();

        var result = await new LibrosController(context).PutLibro(id, CrearLibro(id, "Clean Architecture"));

        Assert.IsType<NoContentResult>(result);
        await using var verificacion = CrearContexto();
        Assert.Equal("Clean Architecture", (await verificacion.Libros.FindAsync(id))?.Titulo);
    }

    [Fact]
    public async Task PutLibro_ReturnsBadRequest_WhenIdsDoNotMatch()
    {
        await using var context = CrearContexto();

        var result = await new LibrosController(context).PutLibro(1, CrearLibro(id: 2));

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task PutLibro_ReturnsNotFound_WhenDoesNotExist()
    {
        await using var context = CrearContexto();

        var result = await new LibrosController(context).PutLibro(99, CrearLibro(id: 99));

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task DeleteLibro_ReturnsNoContent_AndRemovesLibro()
    {
        var id = await GuardarLibro();
        await using var context = CrearContexto();

        var result = await new LibrosController(context).DeleteLibro(id);

        Assert.IsType<NoContentResult>(result);
        await using var verificacion = CrearContexto();
        Assert.False(await verificacion.Libros.AnyAsync());
    }

    [Fact]
    public async Task DeleteLibro_ReturnsNotFound_WhenDoesNotExist()
    {
        await using var context = CrearContexto();

        var result = await new LibrosController(context).DeleteLibro(99);

        Assert.IsType<NotFoundResult>(result);
    }
}
