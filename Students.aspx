<%@ Page Title="Students" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Students.aspx.cs" Inherits="StudentsPage" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card">
        <h2>Add student</h2>
        <div class="row">
            <asp:TextBox ID="txtName" runat="server" CssClass="input" placeholder="Full name" Width="200px"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName" ErrorMessage="Name is required." Display="Dynamic" CssClass="msg error" />
            <asp:TextBox ID="txtRoll" runat="server" CssClass="input" placeholder="Roll no" Width="120px"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvRoll" runat="server" ControlToValidate="txtRoll" ErrorMessage="Roll number is required." Display="Dynamic" CssClass="msg error" />
            <asp:TextBox ID="txtEmail" runat="server" CssClass="input" placeholder="E-mail" Width="220px"></asp:TextBox>
            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Enter a valid e-mail." Display="Dynamic" CssClass="msg error" />
            <asp:DropDownList ID="ddlDept" runat="server" CssClass="input" Width="260px"></asp:DropDownList>
        </div>
        <asp:Button ID="btnAdd" runat="server" Text="Add student" CssClass="btn" OnClick="btnAdd_Click" />
        <asp:Label ID="lblMsg" runat="server" CssClass="msg"></asp:Label>
    </div>

    <div class="card">
        <h2>Student list</h2>
        <p class="hint">Use Edit to change a row. Delete also removes that student's attendance and results.</p>
        <asp:GridView ID="gvStudents" runat="server" AutoGenerateColumns="false" DataKeyNames="StudentId"
            OnRowEditing="gvStudents_RowEditing" OnRowCancelingEdit="gvStudents_RowCancelingEdit"
            OnRowUpdating="gvStudents_RowUpdating" OnRowDeleting="gvStudents_RowDeleting"
            EmptyDataText="No students yet." Width="100%">
            <Columns>
                <asp:BoundField DataField="RollNo" HeaderText="Roll No" />
                <asp:BoundField DataField="Name" HeaderText="Name" />
                <asp:BoundField DataField="Email" HeaderText="E-mail" />
                <asp:BoundField DataField="DeptName" HeaderText="Department" ReadOnly="true" />
                <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
