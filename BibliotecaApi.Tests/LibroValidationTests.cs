using System.ComponentModel.DataAnnotations;
using BibliotecaApi.Api.Models;

namespace BibliotecaApi.Tests;

public class LibroValidationTests
{
    private static Libro CrearLibroValido() => new()
    {
        Titulo = "Clean Code",
        Autor = "Robert Martin",
        ISBN = "978-0-132-35088-4",
        AnioPublicacion = 2008
    };

    private static List<ValidationResult> Validar(Libro libro)
    {
        var errores = new List<ValidationResult>();
        Validator.TryValidateObject(libro, new ValidationContext(libro), errores, validateAllProperties: true);
        return errores;
    }

    [Fact]
    public void Libro_IsValid_WhenAllFieldsAreCorrect()
    {
        Assert.Empty(Validar(CrearLibroValido()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("9780132350884")]
    [InlineData("978-0-132-35088-X")]
    public void Libro_IsInvalid_WhenIsbnFormatIsWrong(string isbn)
    {
        var libro = CrearLibroValido();
        libro.ISBN = isbn;

        var error = Assert.Single(Validar(libro));
        Assert.Contains(nameof(Libro.ISBN), error.MemberNames);
    }

    [Theory]
    [InlineData(999)]
    [InlineData(2101)]
    public void Libro_IsInvalid_WhenYearIsOutOfRange(int anio)
    {
        var libro = CrearLibroValido();
        libro.AnioPublicacion = anio;

        var error = Assert.Single(Validar(libro));
        Assert.Equal("Año debe estar entre 1000 y 2100", error.ErrorMessage);
    }

    [Fact]
    public void Libro_IsInvalid_WhenTituloExceeds200Characters()
    {
        var libro = CrearLibroValido();
        libro.Titulo = new string('a', 201);

        var error = Assert.Single(Validar(libro));
        Assert.Contains(nameof(Libro.Titulo), error.MemberNames);
    }
}
