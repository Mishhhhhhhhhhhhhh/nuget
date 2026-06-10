using System;
using System.Windows.Forms;
using StroiMaterialy.Forms;

namespace StroiMaterialy
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormLogin());
        }
    }
}
