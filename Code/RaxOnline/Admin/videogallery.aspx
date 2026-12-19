<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="videogallery.aspx.cs" Inherits="RaxOnline.Admin.videogallery"
    ValidateRequest="false" %>

<%@ Register Src="include/header.ascx" TagName="header" TagPrefix="include" %>
<%@ Register Src="include/footer.ascx" TagName="footer" TagPrefix="include" %>
<%@ Register Src="include/script.ascx" TagName="script" TagPrefix="include" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="FUA" Namespace="Subgurim.Controles" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Video Gallery - FastTrack</title>
    <include:script ID="Script1" runat="server">
    </include:script>
    <script src="../JS/jwplayer/jwplayer.js" type="text/javascript"></script>
    <script type="text/javascript">
        function loadvideo(vidname) {
            alert(vidname);
            jwplayer("container").setup({ flashplayer: "../JS/jwplayer/player.swf", file: vidname, height: 270, width: 480 });
        }
    </script>
</head>
<body>
    <include:header runat="server" ID="html_header">
    </include:header>
    <div class="main-container">
        <h1>
            Video Gallery</h1>
        <div class="inner-container">
            <div class="content">
                Page Time:
                <%= DateTime.Now.ToString("T") %>
                <div runat="server" id="err_message_box" class="error-box" visible="false">
                </div>
                <form runat="server" id="form1">
                <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true">
                </asp:ScriptManager>
                <div class="select-album-container">
                    <asp:UpdatePanel ID="UP_VideoAlbum" runat="server" OnLoad="UP_VideoAlbum_Load" UpdateMode="Conditional">
                        <ContentTemplate>
                            <label>
                                Album Name :</label>
                            <asp:DropDownList ID="ddlAlbumName" runat="server" AutoPostBack="True" DataSourceID="odsVideoAlbum"
                                DataTextField="name" DataValueField="vaid" OnSelectedIndexChanged="ddlAlbumName_SelectedIndexChanged"
                                AppendDataBoundItems="True" CausesValidation="True" ViewStateMode="Enabled" CssClass="dropdown">
                                <asp:ListItem Selected="True" Value="-1">&lt;Select Album&gt;</asp:ListItem>
                                <asp:ListItem Value="0">&lt;Create New Album&gt;</asp:ListItem>
                            </asp:DropDownList>
                            <asp:TextBox ID="txtbxAlbumName" runat="server" Visible="False"></asp:TextBox>
                            <asp:Button ID="btnCreateAlbum" runat="server" OnClick="btnCreateAlbum_Click" Text="Create"
                                Visible="false" />
                            <a runat="server" id="hlinkAddMore" class="add-more" href="#?" onclick="javascript:Toggle_AddMorePhotos(this)"
                                visible="false">Add More Photos</a>
                            <asp:ObjectDataSource ID="odsVideoAlbum" runat="server" DataObjectTypeName="RaxOnline.Data.videoalbum"
                                DeleteMethod="deleteVideoAlbum" InsertMethod="insertVideoAlbum" SelectMethod="getVideoAlbum"
                                TypeName="RaxOnline.Biz.videoalbumBO" UpdateMethod="updateVideoalbum"></asp:ObjectDataSource>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnCreateAlbum" EventName="Click" />
                            <asp:AsyncPostBackTrigger ControlID="ddlAlbumName" EventName="SelectedIndexChanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
                <asp:UpdatePanel ID="UP_VideoGallery" runat="server" UpdateMode="Conditional" OnLoad="UP_VideoGallery_Load">
                    <ContentTemplate>
                        <asp:ListView ID="ListView1" runat="server" DataSourceID="ldsVideoGallery" DataKeyNames="vid,vaid,description,video,caption,videoalbum"
                            InsertItemPosition="FirstItem" OnItemCommand="ListView1_ItemCommand" 
                            oniteminserting="lv_ItemInserting">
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
                                                        Video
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
                                            <%# Eval("description")%>
                                        </div>
                                    </td>
                                    <td align="center">
                                        <asp:ImageButton ID="ImageButton1" runat="server" CommandArgument='<%# Eval("videoalbum.directory") + ";" + Eval("video") %>'
                                            CommandName="PlayVideo" ImageUrl="~/Content/video/thumb/cover.png" />
                                    </td>
                                </tr>
                                <tr style="background-color: #EAEAEA">
                                    <td colspan="4" align="center">
                                        <div id="container">
                                            Loading the player ...</div>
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
                                            <%# Eval("description")%>
                                        </div>
                                    </td>
                                    <td align="center">
                                        <asp:ImageButton ID="ImageButton1" runat="server" CommandArgument='<%# Eval("videoalbum.directory") + ";" + Eval("video") %>'
                                            CommandName="PlayVideo" ImageUrl="~/Content/video/thumb/cover.png" />
                                    </td>
                                </tr>
                                <tr style="background-color: #EAEAEA">
                                    <td colspan="4" align="center">
                                        <div id="container">
                                            Loading the player ...</div>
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
                                            CssClass="MyEditor" Style="background-color: #D0DDE8; width: 100%"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <img id="Img3" runat="server" src='<%# "~/Content/video/thumb/cover.png" %>' alt="Photo" />
                                    </td>
                                </tr>
                            </EditItemTemplate>
                            <InsertItemTemplate>
                                <tr style="background-color: #D0DDE8; color: #FFFFFF;">
                                    <td>
                                        <asp:Button ID="InsertButton" runat="server" CommandName="Insert" Text="Insert" />
                                        <asp:Button ID="CancelButton" runat="server" CommandName="Cancel" Text="Clear" />
                                    </td>
                                    <td>
                                        <asp:TextBox ID="captionTextBox" runat="server" Text='<%# Bind("caption") %>' />
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="descriptionTextBox" runat="server" TextMode="MultiLine" Text='<%# Bind("description") %>'
                                            CssClass="MyEditor" Style="background-color: #D0DDE8; width: 100%"></asp:TextBox>
                                    </td>
                                    <td align="center">
                                        <asp:Label ID="uploadvideo" runat="server" Text='<%# Bind("video") %>' CssClass="hidden" />
                                        <cc1:FileUploaderAJAX ID="fileUploadControl" runat="server" CssClass="FileUploaderAJAX" />
                                        <label id="abc123" runat="server" style="display: none">
                                            File is being uploading . . . .</label>
                                    </td>
                                </tr>
                            </InsertItemTemplate>
                        </asp:ListView>
                        <asp:LinqDataSource ID="ldsVideoGallery" runat="server" ContextTypeName="RaxOnline.Data.RaxOnlineDBDataContext"
                            EnableDelete="True" EnableInsert="True" EnableUpdate="True" EntityTypeName=""
                            TableName="videogalleries" Where="vaid == @vaid" OrderBy="vid">
                            <WhereParameters>
                                <asp:ControlParameter ControlID="ddlAlbumName" Name="vaid" PropertyName="SelectedValue"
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
            <include:footer runat="server" ID="html_footer">
            </include:footer>
        </div>
    </div>
</body>
</html>
