using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RaxOnline.Data;
using RaxOnline.Model;
using System.ComponentModel;

namespace RaxOnline.Biz
{
    public class newsfeedBO
    {
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public newsfeed getNewsfeed(int nid)
        {
            return newsfeedDBBase.Create().getNewsfeed(nid);
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public IEnumerable<newsfeed> getNewsfeed()
        {
            return newsfeedDBBase.Create().getNewsfeed();
        }

        [DataObjectMethod(DataObjectMethodType.Insert, true)]
        public void insertNewsfeed(newsfeed news)
        {
            operationStatus opStatus = newsfeedDBBase.Create().InsertNewsfeed(news);

            if (!opStatus.Status)
            {
                throw new ApplicationException(String.Format("Error occurred in BizLayer.InsertNewsfeed: {0}", opStatus.Exp.Message));
            }
        }

        [DataObjectMethod(DataObjectMethodType.Update, true)]
        public void updateNewsfeed(newsfeed news)
        {
            operationStatus opStatus = newsfeedDBBase.Create().UpdateNewsfeed(news);

            if (!opStatus.Status)
            {
                throw new ApplicationException(String.Format("Error occurred in BizLayer.UpdateNewsfeed: {0}", opStatus.Exp.Message));
            }
        }

        [DataObjectMethod(DataObjectMethodType.Delete, true)]
        public static void deleteNewsfeed(newsfeed news)
        {
            operationStatus opStatus = newsfeedDBBase.Create().DeleteNewsfeed(news);

            if (!opStatus.Status)
            {
                //throw new ApplicationException(String.Format("Error occurred in BizLayer.DeleteNewsfeed: {0}", opStatus.Exp.Message));
                throw new ApplicationException(opStatus.Exp.Message);
            }
        }
    }
}