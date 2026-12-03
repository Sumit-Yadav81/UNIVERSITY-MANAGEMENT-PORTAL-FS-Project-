using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class ResultsPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        AuthHelper.Require("Admin", "Faculty");
        if (!IsPostBack)
        {
            LoadCourses();
            LoadStudents();
            BindResults();
        }
    }

    private void LoadCourses()
    {
        string sql = "SELECT CourseId, CourseName FROM Courses";
        SqlParameter[] ps = new SqlParameter[0];
        if (AuthHelper.Role == "Faculty")
        {
            sql += " WHERE FacultyId=@f";
            ps = new SqlParameter[] { new SqlParameter("@f", AuthHelper.FacultyId) };
        }
        sql += " ORDER BY CourseName";

        ddlCourse.DataSource = DBHelper.GetTable(sql, ps);
        ddlCourse.DataTextField = "CourseName";
        ddlCourse.DataValueField = "CourseId";
        ddlCourse.DataBind();
    }

    private void LoadStudents()
    {
        ddlStudent.DataSource = DBHelper.GetTable(
            "SELECT StudentId, RollNo + ' - ' + Name AS Label FROM Students ORDER BY RollNo");
        ddlStudent.DataTextField = "Label";
        ddlStudent.DataValueField = "StudentId";
        ddlStudent.DataBind();
    }

    private int CourseId()
    {
        int id;
        return int.TryParse(ddlCourse.SelectedValue, out id) ? id : 0;
    }

    private void BindResults()
    {
        if (CourseId() == 0) return;
        gvResults.DataSource = DBHelper.GetTable(
            "SELECT s.RollNo, s.Name, r.Marks, r.Grade FROM Results r " +
            "JOIN Students s ON r.StudentId=s.StudentId WHERE r.CourseId=@c ORDER BY s.RollNo",
            new SqlParameter("@c", CourseId()));
        gvResults.DataBind();
    }

    private void ShowMsg(string text, bool isError)
    {
        lblMsg.Text = text;
        lblMsg.CssClass = isError ? "msg error" : "msg success";
    }

    // Grading scale used in the report.
    public static string GetGrade(int marks)
    {
        if (marks >= 90) return "A+";
        if (marks >= 80) return "A";
        if (marks >= 70) return "B+";
        if (marks >= 60) return "B";
        if (marks >= 50) return "C";
        if (marks >= 40) return "D";
        return "F";
    }

    protected void ddlCourse_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindResults();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        int courseId = CourseId();
        if (courseId == 0)
        {
            ShowMsg("No course selected.", true);
            return;
        }

        int marks = int.Parse(txtMarks.Text.Trim());
        string grade = GetGrade(marks);
        DBHelper.Execute(
            "MERGE Results AS t " +
            "USING (SELECT @s AS StudentId, @c AS CourseId) AS s " +
            "ON t.StudentId=s.StudentId AND t.CourseId=s.CourseId " +
            "WHEN MATCHED THEN UPDATE SET Marks=@m, Grade=@g " +
            "WHEN NOT MATCHED THEN INSERT (StudentId, CourseId, Marks, Grade) VALUES (@s, @c, @m, @g);",
            new SqlParameter("@s", int.Parse(ddlStudent.SelectedValue)),
            new SqlParameter("@c", courseId),
            new SqlParameter("@m", marks),
            new SqlParameter("@g", grade));

        ShowMsg("Saved: " + marks + " marks, grade " + grade + ".", false);
        txtMarks.Text = "";
        BindResults();
    }
}
