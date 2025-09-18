using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScreenSound.API.Requests;
using ScreenSound.API.Responses;
using ScreenSound.Banco;
using ScreenSound.Shared.Dados.Banco;
using ScreenSound.Shared.Modelos.Modelos;

namespace ScreenSound.API.Endpoints;

public static class ArtistasExtensions
{
    public static void AddEndPointsArtistas(this WebApplication app)
    {
        #region Endpoint Artistas
        app.MapGet("/Artistas", ([FromServices] ScreenSoundContext context) =>
        {
            return Results.Ok(EntityListToResponseList(context.Artistas));
        });

        app.MapGet("/Artistas/{nome}", ([FromServices] ScreenSoundContext context, string nome) =>
        {
            var artista = context.Artistas
                                .Include(a => a.Musicas)
                                .FirstOrDefault(a => a.Nome.ToUpper().Equals(nome.ToUpper()));

            if (artista is null) return Results.NotFound();

            return Results.Ok(artista);
        });

        app.MapPost("/Artistas", ([FromServices] DAL<Artista> artistaDAL, [FromBody] ArtistaRequest artistaRequest) =>
        {
            if (artistaRequest.nome is null || artistaRequest.bio is null) return Results.BadRequest();

            var artista = new Artista(artistaRequest.nome, artistaRequest.bio);

            artistaDAL.Adicionar(artista);
            return Results.Ok();
        });

        app.MapDelete("/Artistas/{id}", ([FromServices] DAL<Artista> artistaDAL, int id) =>
        {
            var artista = artistaDAL.RecuperarPor(a => a.Id == id);

            if (artista is null) return Results.NotFound();

            artistaDAL.Deletar(artista);
            return Results.NoContent();
        });

        app.MapPut("/Artistas", ([FromServices] DAL<Artista> dal, [FromBody] ArtistaRequestEdit artistaRequestEdit) =>
        {
            var artistaAAtualizar = dal.RecuperarPor(a => a.Id == artistaRequestEdit.id);

            if (artistaAAtualizar is null) return Results.NotFound();

            if (artistaRequestEdit.nome is not null) artistaAAtualizar.Nome = artistaRequestEdit.nome;
            if (artistaRequestEdit.bio is not null) artistaAAtualizar.Bio = artistaRequestEdit.bio;

            dal.Atualizar(artistaAAtualizar);
            return Results.Ok();
        });
        #endregion
    }

    private static ICollection<ArtistaResponse> EntityListToResponseList(IEnumerable<Artista> listaDeArtistas)
    {
        return listaDeArtistas.Select(a => EntityToResponse(a)).ToList();
    }

    private static ArtistaResponse EntityToResponse(Artista artista)
    {
        return new ArtistaResponse(artista.Id, artista.Nome, artista.Bio, artista.FotoPerfil);
    }
}
