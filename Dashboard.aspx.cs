using System;
using System.Data.SqlClient;
using System.Web.UI;

public partial class DashboardPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        AuthHelper.Require("Admin", "Faculty", "Student");
        if (IsPostBack) return;

        string role = AuthHelper.Role;
        lblWelcome.Text = "Welcome, " + AuthHelper.Username + " (" + role + ").";

        if (role == "Admin")
        {
            pnlAdmin.Visible = true;
            lblStudents.Text = DBHelper.Scalar("SELECT COUNT(*) FROM Students").ToString();
            lblFaculty.Text = DBHelper.Scalar("SELECT COUNT(*) FROM Faculty").ToString();
            lblCourses.Text = DBHelper.Scalar("SELECT COUNT(*) FROM Courses").ToString();
            lblDepts.Text = DBHelper.Scalar("SELECT COUNT(*) FROM Departments").ToString();
            gvRecentNotices.DataSource = DBHelper.GetTable("SELECT TOP 5 Title, PostedOn FROM Notices ORDER BY PostedOn DESC");
            gvRecentNotices.DataBind();
        }
        else if (role == "Faculty")
        {
            pnlFaculty.Visible = true;
            gvCourses.DataSource = DBHelper.GetTable(
                "SELECT CourseName, Credits FROM Courses WHERE FacultyId=@f ORDER BY CourseName",
                new SqlParameter("@f", AuthHelper.FacultyId));
            gvCourses.DataBind();
        }
        else // Student
        {
            pnlStudent.Visible = true;
            int sid = AuthHelper.StudentId;
            if (sid == 0)
            {
                lblNoStudent.Visible = true;
                return;
            }
            // Attendance percentage per course (LEFT JOIN keeps courses with no records).
            gvMyAtt.DataSource = DBHelper.GetTable(
                "SELECT c.CourseName, COUNT(a.AttId) AS TotalClasses, " +
                "ISNULL(SUM(CASE WHEN a.Status='P' THEN 1 ELSE 0 END),0) AS Present, " +
                "CAST(CASE WHEN COUNT(a.AttId)=0 THEN 0 ELSE 100.0*SUM(CASE WHEN a.Status='P' THEN 1 ELSE 0 END)/COUNT(a.AttId) END AS DECIMAL(5,2)) AS Percentage " +
                "FROM Courses c LEFT JOIN Attendance a ON a.CourseId=c.CourseId AND a.StudentId=@s " +
                "GROUP BY c.CourseName ORDER BY c.CourseName",
                new SqlParameter("@s", sid));
            gvMyAtt.DataBind();

            gvMyRes.DataSource = DBHelper.GetTable(
                "SELECT c.CourseName, r.Marks, r.Grade FROM Results r " +
                "JOIN Courses c ON r.CourseId=c.CourseId WHERE r.StudentId=@s ORDER BY c.CourseName",
                new SqlParameter("@s", sid));
            gvMyRes.DataBind();
        }
    }
}
