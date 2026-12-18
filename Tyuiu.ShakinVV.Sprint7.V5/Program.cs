using System;
using System.Windows.Forms;

namespace Tyuiu.ShakinVV.Sprint7.V5
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMainVVSh());
        }
    }
}