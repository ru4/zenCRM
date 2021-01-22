using Microsoft.Win32;
using Nustache.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using zenCRM.Helpers;
using zenCRM.Models;

namespace zenCRM.Classes
{
    class PrintClass
    {
        WebBrowser myWebBrowser = new WebBrowser();

        public  void printClient(Client client, IQueryable<IdImage> idImages)
        {
            var idImagesPrint = from m in idImages
                       let IdTypeText = IdType.GetName(m.IdType.ToString())
                       select new { m.IdDateExp, m.IdDateIssue,m.IdNo, IdTypeText };


            string hasFingerPrint = String.IsNullOrWhiteSpace(client.FpTemplate) ? "لا" : "نعم";
            string templatPath = @"../../PrintTemplates/";

            string templatPathFile = templatPath + "ClientPrintTemplate.html";
            var html = Render.FileToString(templatPathFile, new { client = client, ids = idImagesPrint, hasFingerPrint= hasFingerPrint });


            
            myWebBrowser.DocumentCompleted += myWebBrowser_DocumentCompleted;
            myWebBrowser.DocumentText = html;
        }
        private void myWebBrowser_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            
            string keyName = @"Software\Microsoft\Internet Explorer\PageSetup";
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(keyName, true))
            {
                if (key != null)
                {
                    string old_footer = (string)key.GetValue("footer");
                    string old_header = (string)key.GetValue("header");
                    key.SetValue("footer", "");
                    key.SetValue("header", "");
                    myWebBrowser.Parent = Utilities.tabControl; 
                    myWebBrowser.ShowPrintPreviewDialog();
                    key.SetValue("footer", old_footer);
                    key.SetValue("header", old_header);
                }
            }
        }
    }
}
