using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RaxOnline.Data
{
    public class photogalleryDBLINQ : photogalleryDBBase
    {
        public override photogallery getPhotoGallery(int pid)
        {
            using (RaxOnlineDBDataContext context = DataContext)
            {
                photogallery photo = (from p in context.photogalleries
                                      where p.pid == pid
                                      orderby p.caption
                                      select p).SingleOrDefault<photogallery>();

                return photo;
            }
        }

        public override IEnumerable<photogallery> getPhotoGallery()
        {

            using (RaxOnlineDBDataContext context = DataContext)
            {
                IEnumerable<photogallery> photo = (from p in context.photogalleries
                                                   orderby p.caption
                                                   select p).ToArray<photogallery>();

                return photo;
            }
        }

        public override IEnumerable<photogallery> getPhotoGalleryByAlbumId(int paid)
        {
            using (RaxOnlineDBDataContext context = DataContext)
            {
                //photo_ext obj = new photo_ext();

                //var photo = (from p in context.photogalleries
                //             join a in context.photoalbums
                //             on p.paid equals a.paid
                //             where p.paid == paid
                //             select new photogallery
                //             {
                //                 caption = p.caption,
                //                 description = p.description,
                //                 photo = p.photo,
                //                 directory = a.directory
                //             }).ToArray();

                //return photo;
            } return null;
        }
    }
}