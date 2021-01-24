using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;
using zenCRM.Helpers;

namespace zenCRM.Models
{
    public class Client
    {
        public Client()
        {
            IdImages = new List<IdImage>();
        }
       
        [Key]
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

        public List<IdImage> IdImages { get; set; }

        public static Client Get(DatabaseContext db, string UId)
        {

            var clients = from client in db.Clients.Include(client => client.IdImages)
                          where client.UId == UId
                          select client;

            return clients.FirstOrDefault<Client>();

        }

        public Client Save(DatabaseContext db)
        {
            db.Add(this);
            db.SaveChanges();
            return this;


        }
        public Client Update(DatabaseContext db)
        {
            db.Update(this);
            db.SaveChanges();
            return this;

        }

        public Client DeleteFp(DatabaseContext db)
        {
            this.FpTemplate = String.Empty;
            var x = db.Update(this);
            db.SaveChanges();
            return this;

        }

        public Client Suspend(DatabaseContext db)
        {
            this.IsSuspended = true;
            var x = db.Update(this);
            db.SaveChanges();
            return this;

        }

        public Client Unsuspend(DatabaseContext db)
        {
            this.IsSuspended = false;
            var x = db.Update(this);
            db.SaveChanges();
            return this;

        }

        public static List<Client> GetClients(DatabaseContext db)
        {
            var clients = from client in db.Clients.Include(client => client.IdImages)
                          select client;
            return clients.OrderByDescending(client => client.CreatedDate).ToList();

        }
        public static List<Client> GetClients(DatabaseContext db, string q, int pagenum, int pagesize)
        {
            q = Utilities.NormalizeArabic(q);
            var clients = from client in db.Clients.Include(client => client.IdImages)
                          where client.NameNormalizeArabic.Contains(q)
                          || client.Name.Contains(q)
                          select client;
            if (pagesize > 0) clients = clients.Skip(pagenum * pagesize).Take(pagesize);

            return clients.OrderByDescending(client => client.CreatedDate).ToList(); ;
        }
        public static List<Client> GetClients(DatabaseContext db, int pagenum, int pagesize)
        {
            var clients = from client in db.Clients.Include(client => client.IdImages).Skip(pagenum * pagesize).Take(pagesize)
                          select client;

            return clients.OrderByDescending(client => client.CreatedDate).ToList();
        }

        public static List<Client> GetUnSyncedClients(DatabaseContext db)
        {

            var clients = from client in db.Clients
                          where client.IsSynced == false
                          select client;
            return clients.OrderByDescending(client => client.CreatedDate).ToList(); ;
        }

        public static void AddClients(List<Client> clients)
        {
           
        }
    }
}




