<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="product.aspx.cs" Inherits="RaxOnline.Admin.product"
    ValidateRequest="false" %>

<%@ Register Src="include/header.ascx" TagName="header" TagPrefix="include" %>
<%@ Register Src="include/footer.ascx" TagName="footer" TagPrefix="include" %>
<%@ Register Src="include/script.ascx" TagName="script" TagPrefix="include" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Product - FastTrack</title>
    <include:script ID="Script1" runat="server"></include:script>
</head>
<body>
    <include:header runat="server" ID="html_header"></include:header>
    <div class="main-container">
        <h1>
            Product</h1>
        <div class="inner-container">
            <div class="content">
                Page Time:
                <%= DateTime.Now.ToString("T") %>
                <div runat="server" id="err_message_box" class="error-box" visible="false">
                </div>
                <form runat="server">
                <asp:ScriptManager ID="SM_Ajax" runat="server" EnablePartialRendering="true">
                </asp:ScriptManager>
                <asp:ListView ID="LV_Product" runat="server" DataSourceID="ODS_Product" OnItemCommand="LV_Product_ItemCommand"
                    InsertItemPosition="FirstItem" DataKeyNames="tid,name,productNum,photo,gpid">
                    <LayoutTemplate>
                        <table width="100%">
                            <tr>
                                <td>
                                    <table name="listviewTable" border="1" width="100%" class="generic-listview">
                                        <tr style="background-color: #64A6E0; color: #000000;">
                                            <th width="60">
                                            </th>
                                            <th width="150">
                                                Product Name
                                            </th>
                                            <th>
                                                Product Number
                                            </th>
                                            <th colspan="2">
                                                Product Image
                                            </th>
                                        </tr>
                                        <tr id="itemPlaceholder" runat="server">
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr class="listviewTable-pager">
                                <td>
                                    <asp:DataPager runat="server" PageSize="5">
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
                                <asp:Button ID="EditButton" runat="server" CommandName="Edit" Text="Edit" />
                            </td>
                            <td>
                                <asp:Label ID="nameTextBox" runat="server" Text='<%# Eval("name") %>' />
                            </td>
                            <td>
                                <asp:Label ID="TextBox2" runat="server" Text='<%# Eval("productNum") %>' />
                            </td>
                            <td width="150">
                                <img id="Img1" runat="server" src='<%# "~/Content/product/thumb/" + Eval("photo") %>'
                                    alt="Cover" />
                            </td>
                            <td align="center" width="150">
                                <asp:LinkButton ID="LinkButton1" runat="server" CommandArgument='<%# Eval("gpid") %>'
                                    CommandName="ViewSpec">Show Specification</asp:LinkButton>
                            </td>
                        </tr>
                        <tr id="generalspec_row" align="center" runat="server" visible="false">
                            <td colspan="5" style="padding: 20px 0">
                                <asp:DetailsView ID="DV_GeneralSpec" runat="server" AutoGenerateRows="False" CssClass="generic-detailview"
                                    CellPadding="4" GridLines="None" Height="50px" Width="400px" DataKeyNames="gpid,_2gnw,_3gnw,announced,status,dimension,weight,type,size,os,display,connectivity,apps,camera,features"
                                    OnModeChanging="DV_GeneralSpec_ModeChange" OnItemUpdating="DV_GeneralSpec_ItemUpdating"
                                    DataSourceID="ODS_GeneralSpec">
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <CommandRowStyle BackColor="#458FBC" Font-Bold="True" ForeColor="White" />
                                    <EditRowStyle BackColor="#B6BDC6" />
                                    <FieldHeaderStyle BackColor="#E9ECF1" Font-Bold="True" Width="160" />
                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                    <Fields>
                                        <asp:BoundField DataField="_2gnw" HeaderText="2G Network" SortExpression="_2gnw" />
                                        <asp:BoundField DataField="_3gnw" HeaderText="3G Network" SortExpression="_3gnw" />
                                        <asp:BoundField DataField="announced" HeaderText="Announced" SortExpression="announced" />
                                        <asp:BoundField DataField="apps" HeaderText="Application" SortExpression="apps" />
                                        <asp:BoundField DataField="camera" HeaderText="Camera" SortExpression="camera" />
                                        <asp:BoundField DataField="connectivity" HeaderText="Connectivity" SortExpression="connectivity" />
                                        <asp:BoundField DataField="dimension" HeaderText="Dimension" SortExpression="dimension" />
                                        <asp:BoundField DataField="display" HeaderText="Display" SortExpression="display" />
                                        <asp:BoundField DataField="features" HeaderText="Features" SortExpression="features" />
                                        <asp:BoundField DataField="os" HeaderText="Operating System" SortExpression="os" />
                                        <asp:BoundField DataField="size" HeaderText="Size" SortExpression="size" />
                                        <asp:CheckBoxField DataField="status" HeaderText="Status" SortExpression="status" />
                                        <asp:BoundField DataField="type" HeaderText="Type" SortExpression="type" />
                                        <asp:BoundField DataField="weight" HeaderText="Weight" SortExpression="weight" />
                                        <asp:TemplateField ShowHeader="False">
                                            <EditItemTemplate>
                                                <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="True" CommandName="Update"
                                                    Text="Update"></asp:LinkButton>
                                                &nbsp;<asp:LinkButton ID="LinkButton2" runat="server" CausesValidation="False" CommandName="Cancel"
                                                    Text="Cancel"></asp:LinkButton>
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="False" CommandName="Edit"
                                                    Text="Edit"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Fields>
                                </asp:DetailsView>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <tr style="background-color: #D0DDE8; color: #FFFFFF;">
                            <td>
                                <asp:Button ID="UpdateButton" runat="server" CommandName="Update" Text="Update" />
                                <asp:Button ID="CancelButton" runat="server" CommandName="Cancel" Text="Cancel" />
                            </td>
                            <td>
                                <asp:TextBox ID="nameTextBox" runat="server" Text='<%# Bind("name") %>' />
                            </td>
                            <td>
                                <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("productNum") %>' />
                            </td>
                            <td>
                                <img id="Img2" runat="server" src='<%# "~/Content/product/thumb/" + Eval("photo") %>'
                                    alt="Cover" />
                                <br />
                                <asp:FileUpload ID="fileUploadControl" runat="server" size="10" />
                            </td>
                            <td align="center">
                                <asp:LinkButton ID="LinkButton1" runat="server" CommandArgument='<%# Eval("gpid") %>'
                                    CommandName="ViewSpec">Show Specification</asp:LinkButton>
                            </td>
                        </tr>
                        <tr id="generalspec_row" align="center" runat="server" visible="false">
                            <td colspan="5" style="padding: 20px 0">
                                <asp:DetailsView ID="DV_GeneralSpec" runat="server" AutoGenerateRows="False" CssClass="generic-detailview"
                                    CellPadding="4" GridLines="None" Height="50px" Width="400px" DataKeyNames="gpid,_2gnw,_3gnw,announced,status,dimension,weight,type,size,os,display,connectivity,apps,camera,features"
                                    OnModeChanging="DV_GeneralSpec_ModeChange" OnItemUpdating="DV_GeneralSpec_ItemUpdating"
                                    DataSourceID="ODS_GeneralSpec" DefaultMode="Edit">
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <CommandRowStyle BackColor="#458FBC" Font-Bold="True" ForeColor="White" />
                                    <EditRowStyle BackColor="#B6BDC6" />
                                    <FieldHeaderStyle BackColor="#E9ECF1" Font-Bold="True" Width="160" />
                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                    <Fields>
                                        <asp:TemplateField HeaderText="2G Network" SortExpression="_2gnw">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="_2gnw" runat="server" Text='<%# Bind("_2gnw") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="#G Network" SortExpression="_3gnw">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="_3gnw" runat="server" Text='<%# Bind("_3gnw") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Announced" SortExpression="announced">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="announced" runat="server" Text='<%# Bind("announced") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Application" SortExpression="apps">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="apps" runat="server" Text='<%# Bind("apps") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Camera" SortExpression="camera">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="camera" runat="server" Text='<%# Bind("camera") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Connectivity" SortExpression="connectivity">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="connectivity" runat="server" Text='<%# Bind("connectivity") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Dimension" SortExpression="dimension">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="dimension" runat="server" Text='<%# Bind("dimension") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Display" SortExpression="display">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="display" runat="server" Text='<%# Bind("display") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Features" SortExpression="features">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="features" runat="server" Text='<%# Bind("features") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Operating System" SortExpression="os">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="os" runat="server" Text='<%# Bind("os") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Size" SortExpression="size">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="size" runat="server" Text='<%# Bind("size") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:CheckBoxField DataField="status" HeaderText="Status" SortExpression="status" />
                                        <asp:TemplateField HeaderText="Type" SortExpression="type">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="type" runat="server" Text='<%# Bind("type") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Weight" SortExpression="weight">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="weight" runat="server" Text='<%# Bind("weight") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                    </Fields>
                                </asp:DetailsView>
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
                                <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("name") %>' />
                            </td>
                            <td>
                                <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("productNum") %>' />
                            </td>
                            <td colspan="2">
                                <asp:Label ID="coverLabel" runat="server" Text='<%# Bind("photo") %>' CssClass="hidden" />
                                <asp:FileUpload ID="fileUploadControl" runat="server" size="10" />
                            </td>
                        </tr>
                    </InsertItemTemplate>
                </asp:ListView>
                <asp:ObjectDataSource ID="ODS_Product" runat="server" DataObjectTypeName="RaxOnline.Data.product"
                    InsertMethod="InsertProduct" SelectMethod="GetProduct" TypeName="RaxOnline.Biz.productBO"
                    DeleteMethod="DeleteProduct" UpdateMethod="UpdateProduct"></asp:ObjectDataSource>
                <asp:ObjectDataSource ID="ODS_GeneralSpec" runat="server" DataObjectTypeName="RaxOnline.Data.generalspec"
                    SelectMethod="GetProductSpecification" TypeName="RaxOnline.Biz.productBO" UpdateMethod="UpdateProductSpecification">
                    <SelectParameters>
                        <asp:Parameter Name="gsid" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                </form>
            </div>
            <include:footer runat="server" ID="html_footer"></include:footer>
        </div>
    </div>
</body>
</html>
