using SubSonic.DataProviders;
using System.Data.SQLite;
using System.Windows.Forms;

namespace zenCRM.Models
{
    public class Database
    {
        // We use these three SQLite objects:
        public static string databasePath = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Application.ExecutablePath), "database.db");
        public static IDataProvider provider = ProviderFactory.GetProvider("Data Source=" + databasePath + ";Version=3;New=True;Pooling=True;Max Pool Size=1;", "System.Data.SQLite");


        public Database()
        {
            

        }


    }
}
