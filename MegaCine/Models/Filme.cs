namespace MegaCine.Models;

public class Filme
{
    private string titulo;
    private string diretor;
    private int duracaoMinutos;
    private string genero;
    private int anoLancamento;
    private string classificacao;

    public Filme(string titulo, string diretor, int duracaoMinutos, string genero, int anoLancamento, string classificacao)
    {
        this.titulo = titulo;
        this.diretor = diretor;
        this.duracaoMinutos = duracaoMinutos;
        this.genero = genero;
        this.anoLancamento = anoLancamento;
        this.classificacao = classificacao;
    }

    public string Titulo
    {
        get{ return titulo; }
        set{ titulo = value; }
    }

    public string Diretor
    {
        get{ return diretor; }
        set{ diretor = value; }
    }

    public int DuracaoMinutos
    {
        get{ return DuracaoMinutos; }
        set{ duracaoMinutos = value; }
    }

    public string Genero
    {
        get{ return Genero; }
        set{ genero = value; }
    }

    public int AnoLancamento
    {
        get{ return AnoLancamento; }
        set{ anoLancamento = value; }
    }

    public string Classificacao
    {
        get{ return Classificacao; }
        set{ classificacao = value; }
    }

    public string getDuracaoFormatada()
    {
        int horas = duracaoMinutos / 60;
        int minutos = duracaoMinutos % 60;
        return $"{horas}h{minutos}min";
    }

    public bool PodeAssistir(int idadeEspectador)
    {
        if(classificacao == "Livre") return true;
        int idadeMinima = int.Parse(classificacao);
        return idadeEspectador >= idadeMinima;
    }

    public void ExibirInformacoes()
    {
        Console.WriteLine("\n=== INFORMAÇÕES DO FILME ===");
        Console.WriteLine($"Título: {titulo}");
        Console.WriteLine($"Diretor: {diretor}");
        Console.WriteLine($"Duração: {getDuracaoFormatada()}");
        Console.WriteLine($"Genêro: {genero}");
        Console.WriteLine($"Ano: {anoLancamento}");
        Console.WriteLine($"Classificação: {classificacao}");
    }
    
}