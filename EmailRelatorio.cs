using System.Net;
using System.Net.Mail;
using System.Text;

namespace MonitorAtividades;

internal static class EmailRelatorio
{
    public static void Enviar(MailAddress endereco, string senhaDeApp, string resumo)
    {
        // O endereço autenticado é também o destinatário do relatório.
        using MailMessage mensagem = new MailMessage(endereco, endereco);
        mensagem.Subject = "Monitor de Atividades - Resumo da sessão";
        mensagem.Body = resumo;
        mensagem.SubjectEncoding = Encoding.UTF8;
        mensagem.BodyEncoding = Encoding.UTF8;

        using SmtpClient cliente = new SmtpClient("smtp.gmail.com", 587);
        cliente.EnableSsl = true;
        cliente.Credentials = new NetworkCredential(endereco.Address, senhaDeApp);
        cliente.Timeout = 15000;
        cliente.Send(mensagem);
    }
}
