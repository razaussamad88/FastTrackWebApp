<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="RaxOnline.Admin._default" %>

<%@ Register Src="include/script.ascx" TagName="script" TagPrefix="include" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Welcome to Admin - FastTrack</title>
    <include:script ID="Script1" runat="server"></include:script>
    <style>
        /*chrome css hack*/
        @media screen and (-webkit-min-device-pixel-ratio:0)
        {
            h1
            {
                margin-top: 0.67em; /* This works only in Safari and Google Chrome */
            }
        }
    </style>
</head>
<body>
    <h1>
        Welcome to Administration Panel</h1>
    <table class="admin-home-menu" cellpadding="4" cellspacing="10">
        <tr>
            <td>
                <a href="newsfeed.aspx">
                    <div id="Newsfeed">
                    </div>
                </a>
            </td>
            <td>
                <a href="photoalbum.aspx">
                    <div id="PhotoAlbum">
                    </div>
                </a>
            </td>
            <td>
                <a href="videoalbum.aspx">
                    <div id="VideoAlbum">
                    </div>
                </a>
            </td>
            <td>
                <a href="photogallery.aspx">
                    <div id="PhotoGallery">
                    </div>
                </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="videogallery.aspx">
                    <div id="VideoGallery">
                    </div>
                </a>
            </td>
            <td>
                <a href="product.aspx">
                    <div id="Product">
                    </div>
                </a>
            </td>
            <td colspan="3">
                <a href="contact.aspx">
                    <div id="Contact">
                    </div>
                </a>
            </td>
        </tr>
    </table>
</body>
</html>
