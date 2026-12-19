using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RaxOnline.Model;
using RaxOnline.Biz.Class;
using System.Collections;

namespace RaxOnline.Data
{
    public abstract class videogalleryDBBase : DBBase
    {
        public static videogalleryDBBase Create()
        {
            string typeString = "RaxOnline.Data.videogalleryDBLINQ";
            Type dbType = Type.GetType(typeString);
            return (videogalleryDBBase)Activator.CreateInstance(dbType);
        }

        public abstract videogallery getvideogallery(int aid);
        public abstract IEnumerable<videogallery> getvideogallery();

        public virtual operationStatus Insertvideogallery(videogallery video)
        {
            RaxOnlineDBDataContext context = null;

            try
            {
                context = DataContext;
                context.videogalleries.InsertOnSubmit(video);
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

        public virtual operationStatus Updatevideogallery(videogallery video)
        {
            RaxOnlineDBDataContext context = null;

            try
            {
                context = DataContext;
                context.videogalleries.Attach(video, true);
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

        public virtual operationStatus Deletevideogallery(videogallery video)
        {
            RaxOnlineDBDataContext context = null;

            try
            {
                context = DataContext;
                context.videogalleries.Attach(video, true);
                context.videogalleries.DeleteOnSubmit(video);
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