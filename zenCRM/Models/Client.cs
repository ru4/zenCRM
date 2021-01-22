using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SQLite;
using SubSonic;
using SubSonic.Schema;
using SubSonic.Repository;
using SubSonic.DataProviders;
using SubSonic.SqlGeneration.Schema;
using zenCRM.Helpers;

namespace zenCRM.Models
{
    public class Client
    {
        static IDataProvider provider = Database.provider;

        public Client()
        {

            // Set Defaults
            UId = String.Empty;
            Name = String.Empty;
            Mobile = String.Empty;
            Tel = String.Empty;
            Fax = String.Empty;
            Address = String.Empty;
            Notes = String.Empty;
            NameNormalizeArabic = String.Empty;
            FpTemplate = String.Empty;
            IsSynced = false;
            IsSuspended = false;


        }

        [SubSonicPrimaryKey]
        public int Id { get; set; }
        public string UId { get; set; }
        public string Name { get; set; }
        public string Tel { get; set; }
        public string Fax { get; set; }
        public string Address { get; set; }
        public string Notes { get; set; }
        public string Mobile { get; set; }
        public string NameNormalizeArabic { get; set; }
        public string FpTemplate { get; set; }
        public Boolean IsSynced { get; set; }
        public Boolean IsSuspended { get; set; }

        public DateTime? CreatedDate { get; set; }
        public DateTime? LastUpdatedDate { get; set; }

        public static Client Get(string UId)
        {


            var repository = new SimpleRepository(provider, SimpleRepositoryOptions.RunMigrations);
            var clients = from client in repository.All<Client>()
                          where client.UId == UId
                          select client;

            return clients.FirstOrDefault<Client>();

        }

        public Client Save()
        {
            var repository = new SimpleRepository(provider);
            repository.Add(this);
            return this;


        }
        public Client Update()
        {
            var repository = new SimpleRepository(provider);
            var x = repository.Update(this);
            return this;

        }

        public int DeleteFp()
        {
            var repository = new SimpleRepository(provider);
            this.FpTemplate = String.Empty;
            var x = repository.Update(this);
            return x;

        }

        public int Suspend()
        {
            var repository = new SimpleRepository(provider);
            this.IsSuspended = true;
            var x = repository.Update(this);
            return x;

        }

        public int Unsuspend()
        {
            var repository = new SimpleRepository(provider);
            this.IsSuspended = false;
            var x = repository.Update(this);
            return x;

        }

        public static IQueryable<Client> GetClients()
        {
            var repository = new SimpleRepository(provider, SimpleRepositoryOptions.RunMigrations);
            var clients = from client in repository.All<Client>()
                          select client;
            return clients.OrderByDescending(client => client.CreatedDate);
        }
        public static IQueryable<Client> GetClients(string q, int pagenum, int pagesize)
        {
            q = Utilities.NormalizeArabic(q);
            var repository = new SimpleRepository(provider, SimpleRepositoryOptions.RunMigrations);
            var clients = from client in repository.All<Client>()
                          where client.NameNormalizeArabic.Contains(q)
                          || client.Name.Contains(q)
                          select client;
            if (pagesize > 0) clients = clients.Skip(pagenum * pagesize).Take(pagesize);

            return clients.OrderByDescending(client => client.CreatedDate);
        }
        public static IQueryable<Client> GetClients(int pagenum, int pagesize)
        {

            var repository = new SimpleRepository(provider, SimpleRepositoryOptions.RunMigrations);
            var clients = from client in repository.All<Client>().Skip(pagenum * pagesize).Take(pagesize)

                          select client;
            return clients.OrderByDescending(client => client.CreatedDate);
        }

        public static IQueryable<Client> GetUnSyncedClients()
        {
            string databasePath = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Application.ExecutablePath), "database.db");
            IDataProvider provider = ProviderFactory.GetProvider("Data Source=" + databasePath + ";Version=3;New=True;Pooling=True;Max Pool Size=1;", "System.Data.SQLite");
            var repository = new SimpleRepository(provider, SimpleRepositoryOptions.RunMigrations);
            var clients = from client in repository.All<Client>()
                          where client.IsSynced == false
                          select client;
            return clients.OrderByDescending(client => client.CreatedDate);
        }

        public static void AddClients(List<Client> clients)
        {
            foreach (Client client in clients)
            {
                Client currentClient = Client.Get(client.UId);
                if (currentClient == null) client.Save();

            }
        }
    }
}




