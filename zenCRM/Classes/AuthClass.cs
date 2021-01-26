using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using zenCRM.Helpers;
using zenCRM.Models;

namespace zenCRM.Classes
{
    public class AuthClass
    {
        public static Boolean LoginUser(DatabaseContext db, string username, string password, IProgress<string> progress)
        {
            
            Boolean isSuspended = false;


            if (String.IsNullOrWhiteSpace(password) || String.IsNullOrWhiteSpace(username))
            {
                progress?.Report("بيانات الدخول خاطئة!");
                return false;
            }

            //for testing TODELETE
            if (username == "test" && password == "test") return true;
            //

            Boolean checkLocal = User.CheckUserByPassword(db, username, password, ref isSuspended);
            if (checkLocal) return true;

            Boolean checkCloud = CheckUserByPasswordCloud(db, username, password, progress);
            if (checkCloud) return true;

            if (isSuspended)
            {
                progress?.Report("هذا الحساب معطل!");
                return true;
            }
            return false;
        }


        private static Boolean CheckUserByPasswordCloud(DatabaseContext db, string username, string password, IProgress<string> progress)
        {
            var request = new Request();

            request.Content = "application/json";

            var cred = new
            {
                username = username,
                password = password,

            };
            string json = JsonConvert.SerializeObject(cred);


            try
            {
                string serverAddress = Properties.Settings.Default.ServerAddress;
                HttpWebResponse response = request.Execute($"{serverAddress}api-token-auth/", json, "POST");

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    string responseString = request.ReadResponse(response);
                    Dictionary<string, string> UserToken = JsonConvert.DeserializeObject<Dictionary<string, string>>(responseString);

                    User currentUser = User.GetByUsername(db, username);

                    //if user in local db
                    if (currentUser != null)
                    {
                        currentUser.IsSuspended = false;
                        currentUser.Token = UserToken["token"];
                        db.SaveChanges();
                        return true;
                    }

                    //if new user fetched from cloud
                    User user = new User
                    {
                        UId = Guid.NewGuid().ToString(),
                        IsSuspended = false,
                        UserName = username,
                        Password = Utilities.HashPassword(password),
                        Token = UserToken["token"],

                    };
                    db.Users.Add(user);
                    db.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                progress?.Report(ex.Message);
            }
            return false;
        }

    }
}
