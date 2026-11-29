<%@ Page Title="Student Enrollments" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Enrollments.aspx.cs" Inherits="WebUI.School.Enrollments" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Student Enrollments (sub-form)</h2>
    <div class="form-row"><span class="lbl">Course</span>
        <asp:DropDownList ID="ddlCourses" runat="server" AutoPostBack="true" DataTextField="CourseName" DataValueField="CourseID" OnSelectedIndexChanged="ddlCourses_SelectedIndexChanged" /></div>
    <div class="form-row"><span class="lbl">Student</span>
        <asp:DropDownList ID="ddlStudents" runat="server" DataTextField="StudentName" DataValueField="StudentID" />
        <asp:Button ID="btnAdd" runat="server" Text="Enroll" OnClick="btnAdd_Click" /></div>
    <div class="form-row"><span class="lbl">Move to</span>
        <asp:DropDownList ID="ddlMoveTo" runat="server" DataTextField="CourseName" DataValueField="CourseID" />
        <span>(choose, then press "Move" on a row)</span></div>
    <asp:GridView ID="gvEnrollments" runat="server" AutoGenerateColumns="false" CssClass="grid" DataKeyNames="StudentID" OnRowCommand="gvEnrollments_RowCommand">
        <Columns>
            <asp:BoundField DataField="StudentID" HeaderText="StudentID" />
            <asp:BoundField DataField="StudentName" HeaderText="Student" />
            <asp:ButtonField CommandName="MoveRow" Text="Move" />
            <asp:ButtonField CommandName="DeleteRow" Text="Delete" />
        </Columns>
        <EmptyDataTemplate>No students enrolled in this course.</EmptyDataTemplate>
    </asp:GridView>
</asp:Content>
