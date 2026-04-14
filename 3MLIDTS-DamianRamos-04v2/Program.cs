using _3MLIDTS_DamianRamos_04;
using System;
using System.Windows.Forms;

namespace _3MLIDTS_DamianRamos_04v2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}