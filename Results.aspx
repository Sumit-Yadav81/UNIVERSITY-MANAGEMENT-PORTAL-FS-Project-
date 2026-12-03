<%@ Page Title="Results" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Results.aspx.cs" Inherits="ResultsPage" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card">
        <h2>Enter marks</h2>
        <div class="row">
            <label>Course</label>
            <asp:DropDownList ID="ddlCourse" runat="server" CssClass="input" Width="260px" AutoPostBack="true"
                OnSelectedIndexChanged="ddlCourse_SelectedIndexChanged"></asp:DropDownList>
            <label>Student</label>
            <asp:DropDownList ID="ddlStudent" runat="server" CssClass="input" Width="260px"></asp:DropDownList>
            <label>Marks (0 to 100)</label>
            <asp:TextBox ID="txtMarks" runat="server" CssClass="input" Width="100px"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvMarks" runat="server" ControlToValidate="txtMarks" ErrorMessage="Marks are required." Display="Dynamic" CssClass="msg error" />
            <asp:RangeValidator ID="rvMarks" runat="server" ControlToValidate="txtMarks" Type="Integer"
                MinimumValue="0" MaximumValue="100" ErrorMessage="Marks must be a whole number from 0 to 100." Display="Dynamic" CssClass="msg error" />
        </div>
        <asp:Button ID="btnSave" runat="server" Text="Save marks" CssClass="btn" OnClick="btnSave_Click" />
        <asp:Label ID="lblMsg" runat="server" CssClass="msg"></asp:Label>
    </div>

    <div class="card">
        <h2>Results for selected course</h2>
        <asp:GridView ID="gvResults" runat="server" AutoGenerateColumns="false" EmptyDataText="No marks entered for this course." Width="100%">
            <Columns>
                <asp:BoundField DataField="RollNo" HeaderText="Roll No" />
                <asp:BoundField DataField="Name" HeaderText="Name" />
                <asp:BoundField DataField="Marks" HeaderText="Marks" />
                <asp:BoundField DataField="Grade" HeaderText="Grade" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
