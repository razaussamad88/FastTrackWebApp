using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using RaxOnline.Biz;
using RaxOnline.Data;
using RaxOnline.Biz.Method;
using RaxOnline.Biz.Class;

namespace RaxOnline.Admin
{
    public partial class product : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void LV_Product_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            switch (e.CommandName.ToLower())
            {
                // just UPDATE operation can be perform through both
                // ListView or DetailsView
                case "update":
                    UpdateProduct(sender);
                    UpdateGeneralSpec(sender);
                    break;


                // all other operations can be just performed by ListView
                /* --------------------------------------------------- */
                case "viewspec":
                    BindGeneralSpec(e.CommandName, e.Item, e.CommandArgument);
                    break;

                case "insert":
                    InsertProduct(sender);
                    break;

                case "delete":
                    //DeleteProduct(sender);
                    break;
                /* --------------------------------------------------- */
            }
        }

        private void InsertProduct(Object sender)
        {
            ListView lv = sender as ListView;
            lv.ItemInserting += new EventHandler<ListViewInsertEventArgs>(lv_ItemInserting);
        }

        private void UpdateProduct(Object sender)
        {
            ListView lv = sender as ListView;
            lv.ItemUpdating += new EventHandler<ListViewUpdateEventArgs>(lv_ItemUpdating);
        }

        private void lv_ItemUpdating(object sender, ListViewUpdateEventArgs e)
        {
            e.NewValues["photo"] = FileObject.Upload_PhotoWithThumb(sender, "fileUploadControl", FileObject.FileTypeList.photo, FileObject.EntryMode.update, FileObject.FileNature.content, Constants.ProductDirectory, e.NewValues["photo"].ToString());
        }

        private void lv_ItemInserting(object sender, ListViewInsertEventArgs e)
        {
            // copy product image
            e.Values["photo"] = FileObject.Upload_PhotoWithThumb(sender, "fileUploadControl", FileObject.FileTypeList.photo, FileObject.EntryMode.insert, FileObject.FileNature.content, Constants.ProductDirectory, null);
        }

        /* ################################# GENERAL SPECIFICATION ################################# */

        private void UpdateGeneralSpec(Object sender)
        {
            ListViewItem item = (ListViewItem)(sender as ListView).EditItem;

            DetailsView dv = (DetailsView)item.FindControl("DV_GeneralSpec");
            HtmlTableRow tr = (HtmlTableRow)item.FindControl("generalspec_row");


            if (tr.Visible)
            {
                dv.ItemUpdating += new DetailsViewUpdateEventHandler(DV_GeneralSpec_ItemUpdating);
                dv.UpdateItem(false);
            }
        }

        protected void DV_GeneralSpec_ItemUpdating(object sender, DetailsViewUpdateEventArgs e)
        {
            generalspec spec = new generalspec();
            DetailsView dv = sender as DetailsView;

            // bind Primary Key
            spec.gpid = (int)dv.DataKey.Value;

            int count = 0;

            foreach (DictionaryEntry i in e.NewValues)
            {
                // we bind only Data Values (not keys) in DetailView
                spec[count++] = i.Value;
            }

            new productBO().UpdateProductSpecification(spec);

            dv.ChangeMode(DetailsViewMode.ReadOnly);
            dv.DataSource = (new productBO().GetProductSpecification(spec.gpid));
            dv.DataBind();
        }

        protected void DV_GeneralSpec_ModeChange(object sender, DetailsViewModeEventArgs e)
        {
            DetailsView dv = sender as DetailsView;
            dv.DataSource = new RaxOnline.Biz.productBO().GetProductSpecification((Int32)dv.DataKey.Value);

            switch (e.NewMode)
            {
                case DetailsViewMode.Edit:
                    dv.ChangeMode(DetailsViewMode.Edit);
                    dv.DataBind();
                    break;

                default:
                    dv.ChangeMode(DetailsViewMode.ReadOnly);
                    dv.DataBind();
                    break;
            }
        }

        private void BindGeneralSpec(String cmdName, ListViewItem item, Object para)
        {
            LinkButton lnkBtn = (LinkButton)item.FindControl("LinkButton1");
            lnkBtn.Text = (lnkBtn.Text == "Show Specification") ? "Hide Specification" : "Show Specification";

            HtmlTableRow tr = (HtmlTableRow)item.FindControl("generalspec_row");
            tr.Visible = !tr.Visible;

            DetailsView lvSpec = item.FindControl("DV_GeneralSpec") as DetailsView;

            if (lvSpec != null)
            {
                if (tr.Visible)
                {
                    int val = (Object.Equals(para, "")) ? 0 : Int32.Parse(para.ToString());
                    lvSpec.DataSourceID = null;

                    // ProductSpecification table always bind from CodeBehind
                    // does not bind on .aspx file
                    lvSpec.DataSource = new productBO().GetProductSpecification(val);
                    lvSpec.DataBind();
                }
            }
        }
    }
}