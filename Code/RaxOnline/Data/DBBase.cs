using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RaxOnline.Biz;
using System.Configuration;

namespace RaxOnline.Data
{
    public abstract class DBBase
    {
        static string _connStr;

        protected virtual RaxOnlineDBDataContext DataContext
        {
            get
            {
                RaxOnlineDBDataContext context = new RaxOnlineDBDataContext();
                context.Connection.ConnectionString = this.ConnStr;

                return context;
            }
        }

        protected virtual string ConnStr
        {
            get
            {
                if (_connStr == null)
                { _connStr = ConfigurationManager.ConnectionStrings["fasttrackConnectionString"].ConnectionString; }

                return _connStr;
            }
        }
    }
}