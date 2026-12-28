using Xunit;
using System.Net;
using System.Reflection;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Agro.Tests;

// T01 (Habilitadora): la suite corre sobre la solución vacía y las capas de D01 respetan sus dependencias.
public class T01SolucionTests
{
    private static Assembly Capa(string nombre) => Assembly.Load(nombre);

    [Fact]
    public void T01_la_suite_carga_las_cuatro_capas()
    {
        foreach (var capa in new[] { "Agro.Domain", "Agro.Application", "Agro.Infrastructure", "Agro.Api" })
        {
            Assert.Equal(capa, Capa(capa).GetName().Name);
        }
    }

    [Theory]
    [InlineData("Agro.Domain", new string[0])]
    [InlineData("Agro.Application", new[] { "Agro.Domain" })]
    [InlineData("Agro.Infrastructure", new[] { "Agro.Application", "Agro.Domain" })]
    [InlineData("Agro.Api", new[] { "Agro.Application", "Agro.Domain", "Agro.Infrastructure" })]
    public void T01_cada_capa_depende_solo_de_las_de_adentro(string capa, string[] permitidas)
    {
        var referencias = Capa(capa).GetReferencedAssemblies()
            .Select(r => r.Name!)
            .Where(n => n.StartsWith("Agro.", StringComparison.Ordinal))
            .ToArray();

        Assert.All(referencias, r => Assert.Contains(r, permitidas));
    }

    [Fact]
    public async Task T01_la_api_arranca_en_el_host_de_pruebas()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var respuesta = await client.GetAsync("/");

        // La API vacía todavía no tiene endpoints: responde, y responde 404.
        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }
}
