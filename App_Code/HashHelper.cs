using System;
using System.Security.Cryptography;
using System.Text;

public static class HashHelper
{
    // SHA-256 as uppercase hex; matches CONVERT(..., HASHBYTES('SHA2_256', ...), 2) in the SQL script.
    public static string Sha256(string text)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] b = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
            return BitConverter.ToString(b).Replace("-", "");
        }
    }
}
