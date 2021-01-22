using System;
using System.IO;
using System.Windows.Forms;
using zenCRM.Classes;

namespace zenCRM
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
           // Database db = new Database();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Master());



        }


    }
}
