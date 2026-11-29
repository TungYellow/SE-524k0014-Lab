<%@ Page Title="Departments" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Departments.aspx.cs" Inherits="WebUI.School.Departments" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Departments</h2>
    <p>Data flows Web Form → <code>DepartmentSource</code> → BLL service (validation) → DAL repository (Entity Framework) → SQL Server.</p>

    <asp:ObjectDataSource ID="ods" runat="server" TypeName="WebUI.DataSources.DepartmentSource" DataObjectTypeName="DAL.Department"
        SelectMethod="Select" InsertMethod="Insert" UpdateMethod="Update" DeleteMethod="Delete" ConflictDetection="OverwriteChanges"
        OnInserted="DataSource_Changed" OnUpdated="DataSource_Changed" OnDeleted="DataSource_Changed" />

    <asp:GridView ID="gv" runat="server" DataSourceID="ods" DataKeyNames="DepartmentID" AutoGenerateColumns="false" CssClass="grid"
        AllowPaging="true" PageSize="10">
        <Columns>
            <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
            <asp:BoundField DataField="DepartmentID" HeaderText="DepartmentID" ReadOnly="true" />
                <asp:BoundField DataField="DepartmentName" HeaderText="DepartmentName" />
        </Columns>
        <EmptyDataTemplate>No data.</EmptyDataTemplate>
    </asp:GridView>

    <h3>Add new</h3>
    <asp:DetailsView ID="dvInsert" runat="server" DataSourceID="ods" DefaultMode="Insert" AutoGenerateRows="false" CssClass="grid" Width="480px">
        <Fields>
            <asp:BoundField DataField="DepartmentName" HeaderText="DepartmentName" />
            <asp:CommandField ShowInsertButton="true" ShowCancelButton="false" />
        </Fields>
    </asp:DetailsView>
</asp:Content>
