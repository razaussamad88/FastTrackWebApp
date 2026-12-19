using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RaxOnline.Model;

namespace RaxOnline.Data
{
    public abstract class photoalbumDBBase : DBBase
    {
        public static photoalbumDBBase Create()
        {
            string typeString = "RaxOnline.Data.photoalbumDBLINQ";
            Type dbType = Type.GetType(typeString);
            return (photoalbumDBBase)Activator.CreateInstance(dbType);
        }

        public abstract photoalbum getPhotoAlbum(int paid);
        public abstract IEnumerable<photoalbum> getPhotoAlbum();
        public abstract String getPhotoAlbumDirectoryByAlbumID(int paid);

        public virtual operationStatus InsertPhotoAlbum(photoalbum photo)
        {
            RaxOnlineDBDataContext context = null;

            try
            {
                context = DataContext;
                photo.date = (photo.date == null) ? DateTime.Today : photo.date;
                context.photoalbums.InsertOnSubmit(photo);
                context.SubmitChanges();
            }

            catch (Exception exp)
            {
                return new operationStatus(false, exp.Message, exp);
            }

            finally
            {
                if (context != null)
                {
                    context.Dispose();
                }
            }

            return new operationStatus(true, null, null);
        }

        public virtual operationStatus UpdatePhotoAlbum(photoalbum photo)
        {
            RaxOnlineDBDataContext context = null;

            try
            {
                context = DataContext;
                photo.date = (photo.date == null) ? DateTime.Today : photo.date;
                context.photoalbums.Attach(photo, true);
                context.SubmitChanges();
            }

            catch (Exception exp)
            {
                return new operationStatus(false, exp.Message, exp);
            }

            finally
            {
                if (context != null) context.Dispose();
            }

            return new operationStatus(true, null, null);
        }

        public virtual operationStatus DeletePhotoAlbum(photoalbum photo)
        {
            RaxOnlineDBDataContext context = null;

            try
            {
                context = DataContext;
                context.photoalbums.Attach(photo, true);
                context.photoalbums.DeleteOnSubmit(photo);
                context.SubmitChanges();
            }

            catch (Exception exp)
            {
                return new operationStatus(false, exp.Message, exp);
            }

            finally
            {
                if (context != null)
                    context.Dispose();
            }

            return new operationStatus(true, null, null);
        }
    }
}