namespace MonitorAtividades;

internal class IntervaloAtividade
{
    public string Aplicacao { get; }
    public TimeSpan Inicio { get; }
    public TimeSpan Fim { get; }
    public TimeSpan Duracao => Fim - Inicio;

    public IntervaloAtividade(string aplicacao, TimeSpan inicio, TimeSpan fim)
    {
        Aplicacao = aplicacao;
        Inicio = inicio;
        Fim = fim;
    }
}

internal class MonitorAtividade
{
    private readonly List<IntervaloAtividade> intervalos = new();
    private string aplicacaoAtual;
    private TimeSpan inicioDoIntervalo;

    public MonitorAtividade(string primeiraAplicacao)//construtor
    {
        aplicacaoAtual = primeiraAplicacao;
        inicioDoIntervalo = TimeSpan.Zero;
    }

    public void RegistrarAmostra(string aplicacao, TimeSpan instante)
    {
        if (aplicacao == aplicacaoAtual) //se app atual for igual ao app que veio do main só retorna
        {
            return;
        }

        FecharIntervalo(instante);//se nn fecha o intervalo da que tava
        aplicacaoAtual = aplicacao;//e a que chegou vira atual
    }

    public IReadOnlyList<IntervaloAtividade> Encerrar(TimeSpan instante)
    {
        FecharIntervalo(instante);
        return intervalos;
    }

    private void FecharIntervalo(TimeSpan fim)
    {
        if (fim > inicioDoIntervalo) //para de contar o tempo
        {
            intervalos.Add(new IntervaloAtividade(aplicacaoAtual, inicioDoIntervalo, fim));
            inicioDoIntervalo = fim;
        }
    }
}
