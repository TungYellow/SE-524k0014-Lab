<%@ Page Title="Courses" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Courses.aspx.cs" Inherits="WebUI.School.Courses" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Courses</h2>
    <p>Data flows Web Form → <code>CourseSource</code> → BLL service (validation) → DAL repository (Entity Framework) → SQL Server.</p>

    <asp:ObjectDataSource ID="ods" runat="server" TypeName="WebUI.DataSources.CourseSource" DataObjectTypeName="DAL.Course"
        SelectMethod="Select" InsertMethod="Insert" UpdateMethod="Update" DeleteMethod="Delete" ConflictDetection="OverwriteChanges"
        OnInserted="DataSource_Changed" OnUpdated="DataSource_Changed" OnDeleted="DataSource_Changed" />

    <asp:GridView ID="gv" runat="server" DataSourceID="ods" DataKeyNames="CourseID" AutoGenerateColumns="false" CssClass="grid"
        AllowPaging="true" PageSize="10">
        <Columns>
            <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
            <asp:BoundField DataField="CourseID" HeaderText="CourseID" ReadOnly="true" />
                <asp:BoundField DataField="CourseName" HeaderText="CourseName" />
                <asp:BoundField DataField="Credits" HeaderText="Credits" />
                <asp:BoundField DataField="DepartmentID" HeaderText="DepartmentID" />
                <asp:BoundField DataField="InstructorID" HeaderText="InstructorID" />
        </Columns>
        <EmptyDataTemplate>No data.</EmptyDataTemplate>
    </asp:GridView>

    <h3>Add new</h3>
    <asp:DetailsView ID="dvInsert" runat="server" DataSourceID="ods" DefaultMode="Insert" AutoGenerateRows="false" CssClass="grid" Width="480px">
        <Fields>
            <asp:BoundField DataField="CourseName" HeaderText="CourseName" />
            <asp:BoundField DataField="Credits" HeaderText="Credits" />
            <asp:BoundField DataField="DepartmentID" HeaderText="DepartmentID" />
            <asp:BoundField DataField="InstructorID" HeaderText="InstructorID" />
            <asp:CommandField ShowInsertButton="true" ShowCancelButton="false" />
        </Fields>
    </asp:DetailsView>
</asp:Content>
