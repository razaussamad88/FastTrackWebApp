<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="photogallery.aspx.cs" Inherits="RaxOnline.Admin.photogallery"
    ValidateRequest="false" %>

<%@ Register Src="include/header.ascx" TagName="header" TagPrefix="include" %>
<%@ Register Src="include/footer.ascx" TagName="footer" TagPrefix="include" %>
<%@ Register Src="include/script.ascx" TagName="script" TagPrefix="include" %>
<%@ Register Src="include/lightbox.ascx" TagName="lightbox" TagPrefix="include" %>
<%@ Register Assembly="FlashUpload" Namespace="FlashUpload" TagPrefix="cc1" %>
<%@ Import Namespace="RaxOnline.Biz.Method" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Photo Gallery - FastTrack</title>
    <include:script ID="Script1" runat="server"></include:script>
    <include:lightbox ID="Script2" runat="server"></include:lightbox>
</head>
<body>
    <include:header runat="server" ID="html_header"></include:header>
    <div class="main-container">
        <h1>
            Photo Gallery</h1>
        <div class="inner-container">
            <div class="content">
                Page Time:
                <%= DateTime.Now.ToString("T") %>
                <form id="form1" runat="server">
                <asp:ScriptManager runat="server" EnablePartialRendering="true">
                </asp:ScriptManager>
                <div class="select-album-container">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <label>
                                Album Name :</label><asp:DropDownList ID="ddlAlbumName" runat="server" DataSourceID="odsPhotoAlbum"
                                    DataTextField="name" DataValueField="paid" OnSelectedIndexChanged="ddlAlbumName_SelectedIndexChanged"
                                    AppendDataBoundItems="true" AutoPostBack="true" CausesValidation="true" ViewStateMode="Enabled"
                                    CssClass="dropdown">
                                    <asp:ListItem Selected="True" Value="-1">&lt;Select Album&gt;</asp:ListItem>
                                    <asp:ListItem Value="0">&lt;Create New Album&gt;</asp:ListItem>
                                </asp:DropDownList>
                            <asp:TextBox ID="txtbxAlbumName" runat="server" Visible="False"></asp:TextBox>
                            <asp:Button ID="btnCreateAlbum" runat="server" OnClick="btnCreateAlbum_Click" Text="Create"
                                Visible="false" />
                            <a runat="server" id="hlinkAddMore" class="add-more" href="#?" onclick="javascript:Toggle_AddMorePhotos(this)"
                                visible="false">Add More Photos</a>
                            <asp:ObjectDataSource ID="odsPhotoAlbum" runat="server" DataObjectTypeName="RaxOnline.Data.photoalbum"
                                DeleteMethod="deletePhotoAlbum" InsertMethod="insertNewsfeed" SelectMethod="getPhotoAlbum"
                                TypeName="RaxOnline.Biz.photoalbumBO" UpdateMethod="updatePhotoalbum"></asp:ObjectDataSource>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlAlbumName" EventName="SelectedIndexChanged" />
                            <asp:AsyncPostBackTrigger ControlID="btnCreateAlbum" EventName="Click" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
                <div id="multifile-upload" class="multifile-upload" style="display: none">
                    <cc1:FlashUpload runat="server" UploadPage="Upload.axd">
                    </cc1:FlashUpload>
                </div>
                <asp:UpdatePanel ID="UP_PhotoGallery" runat="server" OnLoad="UpdatePanel2_Load" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:ListView ID="ListView1" runat="server" DataSourceID="ldsPhotoGallery" OnItemUpdating="ListView1_ItemUpdating"
                            DataKeyNames="pid" OnItemDeleting="ListView1_ItemDeleting">
                            <LayoutTemplate>
                                <table width="100%">
                                    <tr>
                                        <td>
                                            <table id="itemPlaceholderContainer" name="listviewTable" runat="server" border="1"
                                                width="100%" class="generic-listview">
                                                <tr style="background-color: #64A6E0; color: #000000;">
                                                    <th width="60">
                                                    </th>
                                                    <th width="150">
                                                        Caption
                                                    </th>
                                                    <th>
                                                        Description
                                                    </th>
                                                    <th width="120">
                                                        Photo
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
                                        <asp:Button ID="DeleteButton" runat="server" CommandName="Delete" Text="Delete" />
                                        <asp:Button ID="EditButton" runat="server" CommandName="Edit" Text="Edit" />
                                    </td>
                                    <td>
                                        <asp:Label ID="captionLabel" runat="server" Text='<%# Eval("caption") %>' />
                                    </td>
                                    <td align="center">
                                        <div class="textarea-item">
                                            <%# Eval("description")%></div>
                                    </td>
                                    <td align="center">
                                        <img id="Img1" runat="server" src='<%# "~/Content/photo/" + Eval("photoalbum.directory") + "/thumb/" + Eval("photo") %>'
                                            alt="Photo" />
                                    </td>
                                </tr>
                            </ItemTemplate>
                            <AlternatingItemTemplate>
                                <tr style="background-color: #EAEBED">
                                    <td>
                                        <asp:Button ID="DeleteButton" runat="server" CommandName="Delete" Text="Delete" />
                                        <asp:Button ID="EditButton" runat="server" CommandName="Edit" Text="Edit" />
                                    </td>
                                    <td>
                                        <asp:Label ID="captionLabel" runat="server" Text='<%# Eval("caption") %>' />
                                    </td>
                                    <td align="center">
                                        <div class="textarea-item">
                                            <%# Eval("description")%></div>
                                    </td>
                                    <td align="center">
                                        <img id="Img1" runat="server" src='<%# "~/Content/photo/" + Eval("photoalbum.directory") + "/thumb/" + Eval("photo") %>'
                                            alt="Photo" />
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
                                        <asp:TextBox ID="captionTextBox" runat="server" Text='<%# Bind("caption") %>' />
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="descriptionTextBox" runat="server" TextMode="MultiLine" Text='<%# Bind("description") %>'
                                            Rows="4" Columns="51" CssClass="MyEditor" Style="background-color: #D0DDE8; width: 99%"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <img id="Img1" runat="server" src='<%# "~/Content/photo/" + Eval("photoalbum.directory") + "/thumb/" + Eval("photo") %>'
                                            alt="Photo" />
                                        <asp:FileUpload ID="fileUploadControl" runat="server" size="10" />
                                    </td>
                                </tr>
                            </EditItemTemplate>
                            <%-- No InsertItemTemplate required because Insertion in database perform by FLEX --%>
                            <EmptyDataTemplate>
                                <table width="100%" class="generic-listview" border="1">
                                    <tr style="background-color: #64A6E0; color: #000000;">
                                        <th width="6%">
                                        </th>
                                        <th>
                                            Caption
                                        </th>
                                        <th width="55%">
                                            Description
                                        </th>
                                        <th>
                                            Photo
                                        </th>
                                    </tr>
                                    <tr>
                                        <td colspan="4">
                                            <blockquote>
                                                No record found.</blockquote>
                                        </td>
                                    </tr>
                                </table>
                            </EmptyDataTemplate>
                        </asp:ListView>
                        <asp:LinqDataSource ID="ldsPhotoGallery" runat="server" ContextTypeName="RaxOnline.Data.RaxOnlineDBDataContext"
                            EnableDelete="True" EnableInsert="True" EnableUpdate="True" EntityTypeName=""
                            TableName="photogalleries" Where="paid == @paid" OrderBy="pid">
                            <WhereParameters>
                                <asp:ControlParameter ControlID="ddlAlbumName" Name="paid" PropertyName="SelectedValue"
                                    Type="Int32" />
                            </WhereParameters>
                        </asp:LinqDataSource>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="ddlAlbumName" EventName="SelectedIndexChanged" />
                    </Triggers>
                </asp:UpdatePanel>
                </form>
            </div>
            <include:footer runat="server" ID="html_footer"></include:footer>
        </div>
    </div>
</body>
</html>
