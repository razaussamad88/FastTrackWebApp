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
    public class photoalbumBO : Admin.photoalbum
    {
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public photoalbum getPhotoAlbum(int paid)
        {
            return photoalbumDBBase.Create().getPhotoAlbum(paid);
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public IEnumerable<photoalbum> getPhotoAlbum()
        {
            return photoalbumDBBase.Create().getPhotoAlbum();
        }

        public static String getPhotoAlbumDirectoryByAlbumID(int paid)
        {
            return photoalbumDBBase.Create().getPhotoAlbumDirectoryByAlbumID(paid);
        }

        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public void insertPhotoAlbum(photoalbum photo)
        {
            if (IsOperationDone)
            {
                operationStatus opStatus = photoalbumDBBase.Create().InsertPhotoAlbum(photo);

                if (!opStatus.Status)
                {
                    try
                    {
                        operationStatus.SaveException("success");
                        throw new ApplicationException(String.Format("Error occurred in BizLayer.InsertPhotoAlbum: {0}", opStatus.Exp.Message));
                    }

                    catch(Exception e)
                    {
                        operationStatus.SaveException(e.Message);
                    }
                }
            }
        }

        [DataObjectMethod(DataObjectMethodType.Update, true)]
        public void updatePhotoalbum(photoalbum photo)
        {
            if (IsOperationDone)
            {
                operationStatus opStatus = photoalbumDBBase.Create().UpdatePhotoAlbum(photo);

                if (!opStatus.Status)
                {
                    try
                    {
                        throw new ApplicationException(String.Format("Error occurred in BizLayer.UpdatePhotoalbum: {0}", opStatus.Exp.Message));
                    }

                    catch (Exception e)
                    {
                        operationStatus.SaveException(e.Message);
                    }
                }
            }
        }

        [DataObjectMethod(DataObjectMethodType.Delete, true)]
        public static void deletePhotoAlbum(photoalbum photo)
        {
            if (IsOperationDone)
            {
                operationStatus opStatus = photoalbumDBBase.Create().DeletePhotoAlbum(photo);

                if (!opStatus.Status)
                {
                    try
                    {
                        throw new ApplicationException(String.Format("Error occurred in BizLayer.DeletePhotoAlbum: {0}", opStatus.Exp.Message));
                    }

                    catch (Exception e)
                    {
                        operationStatus.SaveException(e.Message);
                    }
                }
            }
        }
    }
}