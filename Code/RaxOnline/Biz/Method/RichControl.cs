using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using RaxOnline.Biz.Method;
using CKEditor.NET;
using CKEditor;

namespace RaxOnline.Biz.Method
{
    public class RichControl
    {
        public static String File_Upload(object Item, String ControlName)
        {
            ListView LVItem = (ListView)Item;

            CKEditorControl CKEditor = (CKEditorControl)LVItem.InsertItem.FindControl(ControlName);

             //CKEditor.Text;

            return "";
        }
    }
}