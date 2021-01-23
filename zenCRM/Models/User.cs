using System;
using System.Collections.Generic;
using zenCRM.Helpers;

namespace zenCRM.Models
{
    public class User
    {
       
        public int Id { get; set; }
        public string UId { get; set; }
        public string Token { get; set; }
        public string Password { get { return Password;} set { Password = Utilities.ComputeSha256Hash(value); } }

        public int AccessLevel { get; set; }
        public string UserName { get; set; }
        public Boolean IsSuspended { get; set; }
        public string Name { get; set; }

        public DateTime? CreatedDate { get; set; }
        public DateTime? LastUpdatedDate { get; set; }


    }

}
