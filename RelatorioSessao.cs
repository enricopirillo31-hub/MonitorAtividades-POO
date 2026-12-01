using System.Globalization;
using System.Text;

namespace MonitorAtividades;

internal class RelatorioSessao
{
    private static readonly CultureInfo CulturaCsv = CultureInfo.GetCultureInfo("pt-BR");
    private readonly DateTimeOffset inicioSessao;
    private readonly IReadOnlyList<IntervaloAtividade> intervalos;

    public RelatorioSessao(DateTimeOffset inicioSessao, IReadOnlyList<IntervaloAtividade> intervalos)
    {
        this.inicioSessao = inicioSessao;
        this.intervalos = intervalos;
    }

    public string GerarResumo()
    {
        Dictionary<string, TimeSpan> totais = new(StringComparer.OrdinalIgnoreCase);
        TimeSpan duracaoSessao = TimeSpan.Zero;

        foreach (IntervaloAtividade intervalo in intervalos) //procura na lista a atividade que foi trocada
        {
            totais.TryGetValue(intervalo.Aplicacao, out TimeSpan tempoAcumulado);
            totais[intervalo.Aplicacao] = tempoAcumulado + intervalo.Duracao;
            duracaoSessao += intervalo.Duracao; //adiciona o tempo que foi utilizado o app na tabela
        }

        StringBuilder resumo = new StringBuilder();//gerar texto formatado
        resumo.AppendLine("Monitor de Atividades · Resumo da sessão"); 
        resumo.AppendLine($"Início: {inicioSessao:dd/MM/yyyy HH:mm:ss}");
        resumo.AppendLine($"Duração: {duracaoSessao.ToString(@"hh\:mm\:ss")}");
        resumo.AppendLine();
                                                               //OrderByDescending: ordena do maior para o menor usando o tempo de cada aplicativo
        foreach (KeyValuePair<string, TimeSpan> item in totais.OrderByDescending(item => item.Value)) //Se uma entrada for opera com 8 segundos, item.Key é "opera" e item.Value é o TimeSpan de 8 segundos.
        {
            resumo.AppendLine($"- {item.Key}: {item.Value.TotalSeconds.ToString("F1", CulturaCsv)} s");
        }

        return resumo.ToString(); //devolve uma string que vai aparecer no man
    }

    public string SalvarLog(string pasta)
    {
        Directory.CreateDirectory(pasta);
        string caminho = Path.Combine(pasta, $"sessao_{inicioSessao:yyyy-MM-dd_HH-mm-ss-fffffff}.csv");
        List<string> linhas = new() { "aplicacao;inicio;fim;duracao_segundos" };

        foreach (IntervaloAtividade intervalo in intervalos)
        {
            string nome = intervalo.Aplicacao.Replace("\"", "\"\"");
            DateTimeOffset inicio = inicioSessao + intervalo.Inicio;
            DateTimeOffset fim = inicioSessao + intervalo.Fim;
            string duracao = intervalo.Duracao.TotalSeconds.ToString("F3", CulturaCsv);
            linhas.Add($"\"{nome}\";{inicio:O};{fim:O};{duracao}");
        }

        File.WriteAllLines(caminho, linhas, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        return caminho;
    }
}
