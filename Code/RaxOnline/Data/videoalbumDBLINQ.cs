using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RaxOnline.Data
{
    public class videoalbumDBLINQ : videoalbumDBBase
    {
        public override videoalbum getvideoalbum(int vaid)
        {
            using (RaxOnlineDBDataContext context = DataContext)
            {
                videoalbum video = (from p in context.videoalbums
                                    where p.vaid == vaid
                                    orderby p.date
                                    select p).SingleOrDefault<videoalbum>();

                return video;
            }
        }

        public override IEnumerable<videoalbum> getvideoalbum()
        {
            using (RaxOnlineDBDataContext context = DataContext)
            {
                IEnumerable<videoalbum> video = (from p in context.videoalbums
                                                 orderby p.date
                                                 select p).ToArray<videoalbum>();

                return video;
            }
        }

        public override String getVideoAlbumDirectoryByAlbumID(int vaid)
        {
            using (RaxOnlineDBDataContext context = DataContext)
            {
                String video = (from p in context.videoalbums
                                                 where p.vaid == vaid
                                                 orderby p.date
                                                 select p.directory).SingleOrDefault();

                return video;
            }
        }
    }
}