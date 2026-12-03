using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AttendancePage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        AuthHelper.Require("Admin", "Faculty");
        if (!IsPostBack)
        {
            txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            LoadCourses();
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

    private void ShowMsg(string text, bool isError)
    {
        lblMsg.Text = text;
        lblMsg.CssClass = isError ? "msg error" : "msg success";
    }

    private int CourseId()
    {
        int id;
        return int.TryParse(ddlCourse.SelectedValue, out id) ? id : 0;
    }

    protected void btnLoad_Click(object sender, EventArgs e)
    {
        DateTime d;
        if (CourseId() == 0 || !DateTime.TryParse(txtDate.Text, out d))
        {
            ShowMsg("Select a course and a valid date.", true);
            return;
        }
        gvAtt.DataSource = DBHelper.GetTable("SELECT StudentId, RollNo, Name FROM Students ORDER BY RollNo");
        gvAtt.DataBind();
        pnlSave.Visible = gvAtt.Rows.Count > 0;
        ShowMsg("", false);
    }

    // Pre-select each student's saved status for this course and date; default is Present.
    protected void gvAtt_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow) return;

        RadioButtonList rbl = (RadioButtonList)e.Row.FindControl("rblStatus");
        int sid = Convert.ToInt32(((DataRowView)e.Row.DataItem)["StudentId"]);
        object st = DBHelper.Scalar(
            "SELECT Status FROM Attendance WHERE StudentId=@s AND CourseId=@c AND AttDate=@d",
            new SqlParameter("@s", sid),
            new SqlParameter("@c", CourseId()),
            new SqlParameter("@d", DateTime.Parse(txtDate.Text)));
        rbl.SelectedValue = st == null ? "P" : st.ToString();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        DateTime d;
        if (!DateTime.TryParse(txtDate.Text, out d) || CourseId() == 0)
        {
            ShowMsg("Select a course and a valid date.", true);
            return;
        }

        int courseId = CourseId();
        foreach (GridViewRow row in gvAtt.Rows)
        {
            int sid = Convert.ToInt32(gvAtt.DataKeys[row.RowIndex].Value);
            RadioButtonList rbl = (RadioButtonList)row.FindControl("rblStatus");
            // MERGE: update the record if it exists for this student, course and date; otherwise insert it.
            DBHelper.Execute(
                "MERGE Attendance AS t " +
                "USING (SELECT @s AS StudentId, @c AS CourseId, @d AS AttDate) AS s " +
                "ON t.StudentId=s.StudentId AND t.CourseId=s.CourseId AND t.AttDate=s.AttDate " +
                "WHEN MATCHED THEN UPDATE SET Status=@st " +
                "WHEN NOT MATCHED THEN INSERT (StudentId, CourseId, AttDate, Status) VALUES (@s, @c, @d, @st);",
                new SqlParameter("@s", sid),
                new SqlParameter("@c", courseId),
                new SqlParameter("@d", d.Date),
                new SqlParameter("@st", rbl.SelectedValue));
        }
        ShowMsg("Attendance saved for " + gvAtt.Rows.Count + " students.", false);
    }
}
