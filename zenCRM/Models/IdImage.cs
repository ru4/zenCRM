using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace zenCRM.Models
{
    public class IdImage
    {
        [Key]
        public string UId { get; set; }
        public int IdType { get; set; }
        public string IdNo { get; set; }
        public DateTime? IdDateIssue { get; set; }
        public DateTime? IdDateExp { get; set; }
        public string ImageName { get; set; }
        
        public Boolean IsDeleted { get; set; }

        public string ClientUId { get; set; }
        public Client Client { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? LastUpdatedDate { get; set; }


        

        public static List<IdImage> GetIdImages(DatabaseContext db)
        {
            var idImages = from it in db.IdImages
                           select it;

            return idImages.ToList();

        }
        public static List<IdImage> GetIdImagesByClient(DatabaseContext db, Client client)
        {
            var idImages = from it in db.IdImages
                           where it.Client == client
                           select it;

            return idImages.ToList();

        }

        public static IdImage Get(DatabaseContext db, string ImageName)
        {

            var idImages = from idImage in db.IdImages
                           where idImage.ImageName == ImageName
                           select idImage;

            return idImages.FirstOrDefault<IdImage>();
        }

        public IdImage Save(DatabaseContext db)
        {
            db.Add(this);
            db.SaveChanges();
            return this;
        }


        public static void SaveMany(DatabaseContext db, IEnumerable<IdImage> idImages)
        {

            db.AddRange(idImages);
            db.SaveChanges();

        }

        public static void Delete(DatabaseContext db, string imageName)
        {
            IdImage x = (from idImage in db.IdImages
                         where idImage.ImageName == imageName
                         select idImage).FirstOrDefault();
            if (x != null)
            {
                db.Remove<IdImage>(x);
                db.SaveChanges();

            }

        }

    }

}

