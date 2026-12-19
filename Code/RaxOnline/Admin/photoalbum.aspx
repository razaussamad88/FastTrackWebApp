<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="photoalbum.aspx.cs" Inherits="RaxOnline.Admin.photoalbum"
    ValidateRequest="false" %>

<%@ Import Namespace="RaxOnline.Biz.Method" %>
<%@ Register Src="include/header.ascx" TagName="header" TagPrefix="include" %>
<%@ Register Src="include/footer.ascx" TagName="footer" TagPrefix="include" %>
<%@ Register Src="include/script.ascx" TagName="script" TagPrefix="include" %>
<%@ Register Src="include/lightbox.ascx" TagName="lightbox" TagPrefix="include" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Photo Album - FastTrack</title>
    <include:script ID="Script1" runat="server"></include:script>
    <include:lightbox ID="Script2" runat="server"></include:lightbox>
</head>
<body>
    <include:header runat="server" ID="html_header"></include:header>
    <div class="main-container">
        <h1>
            Photo Album</h1>
        <div class="inner-container">
            <div class="content">
                Page Time:
                <%= DateTime.Now.ToString("T") %>
                <div runat="server" id="err_message_box" class="error-box" visible="false">
                </div>
                <form id="Form1" runat="server">
                <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true">
                </asp:ScriptManager>
                <asp:ListView ID="ListView1" runat="server" DataSourceID="odsPhotoAlbum" InsertItemPosition="FirstItem"
                    DataKeyNames="paid" OnItemCommand="ListView1_ItemCommand">
                    <LayoutTemplate>
                        <table width="100%">
                            <tr>
                                <td>
                                    <table id="itemPlaceholderContainer" name="listviewTable" runat="server" border="1"
                                        width="100%" class="generic-listview">
                                        <tr id="Tr2" runat="server" style="background-color: #64A6E0; color: #000000;">
                                            <th width="8%">
                                            </th>
                                            <th>
                                                Title
                                            </th>
                                            <th width="60%">
                                                Description
                                            </th>
                                            <th>
                                                Cover
                                            </th>
                                            <th>
                                                Date
                                            </th>
                                        </tr>
                                        <tr id="itemPlaceholder" runat="server">
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr class="listviewTable-pager">
                                <td>
                                    <asp:DataPager ID="DataPager1" runat="server" PageSize="5">
                                        <Fields>
                                            <asp:NextPreviousPagerField ButtonType="Button" ShowFirstPageButton="True" ShowNextPageButton="False"
                                                ShowPreviousPageButton="False" />
                                            <asp:NumericPagerField />
                                            <asp:NextPreviousPagerField ButtonType="Button" ShowLastPageButton="True" ShowNextPageButton="False"
                                                ShowPreviousPageButton="False" />
                                        </Fields>
                                    </asp:DataPager>
                                </td>
                            </tr>
                        </table>
                    </LayoutTemplate>
                    <ItemTemplate>
                        <tr style="background-color: #EBF0F4; color: #000000;">
                            <td>
                                <asp:Button ID="DeleteButton" runat="server" CommandName="Delete" Text="Delete" OnClientClick="return confirm('Do you want to Delete it ?')"
                                    CommandArgument='<%# Eval("directory") %>' />
                                <asp:Button ID="EditButton" runat="server" CommandName="Edit" Text="Edit" />
                            </td>
                            <td>
                                <asp:Label ID="nameLabel" runat="server" Text='<%# Eval("name") %>' />
                            </td>
                            <td align="center">
                                <div class="textarea-item">
                                    <%# Eval("description")%></div>
                            </td>
                            <td align="center">
                                <a runat="server" href='<%# "~/Content/photo/" + Eval("directory") + "/cover.jpg" %>'
                                    rel='lightbox[<%# Eval("directory") %>]'>
                                    <img runat="server" src='<%# "~/Content/photo/" + Eval("directory") + "/thumb/cover.jpg" %>'
                                        alt="Cover" /></a>
                            </td>
                            <td>
                                <asp:Label ID="dateLabel" runat="server" Text='<%# PrintMethod.DateOnly((DateTime)Eval("date")) %>' />
                            </td>
                        </tr>
                    </ItemTemplate>
                    <AlternatingItemTemplate>
                        <tr style="background-color: #EAEBED">
                            <td>
                                <asp:Button ID="DeleteButton" runat="server" CommandName="Delete" Text="Delete" OnClientClick="return confirm('Do you want to Delete it ?')"
                                    CommandArgument='<%# Eval("directory") %>' />
                                <asp:Button ID="EditButton" runat="server" CommandName="Edit" Text="Edit" />
                            </td>
                            <td>
                                <asp:Label ID="nameLabel" runat="server" Text='<%# Eval("name") %>' />
                            </td>
                            <td align="center">
                                <div class="textarea-item">
                                    <%# Eval("description")%></div>
                            </td>
                            <td align="center">
                                <a runat="server" href='<%# "~/Content/photo/" + Eval("directory") + "/cover.jpg" %>'
                                    rel='lightbox[<%# Eval("directory") %>]'>
                                    <img runat="server" src='<%# "~/Content/photo/" + Eval("directory") + "/thumb/cover.jpg" %>'
                                        alt="Cover" /></a>
                            </td>
                            <td>
                                <asp:Label ID="dateLabel" runat="server" Text='<%# PrintMethod.DateOnly((DateTime)Eval("date")) %>' />
                            </td>
                        </tr>
                    </AlternatingItemTemplate>
                    <EditItemTemplate>
                        <tr style="background-color: #D0DDE8; color: #FFFFFF;">
                            <td>
                                <asp:Button ID="UpdateButton" runat="server" CommandName="Update" Text="Update" />
                                <asp:Button ID="CancelButton" runat="server" CommandName="Cancel" Text="Cancel" />
                            </td>
                            <td>
                                <asp:TextBox ID="nameTextBox" runat="server" Text='<%# Bind("name") %>' />
                            </td>
                            <td align="center">
                                <asp:TextBox ID="descriptionTextBox" runat="server" TextMode="MultiLine" Text='<%# Bind("description") %>'
                                    Rows="4" Columns="51" CssClass="MyEditor" Style="background-color: #D0DDE8"></asp:TextBox>
                            </td>
                            <td align="center">
                                <a id="A1" runat="server" href='<%# "~/Content/photo/" + Eval("directory") + "/cover.jpg" %>'
                                    rel='lightbox[<%# Eval("directory") %>]'>
                                    <img id="Img1" runat="server" src='<%# "~/Content/photo/" + Eval("directory") + "/thumb/cover.jpg" %>'
                                        alt="Cover" /></a>
                                <br />
                                <asp:FileUpload ID="fileUploadControl" runat="server" size="10" />
                            </td>
                            <td>
                                <asp:TextBox ID="dateTextBox" runat="server" Text='<%# Bind("date") %>' />
                                <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="dateTextBox"
                                    Format="MM/dd/yyyy">
                                </asp:CalendarExtender>
                            </td>
                        </tr>
                    </EditItemTemplate>
                    <InsertItemTemplate>
                        <tr style="background-color: #B7CFE2">
                            <td>
                                <asp:Button ID="InsertButton" runat="server" CommandName="Insert" Text="Insert" />
                                <asp:Button ID="CancelButton" runat="server" CommandName="Cancel" Text="Clear" />
                            </td>
                            <td>
                                <asp:TextBox ID="nameTextBox" runat="server" Text='<%# Bind("name") %>' />
                            </td>
                            <td align="center">
                                <asp:TextBox ID="descriptionTextBox" runat="server" TextMode="MultiLine" Text='<%# Bind("description") %>'
                                    CssClass="MyEditor" Style="background-color: #B7CFE2; width: 99%"></asp:TextBox>
                            </td>
                            <td align="center">
                                <asp:Label ID="coverLabel" runat="server" Text='<%# Bind("directory") %>' CssClass="hidden" />
                                <asp:FileUpload ID="fileUploadControl" runat="server" size="10" />
                            </td>
                            <td>
                                <asp:TextBox ID="dateTextBox" runat="server" Text='<%# Bind("date") %>' />
                                <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="dateTextBox"
                                    Format="MM/dd/yyyy">
                                </asp:CalendarExtender>
                            </td>
                        </tr>
                    </InsertItemTemplate>
                    <EmptyDataTemplate>
                        <table style="background-color: #FFFFFF; border-collapse: collapse; border-color: #999999;
                            border-style: none; border-width: 1px;">
                            <tr>
                                <td>
                                    No data was returned.
                                </td>
                            </tr>
                        </table>
                    </EmptyDataTemplate>
                </asp:ListView>
                <asp:ObjectDataSource ID="odsPhotoAlbum" runat="server" DataObjectTypeName="RaxOnline.Data.photoalbum"
                    DeleteMethod="deletePhotoAlbum" InsertMethod="insertPhotoAlbum" SelectMethod="getPhotoAlbum"
                    TypeName="RaxOnline.Biz.photoalbumBO" UpdateMethod="updatePhotoalbum"></asp:ObjectDataSource>
                </form>
            </div>
            <include:footer runat="server" ID="html_footer"></include:footer>
        </div>
    </div>
</body>
</html>
