<%@ Page Title="Main" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebUI._Default" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Main form (Exercise 3)</h2>
    <p>Logged in successfully. Use the menu or the shortcuts below.</p>
    <div class="cards">
        <a href="CustomerWForm.aspx">Customers</a><a href="ProductWForm.aspx">Products</a><a href="SupplierWForm.aspx">Suppliers</a>
    </div>
    <h3>Homework – School Management System (3-Tier + Web Forms)</h3>
    <div class="cards">
        <a href="School/Students.aspx">Students</a><a href="School/Courses.aspx">Courses</a><a href="School/Instructors.aspx">Instructors</a>
        <a href="School/Departments.aspx">Departments</a><a href="School/Enrollments.aspx">Student Enrollments</a>
    </div>
</asp:Content>
