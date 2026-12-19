using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using RaxOnline.Data;
using RaxOnline.Model;

namespace RaxOnline.Biz
{
    public class photogalleryBO
    {
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public photogallery getPhotoGallery(int pid)
        {
            return photogalleryDBBase.Create().getPhotoGallery(pid);
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public IEnumerable<photogallery> getPhotoGallery()
        {
            return photogalleryDBBase.Create().getPhotoGallery();
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public IEnumerable<photogallery> getPhotoGalleryByAlbumId(int paid)
        {
            return photogalleryDBBase.Create().getPhotoGalleryByAlbumId(paid);
        }

        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public void insertPhotoGallery(photogallery photo)
        {
            operationStatus opStatus = photogalleryDBBase.Create().InsertPhotoGallery(photo);

            if (!opStatus.Status)
            {
                throw new ApplicationException(String.Format("Error occurred in BizLayer.InsertPhotoGallery: {0}", opStatus.Exp.Message));
            }
        }

        [DataObjectMethod(DataObjectMethodType.Update, true)]
        public void updatePhotoGallery(photogallery photo)
        {
            operationStatus opStatus = photogalleryDBBase.Create().UpdatePhotoGallery(photo);

            if (!opStatus.Status)
            {
                throw new ApplicationException(String.Format("Error occurred in BizLayer.UpdatePhotoGallery: {0}", opStatus.Exp.Message));
            }
        }

        [DataObjectMethod(DataObjectMethodType.Delete, true)]
        public static void deletePhotoGallery(photogallery photo)
        {
            operationStatus opStatus = photogalleryDBBase.Create().DeletePhotoGallery(photo);

            if (!opStatus.Status)
            {
                throw new ApplicationException(String.Format("Error occurred in BizLayer.DeletePhotoGallery: {0}", opStatus.Exp.Message));
            }
        }
    }
}