namespace Alura.Filmes;

// Criar uma classe que representa um filme, com dados como seu titulo, duração e elenco. Após isso, colocá-la no namespace Alura.Filmes.

class Filme
{
    public string Titulo { get; }
    public int Duracao { get; }
    public List<Artista> Elenco {  get; }

    public string resumo => $"Filme: {Titulo} - Duração: {Duracao}";
    public Filme(string titulo, int duracao, List<Artista> elenco)
    {
        Titulo = titulo;    
        Duracao = duracao;
        if (elenco == null) 
        { 
            Elenco = new List<Artista>();
        } else
        {
            Elenco = elenco;
            foreach (var artista in Elenco) {
                artista.AdicionarFilme(this);
            }
        }
    }

    public void AdicionarArtista(Artista artista) 
    {
        Elenco.Add(artista);
        if (!artista.ondeAtuou.Contains(this))
        {
            artista.AdicionarFilme(this);
        }
        Console.WriteLine($"{artista} adicionado/a ao elenco.");
    }

    public void ListarElenco()
    {
        if (Elenco.Count == 0)
        {
            Console.WriteLine("Elenco vazio.");
        }
        else
        {
            Console.WriteLine("Elenco: ");
            foreach (var ator in Elenco)
            {
                Console.WriteLine(ator.Nome);
            }
        }
    }
}