using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RaxOnline.Data
{
    public class contactDBLINQ : contactDBBase
    {
        public override IEnumerable<contactus> getcontact()
        {

            using (RaxOnlineDBDataContext context = DataContext)
            {
                IEnumerable<contactus> contact = (from v in context.contactus
                                                  select v).ToArray<contactus>();

                return contact;
            }
        }
    }
}