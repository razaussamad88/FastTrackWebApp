<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="RaxOnline.Admin.login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Login Administration - FastTrack</title>
    <link href="../../App_Themes/Admin/admin.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <table class="login-box" cellpadding="-1" cellspacing="10" border="0" width="300">
        <tr id="credential">
            <td>
                <asp:Label ID="lblID" runat="server" Text="Login ID"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="txtbxID" runat="server" Text=""></asp:TextBox>
            </td>
        </tr>
        <tr id="credential">
            <td>
                <asp:Label ID="lblPwd" runat="server" Text="Password"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="txtbxPwd" runat="server" TextMode="Password" Text=""></asp:TextBox>
            </td>
        </tr>
        <tr id="submit" valign="bottom">
            <td colspan="2" align="right">
                <asp:Label runat="server" ID="lblErr"></asp:Label>
                <asp:Button runat="server" ID="login_btn" Text="Login" OnClick="login_btn_Click" />
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
