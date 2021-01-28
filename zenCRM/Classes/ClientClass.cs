using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zenCRM.Models;

namespace zenCRM.Classes
{
    class ClientClass
    {
        public static Client AddOrUpdateClient(Client client, List<List<string>> idDataList, Boolean isAddNew)
        {
           

            Client resultClient = null;
            List<IdImage> idImages = new List<IdImage>();

            using (DatabaseContext db = new DatabaseContext())
            using (var transaction = db.Database.BeginTransaction())
            {
                resultClient = isAddNew ? client.Save(db) : client.Update(db);
                //id images
                foreach (List<string> idData in idDataList)
                {
                    string imageName = Path.GetFileName(idData[0]);
                    if (IdImage.Get(db, imageName) != null) continue;

                    IdImage idImage = new IdImage();
                    idImage.UId = Guid.NewGuid().ToString();

                    idImage.Client = resultClient;
                    idImage.ImageName = imageName;
                    idImage.IdNo = idData[1];
                    idImage.IdType = Int32.Parse(idData[2]);
                    idImage.IdDateIssue = Convert.ToDateTime(idData[3]);
                    idImage.IdDateExp = Convert.ToDateTime(idData[4]);
                    idImage.CreatedDate = DateTime.Now;
                    idImages.Add(idImage);

                }
                db.IdImages.AddRange(idImages);
                db.SaveChanges();
                transaction.Commit();
            }

            return resultClient;
         

        }

        //public int SuspendClient()
        //{

        //}

        //public Client EditClient()
        //{

        //}

    }


}
