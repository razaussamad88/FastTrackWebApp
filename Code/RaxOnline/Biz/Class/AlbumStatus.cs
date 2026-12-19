using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Admin = RaxOnline.Admin;

namespace RaxOnline.Biz.Class
{
    // A class to temporary stores Selected AlbumID for ~/App_Data/Upload.cs file
    public class AlbumStatus: Admin.photogallery
    {
        static int _albumID;
        
        public AlbumStatus()
        {   }

        public AlbumStatus(int AlbumID)
        {
            this.AlbumID = AlbumID;
        }

        public int AlbumID
        {
            get { return _albumID; }
            set { _albumID = value; }
        }

        public void Refresh()
        {
            RefreshUpdatePanel();
        }
    }
}