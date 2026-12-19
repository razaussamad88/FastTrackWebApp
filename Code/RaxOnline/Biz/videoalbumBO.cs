using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using RaxOnline.Data;
using RaxOnline.Model;
using RaxOnline.Biz.Class;

namespace RaxOnline.Biz
{
    public class videoalbumBO
    {
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public videoalbum getVideoAlbum(int vaid)
        {
            return videoalbumDBBase.Create().getvideoalbum(vaid);
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public IEnumerable<videoalbum> getVideoAlbum()
        {
            return videoalbumDBBase.Create().getvideoalbum();
        }

        public static String getVideoAlbumDirectoryByAlbumID(int vaid)
        {
            return videoalbumDBBase.Create().getVideoAlbumDirectoryByAlbumID(vaid);
        }

        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public void insertVideoAlbum(videoalbum Video)
        {
            if (Record.IsOperationDone)
            {
                operationStatus opStatus = videoalbumDBBase.Create().Insertvideoalbum(Video);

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

                else
                {
                    Record.IsOperationDone = false;
                }
            }
        }

        [DataObjectMethod(DataObjectMethodType.Update, true)]
        public void updateVideoalbum(videoalbum Video)
        {
            operationStatus opStatus = videoalbumDBBase.Create().Updatevideoalbum(Video);

            if (!opStatus.Status)
            {
                try
                {
                    throw new ApplicationException(String.Format("Error occurred in BizLayer.UpdateVideoalbum: {0}", opStatus.Exp.Message));
                }

                catch (Exception e)
                {
                    operationStatus.SaveException(e.Message);
                }
            }
        }

        [DataObjectMethod(DataObjectMethodType.Delete, true)]
        public static void deleteVideoAlbum(videoalbum Video)
        {
            operationStatus opStatus = videoalbumDBBase.Create().Deletevideoalbum(Video);

            if (!opStatus.Status)
            {
                try
                {
                    throw new ApplicationException(String.Format("Error occurred in BizLayer.DeleteVideoAlbum: {0}", opStatus.Exp.Message));
                }

                catch (Exception e)
                {
                    operationStatus.SaveException(e.Message);
                }
            }
        }
    }
}