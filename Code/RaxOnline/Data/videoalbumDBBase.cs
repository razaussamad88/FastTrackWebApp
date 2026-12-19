using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RaxOnline.Model;

namespace RaxOnline.Data
{
    public abstract class videoalbumDBBase : DBBase
    {
        public static videoalbumDBBase Create()
        {
            string typeString = "RaxOnline.Data.videoalbumDBLINQ";
            Type dbType = Type.GetType(typeString);
            return (videoalbumDBBase)Activator.CreateInstance(dbType);
        }

        public abstract videoalbum getvideoalbum(int vaid);
        public abstract IEnumerable<videoalbum> getvideoalbum();
        public abstract String getVideoAlbumDirectoryByAlbumID(int vaid);

        public virtual operationStatus Insertvideoalbum(videoalbum video)
        {
            RaxOnlineDBDataContext context = null;

            try
            {
                context = DataContext;
                video.date = (video.date == null) ? DateTime.Today : video.date;
                context.videoalbums.InsertOnSubmit(video);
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

        public virtual operationStatus Updatevideoalbum(videoalbum video)
        {
            RaxOnlineDBDataContext context = null;

            try
            {
                context = DataContext;                
                video.date = (video.date == null) ? DateTime.Today : video.date;
                context.videoalbums.Attach(video, true);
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

        public virtual operationStatus Deletevideoalbum(videoalbum video)
        {
            RaxOnlineDBDataContext context = null;

            try
            {
                context = DataContext;
                context.videoalbums.Attach(video, true);
                context.videoalbums.DeleteOnSubmit(video);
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