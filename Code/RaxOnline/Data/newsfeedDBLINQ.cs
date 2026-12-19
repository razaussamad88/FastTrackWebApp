using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace RaxOnline.Data
{
    public class newsfeedDBLINQ : newsfeedDBBase
    {
        public override newsfeed getNewsfeed(int nid)
        {
            using (RaxOnlineDBDataContext context = DataContext)
            {
                newsfeed news = (from n in context.newsfeeds
                                 where n.nid == nid
                                 orderby n.date, n.title
                                 select n).SingleOrDefault<newsfeed>();

                return news;
            }
        }

        public override IEnumerable<newsfeed> getNewsfeed()
        {
            using (RaxOnlineDBDataContext context = DataContext)
            {
                IEnumerable<newsfeed> news = (from n in context.newsfeeds
                                              orderby n.date, n.title
                                              select n).ToArray<newsfeed>();
                
                return news;
            }
        }
    }
}