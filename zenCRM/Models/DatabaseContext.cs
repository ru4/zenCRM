using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace zenCRM.Models
{
    public class DatabaseContext : DbContext
    {

        public DbSet<Client> Clients { get; set; }
        public DbSet<IdImage> IdImages { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite("Data Source=zencrmdb.db");
    }

}

