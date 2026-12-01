using System.Diagnostics;
using System.Net.Mail;
using System.Text;

namespace MonitorAtividades;

internal class Program
{
    private const int IntervaloAmostragemMs = 500;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Monitor de Atividades");
        Console.WriteLine("A sessão registra os nomes dos processos das janelas em primeiro plano.");
        Console.WriteLine("Pressione ENTER para iniciar ou qualquer outra tecla para sair.");
        if (Console.ReadKey(intercept: true).Key != ConsoleKey.Enter)//ver se foi enter apertado ou nao
        {
            return;//se apertar outra tecla sai
        }

        Console.WriteLine("Monitorando. Volte a este console e pressione ENTER para encerrar.");
        DateTimeOffset inicioSessao = DateTimeOffset.Now;//tipo da variável. Esse tipo já vem no .NET e guarda data, hora e a diferença em relação ao UTC.
        Stopwatch relogio = Stopwatch.StartNew(); //relogio para cronometrar
        MonitorAtividade monitor = new MonitorAtividade(JanelaAtivaWindows.ObterNomeAplicacao());// cria um objeto monitor onde vai ser salvo nome janela

        while (true)
        {
            Thread.Sleep(IntervaloAmostragemMs);//conta os 500 ms
            string aplicacao = JanelaAtivaWindows.ObterNomeAplicacao();//pega o nome da janela 
            monitor.RegistrarAmostra(aplicacao, relogio.Elapsed); //chama o metodo para salvar janela e tempo utilizado

            if (Console.KeyAvailable && Console.ReadKey(intercept: true).Key == ConsoleKey.Enter) //fica vendo se aperta enter para fechar
            {
                break;
            }
        }

        RelatorioSessao relatorio = new RelatorioSessao(inicioSessao, monitor.Encerrar(relogio.Elapsed)); //cria objeto relatorio
        string resumo = relatorio.GerarResumo(); //gera o resumo e salva na variavel resumo
        Console.WriteLine();
        Console.WriteLine(resumo);//mostra o resumo

        string pasta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), //salvar pasta 
            "MonitorAtividades", "logs");
        try
        {
            string caminho = relatorio.SalvarLog(pasta);
            Console.WriteLine($"Log salvo em: {caminho}");
        }
        catch (Exception erro) when (erro is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Falha ao salvar o log: {erro.Message}");
        }

        OferecerEnvio(resumo); //enviar email 
    }

    private static void OferecerEnvio(string resumo)
    {
        Console.Write("Enviar o resumo para seu próprio Gmail? [s/N] ");
        string? resposta = Console.ReadLine();
        if (!string.Equals(resposta?.Trim(), "s", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        Console.Write("Endereço do seu Gmail: ");
        if (!MailAddress.TryCreate(Console.ReadLine(), out MailAddress? endereco))
        {
            Console.WriteLine("Endereço de e-mail inválido.");
            return;
        }

        Console.Write("Senha de app do Google: ");
        string senhaDeApp = LerSenhaDeApp();
        if (senhaDeApp.Length == 0)
        {
            Console.WriteLine("Envio cancelado.");
            return;
        }

        try
        {
            EmailRelatorio.Enviar(endereco, senhaDeApp, resumo);
            Console.WriteLine("Resumo enviado por e-mail.");
        }
        catch (SmtpException erro)
        {
            Console.WriteLine($"Falha no envio do e-mail: {erro.Message}");
        }
    }

    private static string LerSenhaDeApp()
    {
        StringBuilder senha = new StringBuilder();
        ConsoleKeyInfo tecla = Console.ReadKey(intercept: true);
        while (tecla.Key != ConsoleKey.Enter)
        {
            if (tecla.Key == ConsoleKey.Backspace && senha.Length > 0)
            {
                senha.Length--;
            }
            else if (char.IsLetterOrDigit(tecla.KeyChar))
            {
                senha.Append(tecla.KeyChar);
            }

            tecla = Console.ReadKey(intercept: false);
        }

        Console.WriteLine();
        return senha.ToString();
    }
}
