using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zenCRM.Helpers;
using zenCRM.Models;

namespace zenCRM.Classes
{
    class Updater
    {


        public static void GetClientsFromCloud()
        {

            var request = new Request();
            request.Verb = "GET";
            request.URL = "http://localhost:1234/";

            request.HttpRequest.Headers.Add("Authentication", "d");

            var response = request.Execute();

            Console.WriteLine(response);

            List<Client> clients = JsonConvert.DeserializeObject<List<Client>>((string)response);

            Client.AddClients(clients);
            using (var db = new DatabaseContext())
                clients.ForEach(c => { c.IsSynced = true; c.Save(db); });
        }


        public static void UploadClientsToCloud()
        {
            using (var db = new DatabaseContext())
            {
                List<Client> clients = Client.GetUnSyncedClients(db);
                string json = JsonConvert.SerializeObject(clients.ToArray());
                var request = new Request();
                request.HttpRequest.Headers.Add("Authentication", "d");

                var response = request.Execute("http://localhost:1234/string", json, "POST");

                if (response.ToString() == "ok")
                {
                    clients.ToList().ForEach(c => { c.IsSynced = true; c.Save(db); });
                }
                Console.WriteLine(response);
            }

        }
    }
}
