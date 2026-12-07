using System;
using System.IO;

namespace ShowTimes
{
    public static class CacheMaintenance
    {
        public static int Cleanup(string folder, string pattern, int maxAgeDays)
        {
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
            {
                return 0;
            }
            int removed = 0;
            DateTime cutoff = DateTime.UtcNow.AddDays(-Math.Max(1, maxAgeDays));
            try
            {
                foreach (string file in Directory.GetFiles(folder, pattern))
                {
                    try
                    {
                        if (File.GetLastWriteTimeUtc(file) < cutoff)
                        {
                            File.Delete(file);
                            removed++;
                        }
                    }
                    catch
                    {
                    }
                }
                foreach (string file in Directory.GetFiles(folder, "*.tmp"))
                {
                    try
                    {
                        File.Delete(file);
                        removed++;
                    }
                    catch
                    {
                    }
                }
            }
            catch
            {
            }
            return removed;
        }
    }
}
