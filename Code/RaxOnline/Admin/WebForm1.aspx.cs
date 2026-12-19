using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Subgurim.Controles;
using System.IO;
using RaxOnline.Biz.Class;

namespace RaxOnline.Admin
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ListView1.DataBind();

            if (ListView1.InsertItem != null)
            {
                setUploader(ListView1);
                FileUploaderAJAX fUpload = (FileUploaderAJAX)ListView1.InsertItem.FindControl("fileUploadControl");

                if (fUpload.IsPosting)
                    this.managePost(Guid.NewGuid().ToString(), fUpload);
            }
        }

        private void setUploader(ListView LV)
        {
            if (LV.InsertItem != null)
            {
                FileUploaderAJAX fUpload = (FileUploaderAJAX)LV.InsertItem.FindControl("fileUploadControl");

                String inline_style = "float: right; margin-top: 3px;";
                fUpload.text_Delete = fUpload.text_X = "<img src='Content/delete.png' style='" + inline_style + "' />";

                fUpload.text_Add = "<div class='FileUploaderAJAX-Add'><span>Upload File</span></div>";

                inline_style = "float: right; margin-top: 3px;";
                fUpload.text_Uploading = "<img src='Content/uploading.gif' style='" + inline_style + "' />";
            }
        }

        private void managePost(String FileRenameTo, FileUploaderAJAX fUpload)
        {
            HttpPostedFileAJAX pf = fUpload.PostedFile;
            const String SAVED = "~/Content/video";

            // max file size in Bytes
            const int MB = 1024 * 1024;
            const int MAX_FILE_SIZE = 10 * MB;

            Global.IsUploaded = false;

            if (pf.ContentLength <= MAX_FILE_SIZE)
            {
                String ext = Path.GetExtension(pf.FileName);
                pf.FileName = FileRenameTo + ext;

                fUpload.SaveAs(SAVED, pf.FileName);
                pf.responseMessage_Uploaded_Saved = "<span style='color:dark-green; font:9pt arial'>Upload Complete</span>";

                if (pf.Saved)
                {
                    Global.IsUploaded = true;
                }
            }

            else
                pf.responseMessage_Uploaded_NotSaved = "<span style='color:red; font:9pt arial'>Error: Image must be JPEG and Size upto 5KB</span>";
        }
    }
}