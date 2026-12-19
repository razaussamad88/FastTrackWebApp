using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.HtmlControls;

namespace RaxOnline.Model
{
    public class operationStatus
    {
        
        bool _status; string _message; Exception _exp; Guid _insertedRowID;
        public static String ErrMessage = "";

        #region Encapsulate
        public bool Status
        {
            get { return _status; }
            set { _status = value; }
        }


        public string Message
        {
            get { return _message; }
            set { _message = value; }
        }


        public Exception Exp
        {
            get { return _exp; }
            set { _exp = value; }
        }


        public Guid InsertedRowID
        {
            get { return _insertedRowID; }
            set { _insertedRowID = value; }
        }
        #endregion


        public operationStatus()
        { }

        public operationStatus(bool status, string message, Exception exp)
            : this(status, message, exp, Guid.Empty)
        { }

        public operationStatus(bool status, string message, Exception exp, Guid insertedRowID)
        {
            this.Status = status;
            ErrMessage = this.Message = message;
            this.Exp = exp;
            this.InsertedRowID = insertedRowID;
        }

        public static void SaveException(String ExceptionMessage)
        {
            ErrMessage = ExceptionMessage;
        }

        public static void CurrentStatus(String ExceptionMessage, HtmlGenericControl ErrorBox)
        {
            switch(ExceptionMessage)
            {
                case "":
                    ErrorBox.InnerHtml = "";
                    ErrorBox.Visible = false;
                    break;
                case "success":
                    ErrorBox.InnerHtml = "Operation Success : <i>Information has been saved!</i>";
                    ErrorBox.Attributes.Add("class", "success-box");
                    ErrorBox.Visible = true;
                    break;
                default:
                    ErrorBox.InnerHtml = ExceptionMessage;
                    ErrorBox.Attributes.Add("class", "error-box");
                    ErrorBox.Visible = true;
                    break;
            }

            operationStatus.ErrMessage = "";
        }
    }
}