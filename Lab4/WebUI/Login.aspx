<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WebUI.Login" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>Login – SE Lab 4</title>
    <link href="Content/site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <main class="login">
            <h2>Login (Exercise 2 – 3-Tier)</h2>
            <asp:Label ID="lblMessage" runat="server" CssClass="message error" Visible="false" />
            <div class="form-row"><span class="lbl">Username</span><asp:TextBox ID="txtUsername" runat="server" /></div>
            <div class="form-row"><span class="lbl">Password</span><asp:TextBox ID="txtPassword" runat="server" TextMode="Password" /></div>
            <div class="form-row"><span class="lbl">Database</span>
                <asp:DropDownList ID="ddlDatabase" runat="server">
                    <asp:ListItem Value="lab" Text="LabDB (Exercises)" />
                    <asp:ListItem Value="school" Text="SchoolDB (Homework)" />
                </asp:DropDownList>
            </div>
            <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" />
            <p style="margin-top:24px;color:#005493;font-weight:600">Developed by Nguyễn Tùng Anh</p>
        </main>
    </form>
</body>
</html>
