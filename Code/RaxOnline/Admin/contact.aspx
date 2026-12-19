<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="contact.aspx.cs" Inherits="RaxOnline.Admin.contact" %>

<%@ Register Src="include/header.ascx" TagName="header" TagPrefix="include" %>
<%@ Register Src="include/footer.ascx" TagName="footer" TagPrefix="include" %>
<%@ Register Src="include/script.ascx" TagName="script" TagPrefix="include" %>
<%@ Register Assembly="FlashUpload" Namespace="FlashUpload" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Photo Gallery - FastTrack</title>
    <include:script ID="Script1" runat="server">
    </include:script>
</head>
<body>
    <include:header runat="server" ID="html_header">
    </include:header>
    <div class="main-container">
        <h1>
            Contact</h1>
        <div class="inner-container">
            <div class="content">
                Page Time:
                <%= DateTime.Now.ToString("T") %>
                <form id="form1" runat="server">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
                        <asp:ListView ID="ListView1" runat="server" DataSourceID="odsContact" DataKeyNames="uid,name,email,body">
                            <LayoutTemplate>
                                <table width="100%">
                                    <tr>
                                        <td>
                                            <table id="itemPlaceholderContainer" name="listviewTable" runat="server" border="1"
                                                width="100%" class="generic-listview">
                                                <tr id="Tr1" runat="server" style="background-color: #64A6E0; color: #000000;">
                                                    <th width="50px">
                                                    </th>
                                                    <th width="150px">
                                                        Caption
                                                    </th>
                                                    <th>
                                                        Description
                                                    </th>
                                                    <th width="100px">
                                                        Email
                                                    </th>
                                                </tr>
                                                <tr id="itemPlaceholder" runat="server">
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr id="Tr2" runat="server" class="listviewTable-pager">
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
                                        <asp:Button ID="DeleteButton" runat="server" CommandName="Delete" Text="Delete" OnClientClick="return confirm('Do you want to Delete it ?')" />
                                    </td>
                                    <td>
                                        <asp:Label ID="captionLabel" runat="server" Text='<%# Eval("name") %>' />
                                    </td>
                                    <td align="center">
                                        <div class="textarea-item">
                                            <%# Eval("body")%></div>
                                    </td>
                                    <td align="center">
                                        <a id="A1" href='<%# "mailto:" + Eval("email") %>' runat="server" target="_blank">Send
                                            Email</a>
                                    </td>
                                </tr>
                            </ItemTemplate>
                            <AlternatingItemTemplate>
                                <tr style="background-color: #EAEBED">
                                    <td>
                                        <asp:Button ID="DeleteButton" runat="server" CommandName="Delete" Text="Delete" OnClientClick="return confirm('Do you want to Delete it ?')" />
                                    </td>
                                    <td>
                                        <asp:Label ID="captionLabel" runat="server" Text='<%# Eval("name") %>' />
                                    </td>
                                    <td align="center">
                                        <div class="textarea-item">
                                            <%# Eval("body")%></div>
                                    </td>
                                    <td align="center">
                                        <a id="A1" href='<%# "mailto:" + Eval("email") %>' runat="server" target="_blank">Send
                                            Email</a>
                                    </td>
                                </tr>
                            </AlternatingItemTemplate>
                            <EmptyDataTemplate>
                                <table width="100%" class="generic-listview" border="1">
                                    <tr style="background-color: #64A6E0; color: #000000;">
                                        <th width="6%">
                                        </th>
                                        <th>
                                            Name
                                        </th>
                                        <th width="55%">
                                            Message
                                        </th>
                                        <th>
                                            Email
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
                    </ContentTemplate>
                </asp:UpdatePanel>
                <asp:ObjectDataSource ID="odsContact" runat="server" DataObjectTypeName="RaxOnline.Data.contactus"
                    DeleteMethod="deleteNewsfeed" SelectMethod="getNewsfeed" TypeName="RaxOnline.Biz.contactBO">
                </asp:ObjectDataSource>
                </form>
            </div>
            <include:footer runat="server" ID="html_footer">
            </include:footer>
        </div>
    </div>
</body>
</html>