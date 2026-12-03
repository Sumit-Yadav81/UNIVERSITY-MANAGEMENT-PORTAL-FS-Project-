using System;
using System.Web;

// Session-based login and role checks.
public static class AuthHelper
{
    public static bool IsLoggedIn
    {
        get { return HttpContext.Current.Session["Role"] != null; }
    }

    public static string Role
    {
        get { return HttpContext.Current.Session["Role"] as string; }
    }

    public static string Username
    {
        get { return Convert.ToString(HttpContext.Current.Session["Username"]); }
    }

    public static int StudentId
    {
        get { return ToInt(HttpContext.Current.Session["StudentId"]); }
    }

    public static int FacultyId
    {
        get { return ToInt(HttpContext.Current.Session["FacultyId"]); }
    }

    private static int ToInt(object o)
    {
        return o == null ? 0 : Convert.ToInt32(o);
    }

    // Visitors without a login go to Login.aspx; users with the wrong role go to Dashboard.aspx.
    public static void Require(params string[] roles)
    {
        if (!IsLoggedIn)
        {
            HttpContext.Current.Response.Redirect("~/Login.aspx", true);
            return;
        }
        foreach (string r in roles)
        {
            if (r == Role) return;
        }
        HttpContext.Current.Response.Redirect("~/Dashboard.aspx", true);
    }
}
