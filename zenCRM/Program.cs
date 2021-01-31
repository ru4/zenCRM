using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using System.Windows.Forms;
using zenCRM.Classes;
using zenCRM.Helpers;
using zenCRM.Models;
using Timer = System.Windows.Forms.Timer;

namespace zenCRM
{
    static class Program
    {
        public static ConnectionCheck connectionCheck;

        public static Thread connectionCheckThread;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            if (!SingleInstance.Start())
            {
                SingleInstance.ShowFirstInstance();
                return;
            }

            if (Environment.OSVersion.Version.Major >= 6)
                SetProcessDPIAware();

            using (var db = new DatabaseContext())
            {
                db.Clients.ToList();
                db.IdImages.ToList();
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            LeaveIdleMessageFilter limf = new LeaveIdleMessageFilter();
            Application.AddMessageFilter(limf);

            StartConnectionCheckThread();

            Splash.ShowSplashScreen();

            Splash.CloseForm();

            LaunchApp();

            SingleInstance.Stop();

        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        static private void StartConnectionCheckThread()
        {
            connectionCheck = new ConnectionCheck();
            connectionCheckThread = new Thread(new ThreadStart(connectionCheck.StartWork));
            connectionCheckThread.IsBackground = true;
            connectionCheckThread.Start();
        }

        public static void LaunchApp()
        {
            
            LoginForm loginForm = new LoginForm();
            loginForm.Show();

            Application.Run();


        }
       

       
    }
}
