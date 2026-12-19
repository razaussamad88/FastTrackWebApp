using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RaxOnline.Biz.Class
{
    public class Constants
    {
        private const String _AdminRoot = @"~/Admin/";
        private const String _PhotoDirectory = @"~/Content/photo/";
        private const String _ProductDirectory = @"~/Content/product/";
        private const String _VideoDirectory = @"~/Content/video/";

        public static String AdminRoot
        {
            get { return _AdminRoot; }
        }

        public static String PhotoDirectory
        {
            get { return _PhotoDirectory; }
        }

        public static String VideoDirectory
        {
            get { return _VideoDirectory; }
        }

        public static String ProductDirectory
        {
            get { return _ProductDirectory; }
        }
    }
}