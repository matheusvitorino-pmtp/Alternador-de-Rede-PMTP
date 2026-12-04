using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [STAThread]
        public static void Main(string[] args)
        {
            try
            {
                SetProcessDPIAware();
            }
            catch
            {
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                if (args.Length > 0 && string.Equals(args[0], "--admin", StringComparison.OrdinalIgnoreCase))
                {
                    if (!AdminForm.IsAdministrator())
                    {
                        MessageBox.Show("A configuracao precisa ser aberta como administrador.",
                            "Alternador de Rede PMTP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    Application.Run(new AdminForm());
                }
                else
                {
                    Application.Run(new MainForm());
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Ocorreu um erro inesperado:\r\n\r\n" + exception.Message,
                    "Alternador de Rede PMTP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
