using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RaxOnline.Model;

namespace RaxOnline.Data
{
    public abstract class contactDBBase : DBBase
    {
        public static contactDBBase Create()
        {
            string typeString = "RaxOnline.Data.contactDBLINQ";
            Type dbType = Type.GetType(typeString);
            return (contactDBBase)Activator.CreateInstance(dbType);
        }

        public abstract IEnumerable<contactus> getcontact();

        public virtual operationStatus DeleteContact(contactus contact)
        {
            RaxOnlineDBDataContext context = null;

            try
            {
                context = DataContext;
                context.contactus.Attach(contact, true);
                context.contactus.DeleteOnSubmit(contact);
                context.SubmitChanges();
            }

            catch (Exception exp)
            {
                return new operationStatus(false, exp.Message, exp);
            }

            finally
            {
                if (context != null)
                    context.Dispose();
            }

            return new operationStatus(true, null, null);
        }
    }
}