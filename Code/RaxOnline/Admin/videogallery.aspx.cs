using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using RaxOnline.Biz.Method;
using RaxOnline.Model;
using RaxOnline.Biz.Class;
using RaxOnline.Biz;
using Subgurim.Controles;

namespace RaxOnline.Admin
{
    public partial class videogallery : System.Web.UI.Page
    {
        private static String CreatedAlbumName = String.Empty;
        private String UploadedItem = String.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                NewPage();
            }

            this.err_message_box.Visible = false;

            operationStatus.CurrentStatus(operationStatus.ErrMessage, err_message_box);

            Page.AsyncTimeout = new TimeSpan(0, 20, 0);











            ListView1.DataBind();

            if (ListView1.InsertItem != null)
            {
                setUploader(ListView1);
                FileUploaderAJAX fUpload = (FileUploaderAJAX)ListView1.InsertItem.FindControl("fileUploadControl");

                if (fUpload.IsPosting)
                {
                    UploadedItem = Guid.NewGuid().ToString();
                    managePost(UploadedItem, fUpload);
                }
            }



        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }

        protected bool IsNewPage()
        {
            // if Session is empty, then checks ViewState
            // if ViewState found then jump to Home Page,
            // bcoz your Session is cleared :(
            if (Session["CheckRefresh"] == null && ViewState["CheckRefresh"] != null)
            {
                Response.Redirect(Constants.AdminRoot);
            }

            if (ViewState["CheckRefresh"].ToString() == Session["CheckRefresh"].ToString())
            {
                return true;
            }

            return false;
        }

        protected void NewPage()
        {
            Session["CheckRefresh"] = Server.UrlDecode(DateTime.Now.ToString());
        }

        protected void UP_VideoAlbum_Load(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(CreatedAlbumName))
            {
                ListItem tmp = new ListItem(CreatedAlbumName);

                ddlAlbumName.DataBind();

                ddlAlbumName.SelectedIndex = ddlAlbumName.Items.IndexOf(tmp);

                CreatedAlbumName = String.Empty;
            }
        }

        protected void UP_VideoGallery_Load(object sender, EventArgs e)
        {
            
        }

        protected void btnCreateAlbum_Click(object sender, EventArgs e)
        {
            // Create new directory
            String AlbumDir = FileObject.MakeUniqueDirectory(Constants.VideoDirectory);


            // Create thumb directory as a sub-directory
            FileObject.MakeThumbDirectory(Constants.VideoDirectory, AlbumDir);


            // Made new directory entry into database
            RaxOnline.Data.videoalbum obj = new RaxOnline.Data.videoalbum();
            obj.directory = AlbumDir;
            obj.name = txtbxAlbumName.Text.Trim();

            Record.IsOperationDone = true;

            new videoalbumBO().insertVideoAlbum(obj);


            // Selected new directory in Dropdown Menu
            CreatedAlbumName = txtbxAlbumName.Text;


            // Update VideoAlbum UpdatePanel
            UP_VideoAlbum.Update();
        }

        protected void ddlAlbumName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.ddlAlbumName.SelectedItem.Text == "<Select Album>")
            {
                this.txtbxAlbumName.Visible = false;
                this.btnCreateAlbum.Visible = false;
                this.ListView1.Visible = false;
            }

            else if (this.ddlAlbumName.SelectedItem.Text == "<Create New Album>")
            {
                // Call an function to create new album
                this.txtbxAlbumName.Visible = true;
                this.btnCreateAlbum.Visible = true;
                this.txtbxAlbumName.Focus();
                this.ListView1.Visible = false;
            }

            // if any album selected
            else
            {
                this.txtbxAlbumName.Visible = false;
                this.btnCreateAlbum.Visible = false;
                this.ListView1.Visible = true;

                // Update ListView with new record
                this.ListView1.DataBind();
                this.UP_VideoGallery.Update();
            }
        }

        protected void ListView1_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            switch (e.CommandName.ToLower())
            {
                case "playvideo":
                    PlayVideo(e.CommandArgument);
                    break;

                case "insert":
                    InsertVideoRecord(sender);
                    break;

                case "update":
                    UpdateVideoRecord(sender);
                    break;

                case "delete":
                    //DeleteVideoRecord(sender);
                    break;
            }
        }

        private void PlayVideo(Object DirectoryAndVideo)
        {
            String[] arg = DirectoryAndVideo.ToString().Split(';');

            String loadvideo = "../Content/video/" + arg[0] + "/" + arg[1];
            ScriptManager.RegisterStartupScript(this, this.GetType(), "loadPlayerVideo", "loadvideo('" + loadvideo + "');", true);
        }

        private void InsertVideoRecord(Object sender)
        {
            ListView lv = sender as ListView;
            lv.ItemInserting += new EventHandler<ListViewInsertEventArgs>(lv_ItemInserting);
        }

        private void UpdateVideoRecord(Object sender)
        {
            ListView lv = sender as ListView;
            lv.ItemUpdating += new EventHandler<ListViewUpdateEventArgs>(lv_ItemUpdating);
        }

        protected void lv_ItemUpdating(object sender, ListViewUpdateEventArgs e)
        {
            //String album_dir = e.NewValues["directory"].ToString();
            //FileObject.File_Upload(sender, "fileUploadControl", FileObject.FileTypeList.photo, FileObject.EntryMode.update, FileObject.FileNature.cover, album_dir, null);
        }

        protected void lv_ItemInserting(object sender, ListViewInsertEventArgs e)
        {
            if (IsNewPage())
            {
                e.Values["video"] = UploadedItem;
                Record.IsOperationDone = false;
            }

            else
            {
                Record.IsOperationDone = false;
            }
        }





        private void setUploader(ListView LV)
        {
            if (LV.InsertItem != null)
            {
                FileUploaderAJAX fUpload = (FileUploaderAJAX)LV.InsertItem.FindControl("fileUploadControl");

                String inline_style = "float: right; margin-top: 3px; margin-right:5px";
                fUpload.text_Delete = fUpload.text_X = "<img src='image/delete.png' style='" + inline_style + "' />";

                fUpload.text_Add = "<div class='FileUploaderAJAX-Add'><span>Upload File</span></div>";

                inline_style = "";
                fUpload.text_Uploading = "<center><img src='image/uploading.gif' style='" + inline_style + "' /></center>";
            }
        }

        private void managePost(String FileRenameTo, FileUploaderAJAX fUpload)
        {
            HttpPostedFileAJAX pf = fUpload.PostedFile;
            const String SAVED = "~/Content/video";

            // max file size in Bytes
            const int MB = 1024 * 1024;
            const int MAX_FILE_SIZE = 300 * MB;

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