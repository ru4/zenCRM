using System;
using System.Collections.Generic;
using System.Linq;

namespace zenCRM.Models
{
    public class IdImage
    {
        public int Id { get; set; }
        public string UId { get; set; }
        public int IdType { get; set; }
        public string IdNo { get; set; }
        public DateTime? IdDateIssue { get; set; }
        public DateTime? IdDateExp { get; set; }
        public string ImageName { get; set; }
        public string ClientUId { get; set; }

        public DateTime? CreatedDate { get; set; }
        public DateTime? LastUpdatedDate { get; set; }


        public static List<IdImage> GetIdImagesForClient(DatabaseContext db, string clientUId)
        {
            var idImages = from it in db.IdImages
                          where it.ClientUId == clientUId
                          select it;

            return idImages.ToList();

        }

        public static List<IdImage> GetIdImages(DatabaseContext db)
        {
            var idImages = from it in db.IdImages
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

