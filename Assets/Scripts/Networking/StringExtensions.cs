using System;
using System.Security.Cryptography;
using System.Text;

public static class StringExtensions
{
    public static Guid ToGuid(this string value)
    {
        using (MD5 md5 = MD5.Create())
        {
            byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(value));
            return new Guid(hash);
        }
    }
}