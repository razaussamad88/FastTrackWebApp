using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RaxOnline.Model;

namespace RaxOnline.Data
{
    public abstract class newsfeedDBBase : DBBase
    {
        public static newsfeedDBBase Create()
        {
            string typeString = "RaxOnline.Data.newsfeedDBLINQ";
            Type dbType = Type.GetType(typeString);
            return (newsfeedDBBase)Activator.CreateInstance(dbType);
        }

        public abstract newsfeed getNewsfeed(int nid);
        public abstract IEnumerable<newsfeed> getNewsfeed();

        public virtual operationStatus InsertNewsfeed(newsfeed news)
        {
            RaxOnlineDBDataContext context = null;

            try
            {
                context = DataContext;
                news.date = (news.date == null) ? DateTime.Today : news.date;
                context.newsfeeds.InsertOnSubmit(news);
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

        public virtual operationStatus UpdateNewsfeed(newsfeed news)
        {
            RaxOnlineDBDataContext context = null;

            try
            {
                context = DataContext;
                news.date = (news.date == null) ? DateTime.Today : news.date;
                context.newsfeeds.Attach(news,true);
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

        public virtual operationStatus DeleteNewsfeed(newsfeed news)
        {
            RaxOnlineDBDataContext context = null;

            try
            {
                context = DataContext;
                context.newsfeeds.Attach(news, true);
                context.newsfeeds.DeleteOnSubmit(news);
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