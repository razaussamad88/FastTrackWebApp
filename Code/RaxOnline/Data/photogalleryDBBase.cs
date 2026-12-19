using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RaxOnline.Model;

namespace RaxOnline.Data
{
    public abstract class photogalleryDBBase : DBBase
    {
        public static photogalleryDBBase Create()
        {
            string typeString = "RaxOnline.Data.photogalleryDBLINQ";
            Type dbType = Type.GetType(typeString);
            return (photogalleryDBBase)Activator.CreateInstance(dbType);
        }

        public abstract photogallery getPhotoGallery(int aid);
        public abstract IEnumerable<photogallery> getPhotoGallery();
        public abstract IEnumerable<photogallery> getPhotoGalleryByAlbumId(int paid);

        public virtual operationStatus InsertPhotoGallery(photogallery photo)
        {
            RaxOnlineDBDataContext context = null;
            //photo.cover = photo

            try
            {
                context = DataContext;
                context.photogalleries.InsertOnSubmit(photo);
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

        public virtual operationStatus UpdatePhotoGallery(photogallery photo)
        {
            RaxOnlineDBDataContext context = null;

            try
            {
                context = DataContext;
                context.photogalleries.Attach(photo, true);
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

        public virtual operationStatus DeletePhotoGallery(photogallery photo)
        {
            RaxOnlineDBDataContext context = null;

            try
            {
                context = DataContext;
                context.photogalleries.Attach(photo, true);
                context.photogalleries.DeleteOnSubmit(photo);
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