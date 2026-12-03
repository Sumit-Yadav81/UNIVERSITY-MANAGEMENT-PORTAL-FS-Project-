using System;
using System.Web.UI;

public partial class NoticesPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        AuthHelper.Require("Admin", "Faculty", "Student");
        pnlPost.Visible = AuthHelper.Role == "Admin";
        if (!IsPostBack) BindNotices();
    }

    private void BindNotices()
    {
        gvNotices.DataSource = DBHelper.GetTable("SELECT Title, Message, PostedOn FROM Notices ORDER BY PostedOn DESC");
        gvNotices.DataBind();
    }

    protected void btnPost_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        DBHelper.Execute(
            "INSERT INTO Notices (Title, Message) VALUES (@t, @m)",
            new System.Data.SqlClient.SqlParameter("@t", txtTitle.Text.Trim()),
            new System.Data.SqlClient.SqlParameter("@m", txtMsg.Text.Trim()));
        txtTitle.Text = "";
        txtMsg.Text = "";
        lblMsg.CssClass = "msg success";
        lblMsg.Text = "Notice posted.";
        BindNotices();
    }
}
