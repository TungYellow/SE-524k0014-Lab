<%@ Page Title="Customer Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CustomerWForm.aspx.cs" Inherits="WebUI.CustomerWForm" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Customer Management (Exercise 1)</h2>
    <div class="form-row"><asp:Label ID="lblId" runat="server" Text="ID:" CssClass="lbl" /><asp:TextBox ID="txtId" runat="server" /></div>
    <div class="form-row"><asp:Label ID="lblName" runat="server" Text="Name:" CssClass="lbl" /><asp:TextBox ID="txtName" runat="server" /></div>
    <div class="form-row"><asp:Label ID="lblEmail" runat="server" Text="Email:" CssClass="lbl" /><asp:TextBox ID="txtEmail" runat="server" TextMode="Email" /></div>
    <div class="form-row">
        <asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="btnAdd_Click" />
        <asp:Button ID="btnGet" runat="server" Text="Get" OnClick="btnGet_Click" />
        <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
        <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" OnClientClick="return confirm('Delete this customer?');" />
    </div>
    <asp:GridView ID="gvCustomers" runat="server" AutoGenerateColumns="true" CssClass="grid"
        AutoGenerateSelectButton="true" DataKeyNames="Id" OnSelectedIndexChanged="gvCustomers_SelectedIndexChanged" />
</asp:Content>
