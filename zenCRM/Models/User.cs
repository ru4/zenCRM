using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using zenCRM.Helpers;

namespace zenCRM.Models
{
    public class User
    {
       
        public int Id { get; set; }
        public string UId { get; set; }
        public string Token { get; set; }
        public string Password { get; set; }

        public int AccessLevel { get; set; }
        public string UserName { get; set; }
        public Boolean IsSuspended { get; set; }
        public Boolean IsDeleted { get; set; }
        public string Name { get; set; }

        public DateTime? CreatedDate { get; set; }
        public DateTime? LastUpdatedDate { get; set; }


        public static User Get(DatabaseContext db, string UId)
        {

            var users = from user in db.Users
                          where user.UId == UId
                          select user;

            return users.FirstOrDefault<User>();

        }

        public static User GetByUsername(DatabaseContext db, string username)
        {

            var users = from user in db.Users
                        where user.UserName == username
                        select user;

            return users.FirstOrDefault<User>();

        }

        public static Boolean CheckUserActived(DatabaseContext db, string username)
        {
            var users = from user in db.Users
                        where user.UserName == username && user.IsSuspended == false
                        select user;

            if (users.FirstOrDefault<User>() != null) return true;
            return false;

        }
        public static Boolean CheckUserByPassword(DatabaseContext db, string username, string password)
        {
            var users = from user in db.Users
                        where user.Password == Utilities.HashPassword(password)
                        && user.UserName == username
                        //&& user.IsSuspended == false
                        select user;

            User retUSer = users.FirstOrDefault<User>();
            if (retUSer != null)
            {
                if (retUSer.IsSuspended)
                {
                    Utilities.loginMessage = "هذا الحساب تم تعطيله!";
                    return false;
                }
                return true;
            }
            Utilities.loginMessage = "بيانات الدخول خاطئة!";
            return false;

        }
    }

}
