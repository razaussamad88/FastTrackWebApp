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
    public partial class photoalbum : System.Web.UI.Page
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
            //   ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "initializeTinyMCE", "GetMyEditor(0);", true);
            // ScriptManager.RegisterOnSubmitStatement(UpdatePanel1, UpdatePanel1.GetType(), "saveTinyMCE", "tinyMCE.triggerSave();");
        }

        protected void ListView1_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            switch (e.CommandName.ToLower())
            {
                case "delete":
                    DeletePhotoAlbum(e.CommandArgument);
                    break;

                case "update":
                    UpdatePhotoAlbum(sender);
                    break;

                case "insert":
                    InsertPhotoAlbum(sender, e);
                    break;
            }
        }

        private void DeletePhotoAlbum(Object directory)
        {
            if (IsNewPage())
            {
                // delete video album folder
                String albumDirectory = Constants.PhotoDirectory;
                albumDirectory += directory.ToString();

                FileObject.DeleteDirectory(albumDirectory);
                IsOperationDone = true;

                NewPage();
            }

            else
            {
                IsOperationDone = false;
            }
        }

        private void UpdatePhotoAlbum(Object sender)
        {
            if (IsNewPage())
            {
                ListView obj = sender as ListView;
                int aid = (int)obj.DataKeys[0].Value;
                obj.ItemUpdating += new EventHandler<ListViewUpdateEventArgs>(obj_ItemUpdating);

                String albumDirectory = this.AlbumDir = photoalbumBO.getPhotoAlbumDirectoryByAlbumID(aid);
                albumDirectory = Constants.PhotoDirectory + albumDirectory;

                FileObject.Upload_PhotoWithThumb(sender, "fileUploadControl", FileObject.FileTypeList.photo, FileObject.EntryMode.update, FileObject.FileNature.cover, albumDirectory, null);

                IsOperationDone = true;

                NewPage();
            }

            else
            {
                IsOperationDone = false;
            }
        }

        private void InsertPhotoAlbum(Object sender, ListViewCommandEventArgs e)
        {
            if (IsNewPage())
            {
                // Create new directory
                this.AlbumDir = FileObject.MakeUniqueDirectory(Constants.PhotoDirectory);

                ListView obj = sender as ListView;
                obj.ItemInserting += new EventHandler<ListViewInsertEventArgs>(obj_ItemInserting);

                // Create thumb directory as a sub-directory
                FileObject.MakeThumbDirectory(Constants.PhotoDirectory, this.AlbumDir);

                String AlbumPath = Constants.PhotoDirectory + this.AlbumDir;

                FileObject.Upload_PhotoWithThumb(sender, "fileUploadControl", FileObject.FileTypeList.photo, FileObject.EntryMode.insert, FileObject.FileNature.cover, AlbumPath, null);

                IsOperationDone = true;

                NewPage();
            }

            else
            {
                IsOperationDone = false;
            }
        }

        /* Programmatically Generated Event-Handler */
        private void obj_ItemInserting(object sender, ListViewInsertEventArgs e)
        {
            e.Values["directory"] = this.AlbumDir;
        }

        private void obj_ItemUpdating(object sender, ListViewUpdateEventArgs e)
        {
            e.NewValues["directory"] = this.AlbumDir;
        }
    }
}