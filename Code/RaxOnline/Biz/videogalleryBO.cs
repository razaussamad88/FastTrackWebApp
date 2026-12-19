using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using RaxOnline.Data;
using RaxOnline.Model;
using Admin = RaxOnline.Admin;

namespace RaxOnline.Biz
{
    public class videogalleryBO : Admin.videogallery
    {
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public videogallery getVideoGallery(int vaid)
        {
            return videogalleryDBBase.Create().getvideogallery(vaid);
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public IEnumerable<videogallery> getVideoGallery()
        {
            return videogalleryDBBase.Create().getvideogallery();
        }

        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public void insertVideoGallery(videogallery Video)
        {
            operationStatus opStatus = videogalleryDBBase.Create().Insertvideogallery(Video);

            if (!opStatus.Status)
            {
                try
                {
                    operationStatus.SaveException("success");
                    throw new ApplicationException(String.Format("Error occurred in BizLayer.InsertVideoAlbum: {0}", opStatus.Exp.Message));
                }

                catch (Exception e)
                {
                    operationStatus.SaveException(e.Message);
                }
            }
        }

        [DataObjectMethod(DataObjectMethodType.Update, true)]
        public void updateVideoGallery(videogallery Video)
        {
            operationStatus opStatus = videogalleryDBBase.Create().Updatevideogallery(Video);

            if (!opStatus.Status)
            {
                try
                {
                    throw new ApplicationException(String.Format("Error occurred in BizLayer.UpdateVideoGallery: {0}", opStatus.Exp.Message));
                }

                catch (Exception e)
                {
                    operationStatus.SaveException(e.Message);
                }
            }
        }

        [DataObjectMethod(DataObjectMethodType.Delete, true)]
        public static void deleteVideoGallery(videogallery Video)
        {
            operationStatus opStatus = videogalleryDBBase.Create().Deletevideogallery(Video);

            if (!opStatus.Status)
            {
                try
                {
                    throw new ApplicationException(String.Format("Error occurred in BizLayer.DeleteVideoGallery: {0}", opStatus.Exp.Message));
                }

                catch (Exception e)
                {
                    operationStatus.SaveException(e.Message);
                }
            }
        }
    }
}