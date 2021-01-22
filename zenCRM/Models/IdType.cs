using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zenCRM.Models
{
    public class IdType
    {
        public string Name { get; set; }
        public string Value { get; set; }

        static public List<IdType> GetIdTypes()
        {
            List<IdType> IdTypes = new List<IdType>();

            IdTypes.Add(new IdType() { Name = "بطاقة شخصية", Value = "1" });
            IdTypes.Add(new IdType() { Name = "جواز سفر", Value = "2" });
            IdTypes.Add(new IdType() { Name = "بطاقة عائلية", Value = "3" });
            IdTypes.Add(new IdType() { Name = "بطاقة انتخابية", Value = "4" });
            return IdTypes;

        }
        static public string GetName(string value)
        {
            IdType idType = GetIdTypes().Single(s => s.Value == value);

            return idType.Name;
        }
       
    }
}
