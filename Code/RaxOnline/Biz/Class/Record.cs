using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RaxOnline.Biz.Class
{
    public class Record
    {
        private static bool _IsOperationDone = false;

        public static bool IsOperationDone
        {
            get { return Record._IsOperationDone; }
            set { Record._IsOperationDone = value; }
        }
    }
}