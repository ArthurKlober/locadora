namespace Alura.Filmes;

class Artista
{
    public string Nome { get; }
    public int Idade { get; }
    public List<Filme> ondeAtuou { get; set; }
    public int QuantidadeDeFilmes => ondeAtuou.Count;

    public Artista(string nome, int idade)
    {
        Nome = nome;
        Idade = idade;
        ondeAtuou = new List<Filme>();
    }

    public void AdicionarFilme(Filme filme) 
    {
        ondeAtuou.Add(filme);
    }

    public void MostrarFilmesAtuados()
    {

        if (this.ondeAtuou.Count == 0)
        {
            Console.WriteLine($"Nenhum filme encontrado na base para {this.Nome}");
            return;
        }

        Console.WriteLine($"Filmes de {this.Nome}:");
        foreach (var filme in ondeAtuou)
        {
            Console.WriteLine($"Filme: {filme.Titulo}");
        }
    }
}