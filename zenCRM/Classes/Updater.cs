using JsonRequest;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zenCRM.Models;

namespace zenCRM.Classes
{
    class Updater
    {


        public static void GetClients()
        {

            var request = new Request();
            request.Verb = "GET";
            request.URL = "http://localhost:1234/";

            request.HttpRequest.Headers.Add("Authentication", "d");

            var response = request.Execute();

            Console.WriteLine(response);

            List<Client> clients = JsonConvert.DeserializeObject<List<Client>>((string)response);

            Client.AddClients(clients);
            //clients.ForEach(c => { c.IsSynced = true; c.Save(); });
        }


        public static void UploadClients()
        {
            IQueryable<Client> clients = Client.GetUnSyncedClients();
            string json = JsonConvert.SerializeObject(clients.ToArray());
            var request = new Request();
            request.HttpRequest.Headers.Add("Authentication", "d");

            var response = request.Execute("http://localhost:1234/string", json, "POST");

            if (response.ToString() == "ok")
            {
                clients.ToList().ForEach(c => { c.IsSynced = true; c.Save(); });
            }
            Console.WriteLine(response);
        }
    }
}
