<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="newsfeed.aspx.cs" Inherits="RaxOnline.Admin.newsfeed"
    ValidateRequest="false" %>

<%@ Import Namespace="RaxOnline.Biz.Method" %>
<%@ Register Src="include/header.ascx" TagName="header" TagPrefix="include" %>
<%@ Register Src="include/footer.ascx" TagName="footer" TagPrefix="include" %>
<%@ Register Src="include/script.ascx" TagName="script" TagPrefix="include" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Newsfeed - FastTrack</title>
    <include:script ID="Script1" runat="server"></include:script>
</head>
<body>
    <include:header runat="server" ID="html_header"></include:header>
    <div class="main-container">
        <h1>
            Newsfeed</h1>
        <div class="inner-container">
            <div class="content">
                Page Time:
                <%= DateTime.Now.ToString("T") %>
                <form id="form1" runat="server">
                <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true">
                </asp:ScriptManager>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server" OnLoad="UpdatePanel1_Load" UpdateMode="Always">
                    <ContentTemplate>
                        <asp:ListView ID="ListView1" runat="server" DataSourceID="odsNewsfeed" InsertItemPosition="FirstItem"
                            DataKeyNames="nid,title,body,date">
                            <LayoutTemplate>
                                <table width="100%">
                                    <tr>
                                        <td>
                                            <table id="itemPlaceholderContainer" name="listviewTable" runat="server" border="1"
                                                width="100%" class="generic-listview">
                                                <tr style="background-color: #64A6E0; color: #000000;">
                                                    <th>
                                                    </th>
                                                    <th>
                                                        title
                                                    </th>
                                                    <th width="60%">
                                                        body
                                                    </th>
                                                    <th>
                                                        date
                                                    </th>
                                                </tr>
                                                <tr id="itemPlaceholder" runat="server">
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr class="listviewTable-pager">
                                        <td id="Td2" runat="server">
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
                                        <asp:Button ID="DeleteButton" runat="server" CommandName="Delete" Text="Delete" OnClientClick="return confirm('Do you want to Delete it ?');"
                                            UseSubmitBehavior="true" />
                                        <asp:Button ID="EditButton" runat="server" CommandName="Edit" Text="Edit" />
                                    </td>
                                    <td>
                                        <asp:Label ID="titleLabel" runat="server" Text='<%# Bind("title") %>' />
                                    </td>
                                    <td align="center">
                                        <div class="textarea-item">
                                            <%# Eval("body")%></div>
                                    </td>
                                    <td>
                                        <asp:Label ID="dateLabel" runat="server" Text='<%# PrintMethod.DateOnly((DateTime)Eval("date")) %>' />
                                    </td>
                                </tr>
                            </ItemTemplate>
                            <AlternatingItemTemplate>
                                <tr style="background-color: #EAEBED">
                                    <td>
                                        <asp:Button ID="DeleteButton" runat="server" CommandName="Delete" Text="Delete" OnClientClick="return confirm('Do you want to Delete it ?');"
                                            UseSubmitBehavior="true" />
                                        <asp:Button ID="EditButton" runat="server" CommandName="Edit" Text="Edit" />
                                    </td>
                                    <td>
                                        <asp:Label ID="titleLabel" runat="server" Text='<%# Eval("title") %>' />
                                    </td>
                                    <td align="center">
                                        <div class="textarea-item">
                                            <%# Eval("body")%></div>
                                    </td>
                                    <td>
                                        <asp:Label ID="dateLabel" runat="server" Text='<%# PrintMethod.DateOnly((DateTime)Eval("date")) %>' />
                                    </td>
                                </tr>
                            </AlternatingItemTemplate>
                            <EditItemTemplate>
                                <tr style="background-color: #D0DDE8; color: #FFFFFF;">
                                    <td>
                                        <asp:Button ID="UpdateButton" runat="server" CommandName="Update" Text="Update" UseSubmitBehavior="true" />
                                        <asp:Button ID="CancelButton" runat="server" CommandName="Cancel" Text="Cancel" />
                                    </td>
                                    <td>
                                        <asp:TextBox ID="titleTextBox" runat="server" Text='<%# Bind("title") %>' />
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="bodyTextBox" runat="server" TextMode="MultiLine" Text='<%# Bind("body") %>'
                                            Rows="4" Columns="51" CssClass="MyEditor" Style="background-color: #D0DDE8; width: 99%"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="dateTextBox" runat="server" Text='<%# Bind("date") %>' />
                                        <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="dateTextBox"
                                            Format="dd/MM/yyyy">
                                        </asp:CalendarExtender>
                                    </td>
                                </tr>
                            </EditItemTemplate>
                            <InsertItemTemplate>
                                <tr style="background-color: #B7CFE2">
                                    <td>
                                        <asp:Button ID="InsertButton" runat="server" CommandName="Insert" Text="Insert" UseSubmitBehavior="true" />
                                        <asp:Button ID="CancelButton" runat="server" CommandName="Cancel" Text="Clear" />
                                    </td>
                                    <td>
                                        <asp:TextBox ID="titleTextBox" runat="server" Text='<%# Bind("title") %>' />
                                    </td>
                                    <td align="center">
                                        <asp:TextBox ID="bodyTextBox" runat="server" TextMode="MultiLine" Text='<%# Bind("body") %>'
                                            CssClass="MyEditor" Style="background-color: #B7CFE2; width: 100%"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="dateTextBox" runat="server" Text='<%# Bind("date") %>' />
                                        <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="dateTextBox"
                                            Format="dd-MM-yyyy">
                                        </asp:CalendarExtender>
                                    </td>
                                </tr>
                            </InsertItemTemplate>
                            <EmptyDataTemplate>
                                <table id="Table1" runat="server" style="background-color: #FFFFFF; border-collapse: collapse;
                                    border-color: #999999; border-style: none; border-width: 1px;">
                                    <tr>
                                        <td>
                                            No data was returned.
                                        </td>
                                    </tr>
                                </table>
                            </EmptyDataTemplate>
                        </asp:ListView>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <asp:ObjectDataSource ID="odsNewsfeed" runat="server" DataObjectTypeName="RaxOnline.Data.newsfeed"
                    DeleteMethod="deleteNewsfeed" InsertMethod="insertNewsfeed" SelectMethod="getNewsfeed"
                    TypeName="RaxOnline.Biz.newsfeedBO" UpdateMethod="updateNewsfeed"></asp:ObjectDataSource>
                </form>
            </div>
            <include:footer runat="server" ID="html_footer"></include:footer>
        </div>
    </div>
</body>
</html>
