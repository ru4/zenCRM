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
        static string serverAddress = Properties.Settings.Default.ServerAddress;

        public static void GetClientsFromCloud()
        {
            var request = new Request();
            request.Verb = "GET";
            request.URL = serverAddress;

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

                var response = request.Execute($"{serverAddress}string", json, "POST");

                if (response.ToString() == "ok")
                {
                    clients.ToList().ForEach(c => { c.IsSynced = true; c.Save(db); });
                }
                Console.WriteLine(response);
            }

        }
    }
}
