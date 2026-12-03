<%@ Page Title="Attendance" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Attendance.aspx.cs" Inherits="AttendancePage" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card">
        <h2>Mark attendance</h2>
        <div class="row">
            <label>Course</label>
            <asp:DropDownList ID="ddlCourse" runat="server" CssClass="input" Width="260px"></asp:DropDownList>
            <label>Date</label>
            <asp:TextBox ID="txtDate" runat="server" TextMode="Date" CssClass="input" Width="180px"></asp:TextBox>
            <asp:Button ID="btnLoad" runat="server" Text="Load students" CssClass="btn" OnClick="btnLoad_Click" />
        </div>
        <p class="hint">After changing the course or date, click Load students before saving.</p>
        <asp:Label ID="lblMsg" runat="server" CssClass="msg"></asp:Label>
    </div>

    <div class="card">
        <asp:GridView ID="gvAtt" runat="server" AutoGenerateColumns="false" DataKeyNames="StudentId"
            OnRowDataBound="gvAtt_RowDataBound" EmptyDataText="Click Load students to begin." Width="100%">
            <Columns>
                <asp:BoundField DataField="RollNo" HeaderText="Roll No" ReadOnly="true" />
                <asp:BoundField DataField="Name" HeaderText="Name" ReadOnly="true" />
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:RadioButtonList ID="rblStatus" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Value="P" Text="Present"></asp:ListItem>
                            <asp:ListItem Value="A" Text="Absent"></asp:ListItem>
                        </asp:RadioButtonList>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Panel ID="pnlSave" runat="server" Visible="false" Style="margin-top:12px">
            <asp:Button ID="btnSave" runat="server" Text="Save attendance" CssClass="btn" OnClick="btnSave_Click" />
        </asp:Panel>
    </div>
</asp:Content>
