using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Subgurim.Controles;
using RaxOnline.Biz.Class;
using System.IO;

namespace RaxOnline.Data
{
    public class FileUploadAJAXExt
    {
        public static void setUploader(FileUploaderAJAX FileUploaderAJAX1)
        {
            String inline_style = "float: right; margin-top: 3px;";
            FileUploaderAJAX1.text_Delete = FileUploaderAJAX1.text_X = "<img src='" + HttpContext.Current.Request.MapPath("~/Admin/image/delete.png") + "' style='" + inline_style + "' />";

            FileUploaderAJAX1.text_Add = "<div class='FileUploaderAJAX-Add'><span>Upload File</span></div>";

            inline_style = "float: right; margin-top: 3px;";
            FileUploaderAJAX1.text_Uploading = "<img src='" + HttpContext.Current.Request.MapPath("~/Admin/image/uploading.gif") + "' style='" + inline_style + "' />";
        }

        public static void managePost(FileUploaderAJAX FileUploaderAJAX1, String FileRenameTo)
        {
            HttpPostedFileAJAX pf = FileUploaderAJAX1.PostedFile;
            const String SAVED = "~/temp";

            // max file size in Bytes
            const int MB = 1024 * 1024;
            const int MAX_FILE_SIZE = 10 * MB;

            Global.IsUploaded = false;

            if (pf.ContentLength <= MAX_FILE_SIZE)
            {
                String ext = Path.GetExtension(pf.FileName);
                pf.FileName = FileRenameTo + ext;

                FileUploaderAJAX1.SaveAs(SAVED, pf.FileName);
                pf.responseMessage_Uploaded_Saved = "<span style='color:dark-green; font:9pt arial'>Upload Complete</span>";

                if (pf.Saved)
                {
                    Global.IsUploaded = true;
                }
            }

            else
                pf.responseMessage_Uploaded_NotSaved = "<span style='color:red; font:9pt arial'>Error: Image must be JPEG and Size upto 5KB</span>";
        }
        /*
        protected void Button1_Click(object sender, EventArgs e)
        {
            if (global.IsUploaded)
            {
                global.Dispose();
                Response.Write("hmm");
            }

            else
            {

            }
        }*/
    }
}