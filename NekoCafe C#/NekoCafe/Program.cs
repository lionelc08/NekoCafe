using System;
using System.Windows.Forms;

namespace NekoCafe
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (FrmLogin login = new FrmLogin())
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;   // cerraron el login: el programa termina
            }

            Application.Run(new FrmPrincipal());
        }
    }
}