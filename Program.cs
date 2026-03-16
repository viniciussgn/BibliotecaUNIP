using System;
using System.Windows.Forms;
using BibliotecaPIM.Forms;

namespace BibliotecaPIM
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmLogin());
        }
    }
}
