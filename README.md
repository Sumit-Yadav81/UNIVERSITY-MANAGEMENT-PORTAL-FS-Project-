# University Management Portal (ASP.NET Web Forms + ADO.NET)

Working model for the .NET lab project. Roll numbers 76 to 84.

## Requirements
- Windows 10/11
- Visual Studio 2022 with the "ASP.NET and web development" workload (.NET Framework 4.8 targeting pack)
- SQL Server Express (or any SQL Server) and SQL Server Management Studio (SSMS)

## Setup (about 5 minutes)
1. Open SSMS, connect to `.\SQLEXPRESS`, open `Database/UniversityDB.sql`, and press Execute. This creates the database, tables and sample data.
2. If your SQL Server instance is not `.\SQLEXPRESS`, change `Data Source` in `Web.config`.
3. Open Visual Studio 2022: File > Open > Web Site, and select this `UniversityPortal` folder. (This is a Web Site project, so there is no .csproj file to open.)
4. Press F5 (Start Debugging) and choose Microsoft Edge or Chrome. The login page opens.

## Demo logins
| Role    | Username   | Password     |
|---------|------------|--------------|
| Admin   | admin      | admin123     |
| Faculty | faculty1   | faculty123   |
| Student | student76 ... student84 | student123 |

## Pages and what they do
- **Login.aspx**: validators on every field; checks the Users table through ADO.NET (SqlConnection, SqlCommand, SqlDataReader); stores role in Session.
- **Dashboard.aspx**: Admin sees totals and notices; Faculty sees assigned courses; Student sees attendance percentage and results (SqlDataAdapter to DataTable, bound to GridView).
- **Students.aspx** (Admin): add, edit and delete students with validation and duplicate roll-number check.
- **Attendance.aspx** (Admin, Faculty): load students for a course and date, mark Present/Absent, save with MERGE.
- **Results.aspx** (Admin, Faculty): enter marks (RangeValidator 0 to 100), grade computed in C#, saved with MERGE.
- **Notices.aspx**: Admin posts notices; all roles view them.
- **Logout.aspx**: ends the session.

## Project structure
- `App_Code/DBHelper.cs`: ADO.NET helper (GetTable, Execute, Scalar).
- `App_Code/AuthHelper.cs`: session and role checks.
- `App_Code/HashHelper.cs`: SHA-256 password hashing.
- `Site.master`: Master Page with role-based navigation.
- `Styles/site.css`: styling.

## Testing checklist for the demo
1. Login with a wrong password: "Invalid username, password or role." appears.
2. Submit Login with empty fields: validators block the submit.
3. Admin: add a student, edit the name, delete the student.
4. Admin: add a student with a duplicate roll number: error appears.
5. Faculty: Attendance > choose a course > Load students > mark some Absent > Save.
6. Admin/Faculty: Results > choose a course and student > enter 150 (blocked by RangeValidator) > enter 85 > Save (grade A).
7. Student76: Dashboard shows attendance percentage and results. Opening Students.aspx directly redirects to Login.aspx or Dashboard.aspx.
8. Admin: Notices > post a notice > it appears on every role's Notices page.
9. Click Logout, then Dashboard redirects to Login.
