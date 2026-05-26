namespace MegaCine.Models;

public class Sessao
{
    private Filme filme;
    private Sala sala;
    private DateTime horario;
    private double precoIngresso;
    private bool[,] poltronasOcupadas;

    public Sessao(Filme filme, Sala sala, DateTime horario, double precoIngresso)
    {
        this.filme = filme;
        this.sala = sala;
        this.horario = horario;
        this.precoIngresso = precoIngresso;
        poltronasOcupadas = new bool[sala.QtdeFileira, sala.QtdePoltronasPorFileira];
    }


    public Filme Filme => filme;
    public Sala Sala => sala;
    public DateTime Horario => horario;
    public double PrecoIngresso
    {
        get => precoIngresso;
        set => precoIngresso = value;
    }

    
}