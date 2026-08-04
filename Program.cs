using Alura.Filmes;
//using Locadora.PlataformaA;
//using Locadora.PlataformaB;
using VideoA = Locadora.PlataformaA.Video;
using VideoB = Locadora.PlataformaB.Video;


Filme capitaoAmerica = new("Capitão América",300, null);
Filme homemDeFerro = new("Homem de Ferro", 320, null);
Filme homemAranha = new("Homem Aranha", 250, null);
Filme batman = new("Batman", 310, null);
Filme superman = new("Super Man", 290, null);

List<Filme> lista = [capitaoAmerica, homemDeFerro, homemAranha, batman, superman];

Artista arthur = new Artista("Arthur",25);
Artista giulia = new Artista("Giulia", 25);
superman.AdicionarArtista(arthur);
superman.AdicionarArtista(giulia);

foreach (Filme f in lista)
{
    Console.WriteLine($"Filme: {f.Titulo}");
    Console.WriteLine($"Duracao: {f.Duracao}");
    f.ListarElenco();
    Console.WriteLine();
}

arthur.MostrarFilmesAtuados();

//Locadora.PlataformaA.Video videoA = new();
//Locadora.PlataformaB.Video videoB = new();

// apelido para o Video de cada plataforma

VideoA video1 = new();
VideoB video2 = new();