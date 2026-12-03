using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class StudentsPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        AuthHelper.Require("Admin");
        if (!IsPostBack)
        {
            LoadDepartments();
            BindGrid();
        }
    }

    private void LoadDepartments()
    {
        ddlDept.DataSource = DBHelper.GetTable("SELECT DeptId, DeptName FROM Departments ORDER BY DeptName");
        ddlDept.DataTextField = "DeptName";
        ddlDept.DataValueField = "DeptId";
        ddlDept.DataBind();
    }

    private void BindGrid()
    {
        gvStudents.DataSource = DBHelper.GetTable(
            "SELECT s.StudentId, s.RollNo, s.Name, s.Email, d.DeptName " +
            "FROM Students s LEFT JOIN Departments d ON s.DeptId=d.DeptId ORDER BY s.RollNo");
        gvStudents.DataBind();
    }

    private void ShowMsg(string text, bool isError)
    {
        lblMsg.Text = text;
        lblMsg.CssClass = isError ? "msg error" : "msg success";
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        try
        {
            DBHelper.Execute(
                "INSERT INTO Students (Name, RollNo, Email, DeptId) VALUES (@n,@r,@e,@d)",
                new SqlParameter("@n", txtName.Text.Trim()),
                new SqlParameter("@r", txtRoll.Text.Trim()),
                new SqlParameter("@e", txtEmail.Text.Trim()),
                new SqlParameter("@d", int.Parse(ddlDept.SelectedValue)));
            txtName.Text = "";
            txtRoll.Text = "";
            txtEmail.Text = "";
            ShowMsg("Student added.", false);
            BindGrid();
        }
        catch (SqlException ex)
        {
            ShowMsg(ex.Number == 2627 ? "That roll number already exists." : "Database error: " + ex.Message, true);
        }
    }

    protected void gvStudents_RowEditing(object sender, GridViewEditEventArgs e)
    {
        gvStudents.EditIndex = e.NewEditIndex;
        BindGrid();
    }

    protected void gvStudents_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        gvStudents.EditIndex = -1;
        BindGrid();
    }

    protected void gvStudents_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int id = Convert.ToInt32(gvStudents.DataKeys[e.RowIndex].Value);
        try
        {
            DBHelper.Execute(
                "UPDATE Students SET RollNo=@r, Name=@n, Email=@e WHERE StudentId=@id",
                new SqlParameter("@r", Convert.ToString(e.NewValues["RollNo"]).Trim()),
                new SqlParameter("@n", Convert.ToString(e.NewValues["Name"]).Trim()),
                new SqlParameter("@e", Convert.ToString(e.NewValues["Email"]).Trim()),
                new SqlParameter("@id", id));
            gvStudents.EditIndex = -1;
            ShowMsg("Student updated.", false);
        }
        catch (SqlException ex)
        {
            ShowMsg(ex.Number == 2627 ? "That roll number already exists." : "Database error: " + ex.Message, true);
        }
        BindGrid();
    }

    protected void gvStudents_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int id = Convert.ToInt32(gvStudents.DataKeys[e.RowIndex].Value);
        DBHelper.Execute(
            "DELETE FROM Attendance WHERE StudentId=@id; DELETE FROM Results WHERE StudentId=@id; DELETE FROM Students WHERE StudentId=@id",
            new SqlParameter("@id", id));
        ShowMsg("Student deleted.", false);
        BindGrid();
    }
}
