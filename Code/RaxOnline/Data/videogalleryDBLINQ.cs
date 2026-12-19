using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace RaxOnline.Data
{
    public class videogalleryDBLINQ : videogalleryDBBase
    {
        public override videogallery getvideogallery(int vid)
        {
            using (RaxOnlineDBDataContext context = DataContext)
            {
                videogallery video = (from v in context.videogalleries
                                      where v.vid == vid
                                      orderby v.video
                                      select v).SingleOrDefault<videogallery>();

                return video;
            }
        }

        public override IEnumerable<videogallery> getvideogallery()
        {

            using (RaxOnlineDBDataContext context = DataContext)
            {
                IEnumerable<videogallery> video = (from v in context.videogalleries
                                                   orderby v.video
                                                   select v).ToArray<videogallery>();

                return video;
            }
        }
    }
}