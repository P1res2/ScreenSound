using ScreenSound.Banco;
using ScreenSound.Shared.Dados.Banco;
using ScreenSound.Shared.Modelos.Modelos;

namespace ScreenSound.Menus;

internal class MenuMostrarMusicasPorAno : Menu
{
    public override void Executar(DAL<Artista> artistaDAL)
    {
        base.Executar(artistaDAL);
        ExibirTituloDaOpcao("Mostrar Musica Por Ano");

        Console.Write("Qual o ano das musicas: ");
        int anoLancamento = int.Parse(Console.ReadLine()!);

        var musicaDAL = new DAL<Musica>(new ScreenSoundContext());

        var listaDeMusicas = musicaDAL.ListarPor(musica => musica.AnoLancamento.Equals(anoLancamento));

        Console.WriteLine($"Musicas lançadas no ano >>> {anoLancamento}");
        if (listaDeMusicas.Any())
        {
            foreach (var musica in listaDeMusicas)
            {
                musica.ExibirFichaTecnica();
            }
            Console.WriteLine("\nDigite uma tecla para voltar ao menu principal");
            Console.ReadKey();
            Console.Clear();
        }
        else
        {
            Console.WriteLine($"\nO ano {anoLancamento} não foi encontrada!");
            Console.WriteLine("Digite uma tecla para voltar ao menu principal");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
