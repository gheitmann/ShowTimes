using System;
using System.Security.Cryptography;
using System.Text;

namespace ShowTimes
{
    public static class KeyProtector
    {
        public const string Prefix = "dpapi:";

        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("ShowTimes.MP1.Keys.v1");

        public static bool IsProtected(string value)
        {
            return !string.IsNullOrEmpty(value) &&
                value.StartsWith(Prefix, StringComparison.Ordinal);
        }

        public static string Protect(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }
            if (IsProtected(value))
            {
                return value;
            }
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(value);
                byte[] encrypted = ProtectedData.Protect(data, Entropy, DataProtectionScope.CurrentUser);
                return Prefix + Convert.ToBase64String(encrypted);
            }
            catch
            {
                return value;
            }
        }

        public static string Unprotect(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }
            if (!IsProtected(value))
            {
                return value;
            }
            try
            {
                byte[] encrypted = Convert.FromBase64String(value.Substring(Prefix.Length));
                byte[] data = ProtectedData.Unprotect(encrypted, Entropy, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(data);
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
