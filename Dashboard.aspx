<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="DashboardPage" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card">
        <h2>Dashboard</h2>
        <asp:Label ID="lblWelcome" runat="server"></asp:Label>
    </div>

    <asp:Panel ID="pnlAdmin" runat="server" Visible="false" CssClass="card">
        <h2>Overview</h2>
        <div class="stat">Students<b><asp:Label ID="lblStudents" runat="server" /></b></div>
        <div class="stat">Faculty<b><asp:Label ID="lblFaculty" runat="server" /></b></div>
        <div class="stat">Courses<b><asp:Label ID="lblCourses" runat="server" /></b></div>
        <div class="stat">Departments<b><asp:Label ID="lblDepts" runat="server" /></b></div>
        <h3>Recent notices</h3>
        <asp:GridView ID="gvRecentNotices" runat="server" AutoGenerateColumns="true" EmptyDataText="No notices yet." />
    </asp:Panel>

    <asp:Panel ID="pnlFaculty" runat="server" Visible="false" CssClass="card">
        <h2>My courses</h2>
        <asp:GridView ID="gvCourses" runat="server" AutoGenerateColumns="true" EmptyDataText="No courses assigned." />
    </asp:Panel>

    <asp:Panel ID="pnlStudent" runat="server" Visible="false" CssClass="card">
        <h2>My attendance</h2>
        <asp:Label ID="lblNoStudent" runat="server" CssClass="msg error" Visible="false" Text="No student record is linked to this login."></asp:Label>
        <asp:GridView ID="gvMyAtt" runat="server" AutoGenerateColumns="true" EmptyDataText="No attendance recorded." />
        <h2>My results</h2>
        <asp:GridView ID="gvMyRes" runat="server" AutoGenerateColumns="true" EmptyDataText="No results published." />
    </asp:Panel>
</asp:Content>
