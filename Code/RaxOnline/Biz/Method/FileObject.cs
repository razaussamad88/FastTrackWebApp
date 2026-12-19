using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.IO;
using SysImg = System.Drawing;
using System.Drawing.Imaging;
using RaxOnline.Admin;

namespace RaxOnline.Biz.Method
{
    public partial class FileObject : Page
    {
        public enum FileTypeList { photo, video };
        public enum FileNature { cover, content };
        public enum EntryMode { update, insert };
        public static List<String> ContentImageTypeList1 = new List<String> { "image/jpg", "image/jpeg", "image/png", "image/gif" };
        public static List<String> ContentImageTypeList2 = new List<String> { "jpg", "jpeg", "png", "gif" };
        public static List<String> ContentVideoTypeList = new List<String> { "video/mp4" };

        private static bool Get_ContentType1(FileTypeList FileType, String ContentType)
        {
            switch (FileType)
            {
                case FileTypeList.photo:
                    foreach (String i in ContentImageTypeList1)
                    {
                        if (i == ContentType)
                        {
                            return true;
                        }
                    }
                    break;

                case FileTypeList.video:
                    foreach (var i in ContentVideoTypeList)
                    {
                        if (i == ContentType)
                        {
                            return true;
                        }
                    }
                    break;
            }

            return false;
        }

        private static bool Get_ContentType2(FileTypeList FileType, String ContentType)
        {
            switch (FileType)
            {
                case FileTypeList.photo:
                    foreach (String i in ContentImageTypeList2)
                    {
                        if (i == ContentType.ToLower())
                        {
                            return true;
                        }
                    }
                    break;

                case FileTypeList.video:
                    foreach (var i in ContentVideoTypeList)
                    {
                        if (i == ContentType)
                        {
                            return true;
                        }
                    }
                    break;
            }

            return false;
        }

        public static String Upload_File(object Item, String ControlName, FileTypeList FileType, String FileDestination)
        {
            ListView LVItem = (ListView)Item;
            //FileUpload fUpload = (FileUpload)LVItem.InsertItem.FindControl(ControlName);

            AjaxControlToolkit.AsyncFileUpload fUpload = (AjaxControlToolkit.AsyncFileUpload)LVItem.InsertItem.FindControl(ControlName);

            String filename = String.Empty;

            if (fUpload.HasFile && Get_ContentType1(FileType, fUpload.PostedFile.ContentType))
            {
                String path = "";

                String ext = fUpload.FileName.Substring((fUpload.FileName.LastIndexOf('.') + 1));

                filename = DateTime.Now.Ticks.ToString();
                filename += "." + ext;
                path = FileDestination + "/" + filename;

                String absolute_path = HttpContext.Current.Server.MapPath(path);

                // Upload Origional File
                fUpload.SaveAs(absolute_path);

                // generate thumbnail
                path = HttpContext.Current.Server.MapPath(path);
                absolute_path = HttpContext.Current.Server.MapPath(FileDestination) + @"\thumb\" + filename;

                // Upload Thumb File
                ResizeImage(path, absolute_path, 55, 55);
            }

            return filename;
        }

        public static String MakeUniqueDirectory(String CreateOnThisPath)
        {
            CreateOnThisPath = HttpContext.Current.Server.MapPath(CreateOnThisPath);

            String NewPath = DateTime.Now.Ticks.ToString();
            CreateOnThisPath += NewPath;

            Directory.CreateDirectory(CreateOnThisPath);

            return NewPath;
        }

        public static void DeleteDirectory(Object path)
        {
            String albumDirectory = HttpContext.Current.Server.MapPath(path.ToString());

            //System.IO.Directory.Delete(albumDirectory, true);
            DirectoryInfo dir = new DirectoryInfo(albumDirectory);

            if (dir.Exists)
                DeleteDirectory(albumDirectory);
        }

        public static void DeleteFile(Object DirectoryAndFile)
        {
            String[] path = DirectoryAndFile.ToString().Split(';');

            // delete thumbnail image
            String photoThumb = "~/Content/photo/";
            photoThumb = photoThumb + path[0] + "/thumb/" + path[1];

            photoThumb = HttpContext.Current.Server.MapPath(photoThumb);

            FileInfo file = new FileInfo(photoThumb);
            file.Delete();

            // delete origional image
            String photo = "~/Content/photo/";
            photoThumb = photoThumb + path[0] + "/" + path[1];

            photo = HttpContext.Current.Server.MapPath(photo);

            file = new FileInfo(photo);
            file.Delete();
        }

        public static String MakeThumbDirectory(String Root_Directory, String Album_Directory)
        {
            String CreateOnThisPath = HttpContext.Current.Server.MapPath(Root_Directory + Album_Directory) + "/thumb";

            Directory.CreateDirectory(CreateOnThisPath);

            return CreateOnThisPath;
        }

        private static void EnsureUploadDirectories(String FileDestination)
        {
            String destinationPath = HttpContext.Current.Server.MapPath(FileDestination);

            Directory.CreateDirectory(destinationPath);
            Directory.CreateDirectory(Path.Combine(destinationPath, "thumb"));
        }

        // This Method is just for CodeBehind EventHandler
        public static String Upload_PhotoWithThumb(object Item, String ControlName, FileTypeList FileType, EntryMode Mode, FileNature FileNatureType, String FileDestination, String OldValue)
        {
            ListView LVItem = (ListView)Item;
            FileUpload fUpload = new FileUpload();
            String filename = "";

            switch (Mode)
            {
                case EntryMode.insert:
                    fUpload = (FileUpload)LVItem.InsertItem.FindControl(ControlName);
                    break;
                case EntryMode.update:
                    fUpload = (FileUpload)LVItem.EditItem.FindControl(ControlName);
                    break;
                default:
                    break;
            }

            if (fUpload.HasFile && Get_ContentType1(FileType, fUpload.PostedFile.ContentType))
            {
                String path = "";
                EnsureUploadDirectories(FileDestination);

                String ext = fUpload.FileName.Substring((fUpload.FileName.LastIndexOf('.') + 1));

                switch (FileNatureType)
                {
                    case FileNature.cover:
                        if (ext.ToLower() == "jpg" || ext.ToLower() == "jpeg" ||
                            ext.ToLower() == "png" || ext.ToLower() == "gif")
                        {
                            filename = "cover.jpg";
                            path = FileDestination + "/" + filename;
                        }

                        else
                            return String.Empty;

                        break;

                    case FileNature.content:
                        {
                            if (Mode == EntryMode.insert)
                            {
                                filename = DateTime.Now.Ticks.ToString();
                                filename += "." + ext;
                                path = FileDestination + "/" + filename;
                            }

                            else if (Mode == EntryMode.update)
                            {
                                filename = OldValue;
                                path = FileDestination + "/" + filename;
                            }
                            break;
                        }

                    default:
                        break;
                }

                String absolute_path = HttpContext.Current.Server.MapPath(path);

                // Upload Origional File
                if (FileNatureType == FileNature.cover)
                {
                    using (SysImg.Image cover = SysImg.Image.FromStream(fUpload.PostedFile.InputStream))
                    {
                        cover.Save(absolute_path, ImageFormat.Jpeg);
                    }
                }
                else
                {
                    fUpload.SaveAs(absolute_path);
                }

                // generate thumbnail
                path = HttpContext.Current.Server.MapPath(path);
                absolute_path = HttpContext.Current.Server.MapPath(FileDestination) + @"\thumb\" + filename;

                // Upload Thumb File
                ResizeImage(path, absolute_path, 55, 55);
            }

            return filename;
        }

        // This Method is just for HttpPostedFile by FLEX Based 'Upload.cs'
        public static bool Upload_PhotoWithThumb(HttpPostedFile FileSource, FileTypeList FileType, String FileDestination, ref String PhotoName)
        {
            String ext = FileSource.FileName.Substring((FileSource.FileName.LastIndexOf('.') + 1));

            if (Get_ContentType2(FileType, ext))
            {
                String filename = DateTime.Now.Ticks.ToString();
                PhotoName = filename += "." + ext;
                String path = FileDestination + "/" + filename;
                EnsureUploadDirectories(FileDestination);

                String absolute_path = HttpContext.Current.Server.MapPath(path);

                // Upload Origional File
                FileSource.SaveAs(absolute_path);

                // generate thumbnail
                path = HttpContext.Current.Server.MapPath(path);
                absolute_path = HttpContext.Current.Server.MapPath(FileDestination) + @"\thumb\" + filename;

                // Upload Thumb File
                ResizeImage(path, absolute_path, 55, 55);

                return true;
            }

            return false;
        }

        // This Method is just for CodeBehind EventHandler
        public static void Upload_VideoWithThumb(object Item, String ControlName, FileTypeList FileType, EntryMode Mode, FileNature FileNatureType, String FileDestination, String OldValue)
        {
            ListView LVItem = (ListView)Item;

            FileUpload fUpload = new FileUpload();

            switch (Mode)
            {
                case EntryMode.insert:
                    fUpload = (FileUpload)LVItem.InsertItem.FindControl(ControlName);
                    break;
                case EntryMode.update:
                    fUpload = (FileUpload)LVItem.EditItem.FindControl(ControlName);
                    break;
                default:
                    break;
            }

            if (fUpload.HasFile && Get_ContentType1(FileType, fUpload.PostedFile.ContentType))
            {
                String filename = "";
                String path = "";
                EnsureUploadDirectories(FileDestination);

                String ext = fUpload.FileName.Substring((fUpload.FileName.LastIndexOf('.') + 1));

                //switch (FileNatureType)
                //{
                //    case FileNature.cover:
                //        filename = "cover." + ext;
                //        path = FileDestination + "/" + filename;
                //        break;
                //    case FileNature.content:
                //        filename = DateTime.Now.Ticks.ToString();
                //        filename += "." + ext;
                //        path = FileDestination + "/" + filename;
                //        break;
                //    default:
                //        break;
                //}


                filename = DateTime.Now.Ticks.ToString();
                filename += "." + ext;
                path = FileDestination + "/" + filename;

                String absolute_path = HttpContext.Current.Server.MapPath(path);

                // Upload Origional File
                fUpload.SaveAs(absolute_path);
                /*
                // generate thumbnail
                path = HttpContext.Current.Server.MapPath(path);
                absolute_path = HttpContext.Current.Server.MapPath(FileDestination) + @"\thumb\" + filename;

                // Upload Thumb File
                ResizeImage(path, absolute_path, 55, 55);*/
            }
        }

        private static void ResizeImage(string OriginalFile, string NewFile, int NewWidth, int MaxHeight)
        {
            System.Drawing.Image FullsizeImage = System.Drawing.Image.FromFile(OriginalFile);

            // Prevent using images internal thumbnail
            FullsizeImage.RotateFlip(System.Drawing.RotateFlipType.Rotate180FlipNone);
            FullsizeImage.RotateFlip(System.Drawing.RotateFlipType.Rotate180FlipNone);
            /*
                if (FullsizeImage.Width <= NewWidth)
                {
                    NewWidth = FullsizeImage.Width;
                }
            */
            int NewHeight = FullsizeImage.Height * NewWidth / FullsizeImage.Width;
            if (NewHeight > MaxHeight)
            {
                // Resize with height instead
                NewWidth = FullsizeImage.Width * MaxHeight / FullsizeImage.Height;
                NewHeight = MaxHeight;
            }

            System.Drawing.Image NewImage = FullsizeImage.GetThumbnailImage(NewWidth, NewHeight, null, IntPtr.Zero);

            // Clear handle to original file so that we can overwrite it if necessary
            FullsizeImage.Dispose();

            // Save resized picture
            NewImage.Save(NewFile);
        }

        private static bool DeleteDirectory(String target_dir)
        {
            bool result = false;

            string[] files = Directory.GetFiles(target_dir);
            string[] dirs = Directory.GetDirectories(target_dir);

            foreach (string file in files)
            {
                File.SetAttributes(file, FileAttributes.Normal);
                File.Delete(file);
            }

            foreach (string dir in dirs)
            {
                DeleteDirectory(dir);
            }

            try
            {
                (new DirectoryInfo(target_dir)).Attributes = FileAttributes.Normal;
                Directory.Delete(target_dir, false);
            }

            catch
            {
                (new DirectoryInfo(target_dir)).Attributes = FileAttributes.Normal;
                Directory.Delete(target_dir);
            }

            return result;
        }

    }
}