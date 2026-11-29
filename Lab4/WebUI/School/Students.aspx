<%@ Page Title="Students" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Students.aspx.cs" Inherits="WebUI.School.Students" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Students</h2>
    <p>Data flows Web Form → <code>StudentSource</code> → BLL service (validation) → DAL repository (Entity Framework) → SQL Server.</p>

    <asp:ObjectDataSource ID="ods" runat="server" TypeName="WebUI.DataSources.StudentSource" DataObjectTypeName="DAL.Student"
        SelectMethod="Select" InsertMethod="Insert" UpdateMethod="Update" DeleteMethod="Delete" ConflictDetection="OverwriteChanges"
        OnInserted="DataSource_Changed" OnUpdated="DataSource_Changed" OnDeleted="DataSource_Changed" />

    <asp:GridView ID="gv" runat="server" DataSourceID="ods" DataKeyNames="StudentID" AutoGenerateColumns="false" CssClass="grid"
        AllowPaging="true" PageSize="10">
        <Columns>
            <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
            <asp:BoundField DataField="StudentID" HeaderText="StudentID" ReadOnly="true" />
                <asp:BoundField DataField="StudentName" HeaderText="StudentName" />
                <asp:BoundField DataField="DateOfBirth" HeaderText="DateOfBirth" DataFormatString="{0:yyyy-MM-dd}" ApplyFormatInEditMode="true" />
                <asp:BoundField DataField="City" HeaderText="City" />
                <asp:BoundField DataField="Age" HeaderText="Age" />
                <asp:BoundField DataField="YearOfEnroll" HeaderText="YearOfEnroll" />
                <asp:BoundField DataField="Major" HeaderText="Major" />
                <asp:BoundField DataField="GPA" HeaderText="GPA" />
        </Columns>
        <EmptyDataTemplate>No data.</EmptyDataTemplate>
    </asp:GridView>

    <h3>Add new</h3>
    <asp:DetailsView ID="dvInsert" runat="server" DataSourceID="ods" DefaultMode="Insert" AutoGenerateRows="false" CssClass="grid" Width="480px">
        <Fields>
            <asp:BoundField DataField="StudentName" HeaderText="StudentName" />
            <asp:BoundField DataField="DateOfBirth" HeaderText="DateOfBirth" DataFormatString="{0:yyyy-MM-dd}" ApplyFormatInEditMode="true" />
            <asp:BoundField DataField="City" HeaderText="City" />
            <asp:BoundField DataField="Age" HeaderText="Age" />
            <asp:BoundField DataField="YearOfEnroll" HeaderText="YearOfEnroll" />
            <asp:BoundField DataField="Major" HeaderText="Major" />
            <asp:BoundField DataField="GPA" HeaderText="GPA" />
            <asp:CommandField ShowInsertButton="true" ShowCancelButton="false" />
        </Fields>
    </asp:DetailsView>
</asp:Content>
