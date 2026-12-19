using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RaxOnline.Admin
{
    public partial class newsfeed : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
        }

        protected void UpdatePanel1_Load(object sender, EventArgs e)
        {
            //if (ListView1 != null && ListView1.InsertItem != null && ListView1.InsertItem.Controls[7] != null)
            //{
            //    String func1 = "GetMyEditor(1,'" + ListView1.InsertItem.Controls[7].UniqueID + "');";
            //    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "initializeTinyMCE", func1, true);
            //}

            //if (ListView1 != null && ListView1.EditItem != null && ListView1.EditItem.Controls[7] != null)
            //{
            //    String func2 = "GetMyEditor(1,'" + ListView1.EditItem.Controls[7].UniqueID + "');";
            //    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "initializeTinyMCE", func2, true);
            //}
            
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "initializeTinyMCE", "GetMyEditor(0);", true);
            ScriptManager.RegisterOnSubmitStatement(UpdatePanel1, UpdatePanel1.GetType(), "saveTinyMCE", "tinyMCE.triggerSave();");
        }

        protected void csGetMyEditor(object sender)
        {
            TextBox textarea = (TextBox)sender;
            String func = "GetMyEditor(1," + textarea.ClientID + ");";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "initializeTinyMCE", func, true);
        }
    }
}