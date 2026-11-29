<%@ Page Title="Product Management (Exercise 3)" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductWForm.aspx.cs" Inherits="WebUI.ProductWForm" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Product Management (Exercise 3)</h2>
    <p>Data flows Web Form → <code>ProductSource</code> → BLL service (validation) → DAL repository (Entity Framework) → SQL Server.</p>

    <asp:ObjectDataSource ID="ods" runat="server" TypeName="WebUI.DataSources.ProductSource" DataObjectTypeName="DAL.Product"
        SelectMethod="Select" InsertMethod="Insert" UpdateMethod="Update" DeleteMethod="Delete" ConflictDetection="OverwriteChanges"
        OnInserted="DataSource_Changed" OnUpdated="DataSource_Changed" OnDeleted="DataSource_Changed" />

    <asp:GridView ID="gv" runat="server" DataSourceID="ods" DataKeyNames="Id" AutoGenerateColumns="false" CssClass="grid"
        AllowPaging="true" PageSize="10">
        <Columns>
            <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
            <asp:BoundField DataField="Id" HeaderText="Id" ReadOnly="true" />
                <asp:BoundField DataField="Name" HeaderText="Name" />
                <asp:BoundField DataField="Price" HeaderText="Price" />
                <asp:BoundField DataField="Stock" HeaderText="Stock" />
                <asp:BoundField DataField="SupplierId" HeaderText="SupplierId" />
        </Columns>
        <EmptyDataTemplate>No data.</EmptyDataTemplate>
    </asp:GridView>

    <h3>Add new</h3>
    <asp:DetailsView ID="dvInsert" runat="server" DataSourceID="ods" DefaultMode="Insert" AutoGenerateRows="false" CssClass="grid" Width="480px">
        <Fields>
            <asp:BoundField DataField="Name" HeaderText="Name" />
            <asp:BoundField DataField="Price" HeaderText="Price" />
            <asp:BoundField DataField="Stock" HeaderText="Stock" />
            <asp:BoundField DataField="SupplierId" HeaderText="SupplierId" />
            <asp:CommandField ShowInsertButton="true" ShowCancelButton="false" />
        </Fields>
    </asp:DetailsView>
</asp:Content>
