using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class LoginPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack && AuthHelper.IsLoggedIn)
            Response.Redirect("~/Dashboard.aspx");
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        string role = ddlRole.SelectedValue;
        DataTable dt = DBHelper.GetTable(
            "SELECT UserId FROM Users WHERE Username=@u AND PasswordHash=@p AND Role=@r",
            new SqlParameter("@u", txtUser.Text.Trim()),
            new SqlParameter("@p", HashHelper.Sha256(txtPass.Text)),
            new SqlParameter("@r", role));

        if (dt.Rows.Count == 0)
        {
            lblMsg.Text = "Invalid username, password or role.";
            return;
        }

        int userId = Convert.ToInt32(dt.Rows[0]["UserId"]);
        Session["UserId"] = userId;
        Session["Role"] = role;
        Session["Username"] = txtUser.Text.Trim();

        if (role == "Student")
        {
            object sid = DBHelper.Scalar("SELECT StudentId FROM Students WHERE UserId=@u", new SqlParameter("@u", userId));
            Session["StudentId"] = sid == null ? 0 : Convert.ToInt32(sid);
        }
        else if (role == "Faculty")
        {
            object fid = DBHelper.Scalar("SELECT FacultyId FROM Faculty WHERE UserId=@u", new SqlParameter("@u", userId));
            Session["FacultyId"] = fid == null ? 0 : Convert.ToInt32(fid);
        }

        Response.Redirect("~/Dashboard.aspx");
    }
}
