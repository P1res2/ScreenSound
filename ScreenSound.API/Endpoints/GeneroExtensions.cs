using Microsoft.AspNetCore.Mvc;
using ScreenSound.API.Requests;
using ScreenSound.Banco;
using ScreenSound.Shared.Dados.Banco;
using ScreenSound.Shared.Modelos.Modelos;

namespace ScreenSound.API.Endpoints;

public static class GeneroExtensions
{
    public static void AddEndPointsGeneros(this WebApplication app)
    {
        app.MapGet("/Generos", ([FromServices] ScreenSoundContext context) =>
        {
            var generos = context.Generos.ToList();
            return Results.Ok(generos);
        });

        app.MapGet("/Generos/{nomeGenero}", ([FromServices] ScreenSoundContext context, string nomeGenero) =>
        {
            var genero = context.Generos.FirstOrDefault(g => g.Nome.ToUpper().Equals(nomeGenero.ToUpper()));
            if (genero is null) return Results.NotFound();
            return Results.Ok(genero);
        });

        app.MapPost("/Generos", ([FromServices] DAL<Genero> dal, [FromBody] GeneroRequest genero) =>
        {
            if (genero is null || string.IsNullOrEmpty(genero.Nome)) return Results.BadRequest();
            var generoARegistrar = new Genero() { Nome = genero.Nome, Descricao = genero.Descrição};

            dal.Adicionar(generoARegistrar);
            return Results.Ok();
        });
    }
}
