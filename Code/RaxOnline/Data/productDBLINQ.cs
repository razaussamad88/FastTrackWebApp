using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RaxOnline.Data;

namespace RaxOnline.Data
{
    public class productDBLINQ : productDBBase
    {
        public override IEnumerable<product> GetProduct()
        {
            using (RaxOnlineDBDataContext db = DataContext)
            {
                IEnumerable<product> pro = (from p in db.products
                                            select p).ToArray<product>();

                return pro;
            }
        }

        public override IEnumerable<generalspec> GetProductSpecification(int gsid)
        {
            using (RaxOnlineDBDataContext db = DataContext)
            {
                IEnumerable<generalspec> gen = (from g in db.generalspecs
                                                where gsid == g.gpid
                                                select g).ToArray<generalspec>();

                return gen;
            }
        }
    }
}