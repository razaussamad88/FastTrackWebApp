<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="test.aspx.cs" Inherits="RaxOnline.Admin.test"
    EnableViewState="true" ViewStateMode="Enabled" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>

<%@ Register Namespace="MyControls" TagPrefix="custom" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style>
        /*chrome css hack*/
        @media screen and (-webkit-min-device-pixel-ratio:0)
        {
            .generic-detailview input[type="text"]
            {
                padding: 0 2px 2px 3px !important;
                height: 12px !important; /* This works only in Safari and Google Chrome */
            }
        }
        .generic-detailview input[type="text"]
        {
            border: medium none;
            border-radius: 0 4px 4px 0;
            color: #5E5E5E;
            font-family: Calibri;
            font-size: small;
            height: 10px;
            padding: 1px 2px 1px 3px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True" DataSourceID="ObjectDataSource1"
        DataTextField="name" DataValueField="gpid" ViewStateMode="Enabled" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged">
    </asp:DropDownList>
    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetProduct"
        TypeName="RaxOnline.Biz.productBO" ViewStateMode="Enabled"></asp:ObjectDataSource>
    <asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="False" CssClass="generic-detailview"
        CellPadding="4" DataSourceID="ODS_GeneralSpec" ForeColor="#333333" GridLines="None"
        Height="50px" Width="400px" DataKeyNames="gpid,_2gnw,_3gnw,announced,status,dimension,weight,type,size,os,display,connectivity,apps,camera,features"
        Font-Names="Calibri" Font-Size="Small">
        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
        <CommandRowStyle BackColor="#458FBC" Font-Bold="True" ForeColor="White" />
        <EditRowStyle BackColor="#B6BDC6" />
        <FieldHeaderStyle BackColor="#E9ECF1" Font-Bold="True" Width="160" />
        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
        <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
        <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
        <Fields>
            <asp:BoundField DataField="gpid" HeaderText="gpid" SortExpression="gpid" />
            <asp:BoundField DataField="_2gnw" HeaderText="_2gnw" SortExpression="_2gnw" />
            <asp:BoundField DataField="_3gnw" HeaderText="_3gnw" SortExpression="_3gnw" />
            <asp:BoundField DataField="announced" HeaderText="announced" SortExpression="announced" />
            <asp:CheckBoxField DataField="status" HeaderText="status" SortExpression="status" />
            <asp:BoundField DataField="dimension" HeaderText="dimension" SortExpression="dimension" />
            <asp:BoundField DataField="weight" HeaderText="weight" SortExpression="weight" />
            <asp:BoundField DataField="type" HeaderText="type" SortExpression="type" />
            <asp:BoundField DataField="size" HeaderText="size" SortExpression="size" />
            <asp:BoundField DataField="os" HeaderText="os" SortExpression="os" />
            <asp:BoundField DataField="display" HeaderText="display" SortExpression="display" />
            <asp:BoundField DataField="connectivity" HeaderText="connectivity" SortExpression="connectivity" />
            <asp:BoundField DataField="apps" HeaderText="apps" SortExpression="apps" />
            <asp:BoundField DataField="camera" HeaderText="camera" SortExpression="camera" />
            <asp:BoundField DataField="features" HeaderText="features" SortExpression="features" />
            <asp:CommandField ShowEditButton="True" />
        </Fields>
    </asp:DetailsView>
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <custom:CustomEditor Width="450px" Height="200px" runat="server" />
    <br />
    <asp:Button ID="btnSubmit" Text="Submit" runat="server" OnClick="btnSubmit_Click" />
    <hr />
    <h1>
        <cc1:Editor ID="Editor1" runat="server" />
        You Entered:</h1>
    <asp:Literal ID="ltlResult" runat="server" />
    <asp:TextBox runat="server" ID="dv_gpid" Text='<%# Eval("gpid") %>'></asp:TextBox>
    <asp:ObjectDataSource ID="ODS_GeneralSpec" runat="server" DataObjectTypeName="RaxOnline.Data.generalspec"
        SelectMethod="GetProductSpecification" TypeName="RaxOnline.Biz.productBO" UpdateMethod="UpdateProductSpecification">
        <SelectParameters>
            <asp:ControlParameter Name="gsid" Type="Int32" ControlID="dv_gpid" PropertyName="Text" />
        </SelectParameters>
    </asp:ObjectDataSource>
    </form>
</body>
</html>
