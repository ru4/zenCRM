using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Net.NetworkInformation;

namespace zenCRM.Helpers
{
    class ConnectionCheck
    {
        public event EventHandler<ProgressChangedArgs> ProgressChanged;
        private int failerCount = 3;
        protected void OnProgressChanged(ProgressChangedArgs e)
        {
            if (ProgressChanged != null)
            {
                ProgressChanged(this, e);
            }
        }

        public void StartWork()
        {
            while (true)
            {
                if (CheckInternetConnection() == false)
                    OnProgressChanged(new ProgressChangedArgs("غير متصل بالانترنت"));
                else
                    OnProgressChanged(new ProgressChangedArgs("متصل بالانترنت"));
                Thread.Sleep(30000);
            }

        }

        private Boolean CheckInternetConnection()
        {
            using (var ping = new Ping())
            {
                try
                {
                    var reply = ping.Send("www.google.com");
                    if (reply != null && reply.Status != IPStatus.Success)
                    {
                        // Raise an event
                        // you might want to check for consistent failures 
                        // before signalling a the Internet is down
                        while (failerCount > 0)
                        {
                            failerCount--;
                            Console.WriteLine("try connection");
                            Thread.Sleep(3000);
                            CheckInternetConnection();
                            
                        }
                        return false;
                    }
                }
                catch
                {
                    return false;
                }

            }
            return true;
        }
    }



    public class ProgressChangedArgs : EventArgs
    {
        public string Progress { get; private set; }
        public ProgressChangedArgs(string progress)
        {
            Progress = progress;
        }
    }
}
