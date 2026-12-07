using System;
using System.IO;
using ShowTimes;

internal static class TestCacheMaintenance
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
        string folder = Path.Combine(Path.GetTempPath(), "ShowTimesTest", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            string oldFile = Path.Combine(folder, "old.json");
            string newFile = Path.Combine(folder, "new.json");
            string tempFile = Path.Combine(folder, "leftover.tmp");
            File.WriteAllText(oldFile, "old");
            File.WriteAllText(newFile, "new");
            File.WriteAllText(tempFile, "tmp");
            File.SetLastWriteTimeUtc(oldFile, DateTime.UtcNow.AddDays(-40));

            int removed = CacheMaintenance.Cleanup(folder, "*.json", 30);
            Check(removed == 2, "old json and tmp removed");
            Check(!File.Exists(oldFile), "old file is gone");
            Check(File.Exists(newFile), "new file remains");
            Check(!File.Exists(tempFile), "tmp file is gone");
            Check(CacheMaintenance.Cleanup(Path.Combine(folder, "missing"), "*.json", 30) == 0, "missing folder");
        }
        finally
        {
            try { Directory.Delete(folder, true); } catch { }
        }

        Console.WriteLine(failures == 0 ? "PASS: CacheMaintenance" : "FAIL: CacheMaintenance");
        return failures == 0 ? 0 : 1;
    }
}
