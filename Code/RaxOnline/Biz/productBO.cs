using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RaxOnline.Data;

namespace RaxOnline.Biz
{
    public class productBO
    {
        public IEnumerable<product> GetProduct()
        {
            return productDBBase.Create().GetProduct();
        }

        public IEnumerable<generalspec> GetProductSpecification(int gsid)
        {
            return productDBBase.Create().GetProductSpecification(gsid);
        }

        public void InsertProduct(product p)
        {
            productDBBase.Create().InsertProduct(p);
        }

        public void UpdateProduct(product p)
        {
            productDBBase.Create().UpdateProduct(p);
        }

        public void UpdateProductSpecification(generalspec g)
        {
            productDBBase.Create().UpdateProductSpecification(g);
        }

        public void DeleteProduct(product p)
        {
            productDBBase.Create().DeleteProduct(p);
        }
    }
}