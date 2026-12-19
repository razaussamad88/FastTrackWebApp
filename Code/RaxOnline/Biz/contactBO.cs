using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RaxOnline.Data;
using RaxOnline.Model;
using System.ComponentModel;

namespace RaxOnline.Biz
{
    public class contactBO
    {
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public IEnumerable<contactus> getNewsfeed()
        {
            return contactDBBase.Create().getcontact();
        }

        [DataObjectMethod(DataObjectMethodType.Delete, true)]
        public static void deleteNewsfeed(contactus contact)
        {
            operationStatus opStatus = contactDBBase.Create().DeleteContact(contact);

            if (!opStatus.Status)
            {
                //throw new ApplicationException(String.Format("Error occurred in BizLayer.DeleteNewsfeed: {0}", opStatus.Exp.Message));
                throw new ApplicationException(opStatus.Exp.Message);
            }
        }
    }
}