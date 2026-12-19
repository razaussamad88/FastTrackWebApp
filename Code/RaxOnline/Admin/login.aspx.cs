using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;

namespace RaxOnline.Admin
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void login_btn_Click(object sender, EventArgs e)
        {
            if (FormsAuthentication.Authenticate(this.txtbxID.Text, this.txtbxPwd.Text))
            {
                FormsAuthentication.RedirectFromLoginPage(this.txtbxID.Text, true);                
            }
            else
            {
                this.lblErr.Text = "Invalid ID or Password";
            }
        }
    }
}