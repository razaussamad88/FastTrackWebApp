using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RaxOnline.Biz.Class
{
    public class Global
    {
        private static bool _IsUploaded;

        public static bool IsUploaded
        {
            get { return _IsUploaded; }
            set { _IsUploaded = value; }
        }

        public static void Dispose()
        {
            _IsUploaded = false;
        }
    }
}