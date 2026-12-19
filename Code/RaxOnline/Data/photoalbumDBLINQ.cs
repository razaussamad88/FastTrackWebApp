using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RaxOnline.Data
{
    public class photoalbumDBLINQ : photoalbumDBBase
    {
        public override photoalbum getPhotoAlbum(int paid)
        {
            using (RaxOnlineDBDataContext context = DataContext)
            {
                photoalbum photo = (from p in context.photoalbums
                                    where p.paid == paid
                                    orderby p.date
                                    select p).SingleOrDefault<photoalbum>();

                return photo;
            }
        }

        public override IEnumerable<photoalbum> getPhotoAlbum()
        {

            using (RaxOnlineDBDataContext context = DataContext)
            {
                IEnumerable<photoalbum> photo = (from p in context.photoalbums
                                                 orderby p.date
                                                 select p).ToArray<photoalbum>();

                return photo;
            }
        }

        public override String getPhotoAlbumDirectoryByAlbumID(int paid)
        {
            using (RaxOnlineDBDataContext context = DataContext)
            {
                String directory = (from d in context.photoalbums
                                    where d.paid == paid
                                    orderby d.date
                                    select d.directory).Single().ToString();

                return directory;
            }
        }
    }
}