using System;
using System.Collections.Generic;
using System.Data.Entity;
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
        public static Boolean isMin = false;
        public static ConnectionCheck connectionCheck;

        public static Thread connectionCheckThread;

        private static System.Threading.Mutex mutex = null;
        const string appName = "zenCRM";

        public static int logoutTimeOut = Properties.Settings.Default.LogoutTimeOut;
        public static Timer IdleTimer = new Timer();
        public static int MinuteMicroseconds = 60000* Properties.Settings.Default.LogoutTimeOut;
        static LoginForm loginForm = null;
        static Master master = null;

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

            using (var db = new DatabaseContext())
            {
                db.Clients.Load();
                db.IdImages.Load();
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            LeaveIdleMessageFilter limf = new LeaveIdleMessageFilter();
            Application.AddMessageFilter(limf);

            StartConnectionCheckThread();
            loginForm = new LoginForm();
            master = new Master();

            Splash.ShowSplashScreen();

            Splash.CloseForm();

            LaunchApp();

            SingleInstance.Stop();

        }

        static private void StartConnectionCheckThread()
        {
            connectionCheck = new ConnectionCheck();
            connectionCheckThread = new Thread(new ThreadStart(connectionCheck.StartWork));
            connectionCheckThread.IsBackground = true;
            connectionCheckThread.Start();
        }

        public static void LaunchApp()
        {
            Program.isMin = false;
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                SartTikcking();
                master.Show();
            }
            else
            {
                SopTikcking();
                _ = master.Handle;
            }



            bool createdNew;
            mutex = new System.Threading.Mutex(true, appName, out createdNew);
            if (createdNew) Application.Run();
        }
        static private void Application_Idle(Object sender, EventArgs e)
        {
            if (!IdleTimer.Enabled)     // not yet idling?
                IdleTimer.Start();
        }

        static private void TimeDone(object sender, EventArgs e)
        {
            SopTikcking();

            //MessageBox.Show("Auto logoff");

            master.Hide();
            LaunchApp();
        }

        static private void SopTikcking()
        {
            IdleTimer.Interval = MinuteMicroseconds;
            IdleTimer.Tick -= TimeDone;
            Application.Idle -= new EventHandler(Application_Idle);
            // not really necessary
            IdleTimer.Stop(); // not really necessary
        }
        static private void SartTikcking()
        {
            Application.Idle += new EventHandler(Application_Idle);
            IdleTimer.Interval = MinuteMicroseconds;    // One minute; change as needed
            IdleTimer.Tick += TimeDone;
            IdleTimer.Start();
        }
    }

    [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
    public class LeaveIdleMessageFilter : IMessageFilter
    {
        const int WM_NCLBUTTONDOWN = 0x00A1;
        const int WM_NCLBUTTONUP = 0x00A2;
        const int WM_NCRBUTTONDOWN = 0x00A4;
        const int WM_NCRBUTTONUP = 0x00A5;
        const int WM_NCMBUTTONDOWN = 0x00A7;
        const int WM_NCMBUTTONUP = 0x00A8;
        const int WM_NCXBUTTONDOWN = 0x00AB;
        const int WM_NCXBUTTONUP = 0x00AC;
        const int WM_KEYDOWN = 0x0100;
        const int WM_KEYUP = 0x0101;
        const int WM_MOUSEMOVE = 0x0200;
        const int WM_LBUTTONDOWN = 0x0201;
        const int WM_LBUTTONUP = 0x0202;
        const int WM_RBUTTONDOWN = 0x0204;
        const int WM_RBUTTONUP = 0x0205;
        const int WM_MBUTTONDOWN = 0x0207;
        const int WM_MBUTTONUP = 0x0208;
        const int WM_XBUTTONDOWN = 0x020B;
        const int WM_XBUTTONUP = 0x020C;

        // The Messages array must be sorted due to use of Array.BinarySearch
        static int[] Messages = new int[] {WM_NCLBUTTONDOWN,
            WM_NCLBUTTONUP, WM_NCRBUTTONDOWN, WM_NCRBUTTONUP, WM_NCMBUTTONDOWN,
            WM_NCMBUTTONUP, WM_NCXBUTTONDOWN, WM_NCXBUTTONUP, WM_KEYDOWN, WM_KEYUP,
            WM_LBUTTONDOWN, WM_LBUTTONUP, WM_RBUTTONDOWN, WM_RBUTTONUP,
            WM_MBUTTONDOWN, WM_MBUTTONUP, WM_XBUTTONDOWN, WM_XBUTTONUP};

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg == WM_MOUSEMOVE)  // mouse move is high volume
                return false;
            if (!Program.IdleTimer.Enabled)     // idling?
                return false;           // No
            if (Array.BinarySearch(Messages, m.Msg) >= 0)
                Program.IdleTimer.Stop();
            return false;
        }
    }
}
