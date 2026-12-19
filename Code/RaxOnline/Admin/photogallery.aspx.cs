using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using RaxOnline.Biz.Class;
using RaxOnline.Biz.Method;
using RaxOnline.Biz;

namespace RaxOnline.Admin
{
    public partial class photogallery : System.Web.UI.Page
    {
        protected void ddlAlbumName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.ddlAlbumName.SelectedItem.Text == "<Select Album>")
            {
                // Call an function to create new album
                this.txtbxAlbumName.Visible = false;
                this.btnCreateAlbum.Visible = false;
                this.hlinkAddMore.Visible = false;
            }

            else if (this.ddlAlbumName.SelectedItem.Text == "<Create New Album>")
            {
                // Call an function to create new album
                this.txtbxAlbumName.Visible = true;
                this.btnCreateAlbum.Visible = true;
                this.hlinkAddMore.Visible = false;
                this.txtbxAlbumName.Focus();
            }

            // if any album selected
            else
            {
                this.txtbxAlbumName.Visible = false;
                this.btnCreateAlbum.Visible = false;
                this.hlinkAddMore.Visible = true;

                // Store selected album value, to add new photos to the right Album Directory (in ~/App_Code/Upload.cs)
                AlbumStatus selectedAlbum = new AlbumStatus(Int32.Parse(ddlAlbumName.SelectedValue));

                // Update ListView with new record
                this.ListView1.DataBind();
                this.UP_PhotoGallery.Update();
            }
        }

        protected void UpdatePanel2_Load(object sender, EventArgs e)
        {
            //ScriptManager.RegisterStartupScript(UP_PhotoGallery, UP_PhotoGallery.GetType(), "initializeTinyMCE", "GetMyEditor(0);", true);
            //ScriptManager.RegisterOnSubmitStatement(UpdatePanel2, UP_PhotoGallery.GetType(), "saveTinyMCE", "tinyMCE.triggerSave();");
        }

        protected void btnCreateAlbum_Click(object sender, EventArgs e)
        {
            // 1. create album directory

            // 2. selected new ablum in dropdown
            //status = new AlbumStatus(this.DropDownList1.SelectedItem.Text, this.DropDownList1.SelectedIndex);

            // 3. refresh listview w.r.t ablum records
        }

        public void RefreshUpdatePanel()
        {
            //this.UpdatePanel2.Update();
        }

        protected void ListView1_ItemUpdating(object sender, ListViewUpdateEventArgs e)
        {
            ListView obj = sender as ListView;
            int aid = (int)obj.DataKeys[0].Value;

            String albumDirectory = photoalbumBO.getPhotoAlbumDirectoryByAlbumID(aid);
            albumDirectory = Constants.PhotoDirectory + albumDirectory;

            FileObject.Upload_PhotoWithThumb(sender, "fileUploadControl", FileObject.FileTypeList.photo, FileObject.EntryMode.update, FileObject.FileNature.cover, albumDirectory, null);
        }

        protected void ListView1_ItemDeleting(object sender, ListViewDeleteEventArgs e)
        {
            // delete thumbnail image
            String photoThumb = Constants.PhotoDirectory;
            photoThumb = photoThumb + e.Values["directory"].ToString() + "/thumb/" + e.Values["photo"].ToString();

            photoThumb = HttpContext.Current.Server.MapPath(photoThumb);
            System.IO.File.Delete(photoThumb);

            // delete origional image
            String photo = Constants.PhotoDirectory;
            photo = photo + e.Values["directory"] + "/" + e.Values["photo"].ToString();

            photo = HttpContext.Current.Server.MapPath(photo);
            System.IO.File.Delete(photo);
        }
    }
}