using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RaxOnline.Data;

namespace RaxOnline.Biz.Method
{
    public class PrintMethod
    {
        public static String DateOnly(DateTime d)
        {
            return d.ToString("dd/MM/yyyy");
        }

        public static String GetDirectory(Object k)
        {
            photoalbum photo = k as photoalbum;
            return photo.directory;
        }
    }
}