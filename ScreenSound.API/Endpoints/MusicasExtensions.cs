using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScreenSound.API.Requests;
using ScreenSound.API.Responses;
using ScreenSound.Banco;
using ScreenSound.Shared.Dados.Banco;
using ScreenSound.Shared.Modelos.Modelos;

namespace ScreenSound.API.Endpoints;

public static class MusicasExtensions
{
    public static void AddEndPointsMusicas(this WebApplication app)
    {
        #region Endpoint Musicas
        app.MapGet("/Musicas", ([FromServices] ScreenSoundContext context) =>
        {
            var musicas = context.Musicas.Include(m => m.Artista);

            return Results.Ok(EntityListToResponseList(musicas));
        });

        app.MapGet("/Musicas/{nomeMusica}", ([FromServices] ScreenSoundContext context, string nomeMusica) =>
        {
            var musica = context.Musicas.Where(a => a.Nome.ToUpper().Equals(nomeMusica.ToUpper()));

            if (musica is null) return Results.NotFound();

            return Results.Ok(musica);
        });

        app.MapPost("/Musicas", ([FromServices] DAL<Musica> dal, [FromServices] DAL<Genero> dalGenero, [FromBody] MusicaRequest musicaRequest) =>
        {
            if (musicaRequest.nome is null || musicaRequest.anoLancamento is null) return Results.BadRequest();

            var musica = new Musica(musicaRequest.nome, musicaRequest.anoLancamento.Value)
            {
                Generos = musicaRequest.Generos is not null ? GeneroRequestConverter(musicaRequest.Generos, dalGenero) : new List<Genero>()
            };

            dal.Adicionar(musica);
            return Results.Ok();
        });

        app.MapDelete("/Musicas/{id}", ([FromServices] DAL<Musica> dal, int id) =>
        {
            var musicaASerDeletada = dal.RecuperarPor(a => a.Id == id);

            if (musicaASerDeletada is null) return Results.NotFound();

            dal.Deletar(musicaASerDeletada);
            return Results.Ok();
        });

        app.MapPut("/Musicas", ([FromServices] DAL<Musica> dal, [FromBody] MusicaRequestEdit musicaRequestEdit) =>
        {
            var musicaAAtualizar = dal.RecuperarPor(a => a.Id == musicaRequestEdit.id);

            if (musicaAAtualizar is null) return Results.NotFound();

            if (musicaRequestEdit.nome is not null)  musicaAAtualizar.Nome = musicaRequestEdit.nome;
            if (musicaRequestEdit.anoLancamento.HasValue) musicaAAtualizar.AnoLancamento = musicaRequestEdit.anoLancamento.Value;

            dal.Atualizar(musicaAAtualizar);
            return Results.Ok();
        });
        #endregion
    }

    private static ICollection<Genero> GeneroRequestConverter(ICollection<GeneroRequest> generos, DAL<Genero> dalGenero)
    {
        var generosConvertidos = new List<Genero>();
        foreach (var item in generos)
        {
            var entity = RequestToEntity(item);
            var genero = dalGenero.RecuperarPor(g => g.Nome.ToUpper().Equals(item.Nome.ToUpper()));

            if (genero is not null)
            {
                generosConvertidos.Add(genero);
            }
            else
            {
                generosConvertidos.Add(entity);
            }
        }

        return generosConvertidos;
    }

    private static Genero RequestToEntity(GeneroRequest genero)
    {
        return new Genero() { Nome = genero.Nome, Descricao = genero.Descrição};
    }

    private static ICollection<MusicaResponse> EntityListToResponseList(IEnumerable<Musica> listaMusicas)
    {
        return listaMusicas.Select(a => EntityToResponse(a)).ToList();
    }

    private static MusicaResponse EntityToResponse(Musica musica)
    {
        return new MusicaResponse(musica.Id, musica.Nome, musica.Artista.Id, musica.Artista.Nome);
    }
}
