using System;
using System.Windows.Forms;
using GroceryStore.GUI.Forms;

namespace GroceryStore
{
    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            LoginForm loginForm = new LoginForm();
            Application.Run(loginForm);

            if (loginForm.IsAuthenticated)
            {
                Application.Run(new DashboardForm());
            }
        }
    }
}