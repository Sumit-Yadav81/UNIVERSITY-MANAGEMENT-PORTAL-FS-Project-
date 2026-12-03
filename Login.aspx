<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="LoginPage" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card narrow">
        <h2>Sign in</h2>
        <label>Username</label>
        <asp:TextBox ID="txtUser" runat="server" CssClass="input"></asp:TextBox>
        <asp:RequiredFieldValidator ID="rfvUser" runat="server" ControlToValidate="txtUser"
            ErrorMessage="Username is required." Display="Dynamic" CssClass="msg error" />

        <label>Password</label>
        <asp:TextBox ID="txtPass" runat="server" TextMode="Password" CssClass="input"></asp:TextBox>
        <asp:RequiredFieldValidator ID="rfvPass" runat="server" ControlToValidate="txtPass"
            ErrorMessage="Password is required." Display="Dynamic" CssClass="msg error" />

        <label>Role</label>
        <asp:DropDownList ID="ddlRole" runat="server" CssClass="input">
            <asp:ListItem>Admin</asp:ListItem>
            <asp:ListItem>Faculty</asp:ListItem>
            <asp:ListItem>Student</asp:ListItem>
        </asp:DropDownList>

        <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn" OnClick="btnLogin_Click" />
        <asp:Label ID="lblMsg" runat="server" CssClass="msg error"></asp:Label>

        <p class="hint">Demo accounts: admin / admin123 (Admin) &middot; faculty1 / faculty123 (Faculty) &middot; student76 / student123 (Student, roll 76 to 84)</p>
    </div>
</asp:Content>
