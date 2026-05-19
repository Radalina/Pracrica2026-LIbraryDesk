using System;
using System.Windows.Forms;
using Library.Forms; // Asigură-te că ai acest using pentru a vedea folderul cu formulare

namespace Library
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Aceasta este linia critică:
            // In loc sa pornim direct Mainform,pornim cu LoginForm
            Application.Run(new LoginForm());
        }
    }
}