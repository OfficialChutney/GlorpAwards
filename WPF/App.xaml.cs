using Microsoft.Extensions.Configuration;
using System.Configuration;
using System.Data;
using System.Runtime.InteropServices;
using System.Windows;

namespace WPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();

        [DllImport("kernel32.dll")]
        private static extern bool FreeConsole();
        public App()
        {

            AllocConsole();

        }

        protected override void OnExit(ExitEventArgs e)
        {
            FreeConsole(); // optional
            base.OnExit(e);
        }


    }

}
