using System;
using System.Web.UI;

public partial class SiteMaster : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        bool loggedIn = AuthHelper.IsLoggedIn;
        string role = AuthHelper.Role;

        lnkLogin.Visible = !loggedIn;
        lnkLogout.Visible = loggedIn;
        lnkDash.Visible = loggedIn;
        lnkNotices.Visible = loggedIn;
        lnkStudents.Visible = role == "Admin";
        lnkAtt.Visible = role == "Admin" || role == "Faculty";
        lnkRes.Visible = role == "Admin" || role == "Faculty";
        lblUser.Text = loggedIn ? AuthHelper.Username + " (" + role + ")" : "";
    }
}
