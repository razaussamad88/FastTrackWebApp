using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RaxOnline.Model;

namespace RaxOnline.Data
{
    public abstract class productDBBase : DBBase
    {
        public static productDBBase Create()
        {
            String name = "RaxOnline.Data.productDBLINQ";
            Type dbtype = Type.GetType(name);
            return (productDBBase)Activator.CreateInstance(dbtype);
        }

        public abstract IEnumerable<product> GetProduct();
        public abstract IEnumerable<generalspec> GetProductSpecification(int gsid);

        public virtual operationStatus InsertProduct(product p)
        {
            RaxOnlineDBDataContext db = null;

            try
            {
                db = DataContext;

                // insert values into Products Table
                p.gpid = DateTime.Now.Ticks.GetHashCode();
                db.products.InsertOnSubmit(p);

                // insert values into GenealSpecification Table (just the key)
                generalspec gen = new generalspec();
                gen.gpid = (int)p.gpid;
                db.generalspecs.InsertOnSubmit(gen);

                db.SubmitChanges();
            }

            catch (Exception exp)
            {
                return new operationStatus(false, exp.Message, exp);
            }

            finally
            {
                if (db != null)
                {
                    db.Dispose();
                }
            }

            return new operationStatus(true, null, null);
        }

        public virtual operationStatus UpdateProduct(product p)
        {
            RaxOnlineDBDataContext db = null;

            try
            {
                db = DataContext;
                db.products.Attach(p, true);
                db.SubmitChanges();
            }

            catch (Exception exp)
            {
                return new operationStatus(false, exp.Message, exp);
            }

            finally
            {
                if (db != null)
                {
                    db.Dispose();
                }
            }

            return new operationStatus(true, null, null);
        }

        public virtual operationStatus UpdateProductSpecification(generalspec g)
        {
            RaxOnlineDBDataContext db = null;

            try
            {
                db = DataContext;
                db.generalspecs.Attach(g, true);
                db.SubmitChanges();
            }

            catch (Exception exp)
            {
                return new operationStatus(false, exp.Message, exp);
            }

            finally
            {
                if (db != null)
                {
                    db.Dispose();
                }
            }

            return new operationStatus(true, null, null);
        }

        public virtual operationStatus DeleteProduct(product p)
        {
            RaxOnlineDBDataContext db = null;

            try
            {
                db = DataContext;

                // delete values into GenealSpecification Table
                generalspec gen = new generalspec();
                gen.gpid = p.tid;
                db.generalspecs.Attach(gen, true);
                db.generalspecs.DeleteOnSubmit(gen);

                // delete values into Products Table
                db.products.Attach(p, true);
                db.products.DeleteOnSubmit(p);                

                db.SubmitChanges();
            }

            catch (Exception exp)
            {
                return new operationStatus(false, exp.Message, exp);
            }

            finally
            {
                if (db != null)
                {
                    db.Dispose();
                }
            }

            return new operationStatus(true, null, null);
        }
    }
}