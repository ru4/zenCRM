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
using System.ComponentModel.DataAnnotations.Schema;

namespace zenCRM.Models
{
    public class IdImage
    {
        static IDataProvider provider = Database.provider;

        public IdImage()
        {

            // Set Defaults
            IdType = 0;
            IdNo = String.Empty;
            IdDateIssue = String.Empty;
            IdDateExp = String.Empty;
            ImageName = String.Empty;


        }
        [SubSonicPrimaryKey]
        public int Id { get; set; }
        public int IdType { get; set; }
        public string IdNo { get; set; }
        public string IdDateIssue { get; set; }
        public string IdDateExp { get; set; }
        [Index]
        public string ImageName { get; set; }
        public string ClientUId { get; set; }

        [ForeignKey("ClientUId")]
        public virtual Client Client { get; set; }

        public DateTime? CreatedDate { get; set; }
        public DateTime? LastUpdatedDate { get; set; }

        public static IdImage Get(string ImageName)
        {

            var repository = new SimpleRepository(provider, SimpleRepositoryOptions.RunMigrations);
            var idImages = from idImage in repository.All<IdImage>()
                           where idImage.ImageName == ImageName
                           select idImage;

            return idImages.FirstOrDefault<IdImage>();
        }

        public static IQueryable<IdImage> GetIdImagesForClient(string clientUId)
        {
            var repository = new SimpleRepository(provider, SimpleRepositoryOptions.RunMigrations);
            var idImages = from idImage in repository.All<IdImage>()
                           where idImage.ClientUId == clientUId
                           select idImage;
            return idImages;
        }

        public IdImage Save()
        {
            var repository = new SimpleRepository(provider);
            repository.Add(this);
            return this;
        }


        public static void SaveMany(IEnumerable<IdImage> idImages)
        {
            var repository = new SimpleRepository(provider);

            repository.AddMany<IdImage>(idImages);

        }

        public static void Delete(string imageName)
        {
            var repository = new SimpleRepository(provider);
            IdImage x = (from idImage in repository.All<IdImage>()
                    where idImage.ImageName == imageName
                    select idImage).FirstOrDefault();
            if (x != null)
            {
                repository.Delete<IdImage>(x.Id);
               
            }

        }

    }

}

