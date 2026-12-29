using System;
using System.Windows.Forms;
using MiniShopSalesManagement.Data;

namespace MiniShopSalesManagement
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            DataStore.LoadAll();

            Application.Run(new MainForm());
        }
    }
}
