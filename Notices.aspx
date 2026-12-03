<%@ Page Title="Notices" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Notices.aspx.cs" Inherits="NoticesPage" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlPost" runat="server" CssClass="card" Visible="false">
        <h2>Post a notice</h2>
        <label>Title</label>
        <asp:TextBox ID="txtTitle" runat="server" CssClass="input"></asp:TextBox>
        <asp:RequiredFieldValidator ID="rfvTitle" runat="server" ControlToValidate="txtTitle" ErrorMessage="Title is required." Display="Dynamic" CssClass="msg error" />
        <label>Message</label>
        <asp:TextBox ID="txtMsg" runat="server" CssClass="input" TextMode="MultiLine" Rows="3"></asp:TextBox>
        <asp:Button ID="btnPost" runat="server" Text="Post notice" CssClass="btn" OnClick="btnPost_Click" />
        <asp:Label ID="lblMsg" runat="server" CssClass="msg"></asp:Label>
    </asp:Panel>

    <div class="card">
        <h2>Notice board</h2>
        <asp:GridView ID="gvNotices" runat="server" AutoGenerateColumns="false" EmptyDataText="No notices yet." Width="100%">
            <Columns>
                <asp:BoundField DataField="Title" HeaderText="Title" />
                <asp:BoundField DataField="Message" HeaderText="Message" />
                <asp:BoundField DataField="PostedOn" HeaderText="Posted On" DataFormatString="{0:dd-MMM-yyyy HH:mm}" HtmlEncode="false" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
