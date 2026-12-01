using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace MonitorAtividades;

internal static class JanelaAtivaWindows
{
    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern uint GetWindowThreadProcessId(IntPtr janela, out uint processoId);

    public static string ObterNomeAplicacao()
    {
        IntPtr janela = GetForegroundWindow();
        if (janela == IntPtr.Zero)
        {
            return "Sem janela em primeiro plano";
        }

        // O retorno identifica a thread. O PID chega pela variável marcada com out.
        uint threadId = GetWindowThreadProcessId(janela, out uint processoId);
        if (threadId == 0 || processoId == 0)
        {
            return "Aplicação não identificada";
        }

        try
        {
            using Process processo = Process.GetProcessById((int)processoId);
            return processo.ProcessName;
        }
        catch (Exception erro) when (erro is ArgumentException or InvalidOperationException or Win32Exception)
        {
            // O processo pode ter sido encerrado entre a consulta da janela e a do nome.
            return "Aplicação não identificada";
        }
    }
}
