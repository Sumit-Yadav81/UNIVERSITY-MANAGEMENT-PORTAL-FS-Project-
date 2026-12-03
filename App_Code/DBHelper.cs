using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

// All ADO.NET access goes through this class.
public static class DBHelper
{
    private static string ConnStr
    {
        get { return ConfigurationManager.ConnectionStrings["UniversityDB"].ConnectionString; }
    }

    // Disconnected model: SqlDataAdapter fills a DataTable.
    public static DataTable GetTable(string sql, params SqlParameter[] ps)
    {
        using (SqlConnection con = new SqlConnection(ConnStr))
        using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
        {
            if (ps != null) da.SelectCommand.Parameters.AddRange(ps);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }

    // Insert / update / delete.
    public static int Execute(string sql, params SqlParameter[] ps)
    {
        using (SqlConnection con = new SqlConnection(ConnStr))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            if (ps != null) cmd.Parameters.AddRange(ps);
            con.Open();
            return cmd.ExecuteNonQuery();
        }
    }

    // Single value such as COUNT(*).
    public static object Scalar(string sql, params SqlParameter[] ps)
    {
        using (SqlConnection con = new SqlConnection(ConnStr))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            if (ps != null) cmd.Parameters.AddRange(ps);
            con.Open();
            return cmd.ExecuteScalar();
        }
    }
}
