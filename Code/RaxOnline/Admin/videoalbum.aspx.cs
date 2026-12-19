using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using RaxOnline.Biz.Method;
using RaxOnline.Biz.Class;
using RaxOnline.Biz;
using RaxOnline.Model;

namespace RaxOnline.Admin
{
    public partial class videoalbum : System.Web.UI.Page
    {
        protected static bool IsOperationDone = false;
        private String AlbumDir;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                NewPage();
            }

            this.err_message_box.Visible = false;

            operationStatus.CurrentStatus(operationStatus.ErrMessage, err_message_box);

            //ScriptManager.RegisterStartupScript(this, this.GetType(), "initializeTinyMCE", "GetMyEditor(0);", true);
            //ScriptManager.RegisterOnSubmitStatement(this, this.GetType(), "saveTinyMCE", "tinyMCE.triggerSave();");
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

        protected void UpdatePanel1_Load(object sender, EventArgs e)
        {
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "initializeTinyMCE", "GetMyEditor(0);", true);
            //ScriptManager.RegisterOnSubmitStatement(UpdatePanel1, UpdatePanel1.GetType(), "saveTinyMCE", "tinyMCE.triggerSave();");
        }

        protected void ListView1_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            switch (e.CommandName.ToLower())
            {
                case "delete":
                    DeleteVideoAlbum(e.CommandArgument);
                    break;

                case "update":
                    UpdateVideoAlbum(sender);
                    break;

                case "insert":
                    InsertVideoAlbum(sender, e);
                    break;
            }
        }

        private void DeleteVideoAlbum(Object directory)
        {
            if (IsNewPage())
            {
                // delete video album folder
                String albumDirectory = Constants.VideoDirectory;
                albumDirectory += directory.ToString();

                FileObject.DeleteDirectory(albumDirectory);
            }

            else
            {
                Record.IsOperationDone = false;
            }
        }

        private void UpdateVideoAlbum(Object sender)
        {
            if (IsNewPage())
            {
                ListView obj = sender as ListView;
                int aid = (int)obj.DataKeys[0].Value;

                String AlbumPath = videoalbumBO.getVideoAlbumDirectoryByAlbumID(aid);
                AlbumPath = Constants.VideoDirectory + AlbumPath;

                String IsEntry = FileObject.Upload_PhotoWithThumb(sender, "fileUploadControl", FileObject.FileTypeList.photo, FileObject.EntryMode.update, FileObject.FileNature.cover, AlbumPath, null);

                if (String.IsNullOrEmpty(IsEntry))
                {
                    Record.IsOperationDone = false;
                }

                else
                {
                    Record.IsOperationDone = true;
                }
            }

            else
            {
                Record.IsOperationDone = false;
            }
        }

        private void InsertVideoAlbum(Object sender, ListViewCommandEventArgs e)
        {
            if (IsNewPage())
            {
                // Create new directory
                this.AlbumDir = FileObject.MakeUniqueDirectory(Constants.VideoDirectory);

                ListView obj = sender as ListView;
                obj.ItemInserting += new EventHandler<ListViewInsertEventArgs>(obj_ItemInserting);

                // Create thumb directory as a sub-directory
                FileObject.MakeThumbDirectory(Constants.VideoDirectory, this.AlbumDir);

                String AlbumPath = Constants.VideoDirectory + this.AlbumDir;

                String IsEntry = FileObject.Upload_PhotoWithThumb(sender, "fileUploadControl", FileObject.FileTypeList.photo, FileObject.EntryMode.insert, FileObject.FileNature.cover, AlbumPath, null);

                if (String.IsNullOrEmpty(IsEntry))
                {
                    Record.IsOperationDone = false;
                }

                else
                {
                    Record.IsOperationDone = true;
                }
            }

            else
            {
                Record.IsOperationDone = false;
            }
        }

        /* Programmatically Generated Event-Handler */
        private void obj_ItemInserting(object sender, ListViewInsertEventArgs e)
        {
            e.Values["directory"] = this.AlbumDir;
        }
    }
}