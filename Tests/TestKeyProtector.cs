using System;
using ShowTimes;

internal static class TestKeyProtector
{
    private static int failures;

    private static void Check(bool condition, string message)
    {
        Console.WriteLine((condition ? "PASS: " : "FAIL: ") + message);
        if (!condition)
        {
            failures++;
        }
    }

    private static int Main()
    {
        string plain = "test-key-12345+/=äöü";
        string encrypted = KeyProtector.Protect(plain);

        Check(!string.IsNullOrEmpty(encrypted), "encrypted value is not empty");
        Check(encrypted != plain, "encrypted value differs from plain text");
        Check(encrypted.StartsWith(KeyProtector.Prefix, StringComparison.Ordinal), "dpapi prefix");
        Check(!encrypted.Contains(plain), "ciphertext does not contain the key");
        Check(KeyProtector.Unprotect(encrypted) == plain, "round trip");
        Check(KeyProtector.Protect(encrypted) == encrypted, "protect is idempotent");
        Check(KeyProtector.Unprotect(plain) == plain, "plain text passes through");
        Check(KeyProtector.Unprotect(string.Empty) == string.Empty, "empty value");
        Check(KeyProtector.Protect(string.Empty) == string.Empty, "empty protect");

        Console.WriteLine(failures == 0 ? "PASS: KeyProtector" : "FAIL: KeyProtector");
        return failures == 0 ? 0 : 1;
    }
}
