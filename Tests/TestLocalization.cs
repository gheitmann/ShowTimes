using System;
using ShowTimes;

internal static class TestLocalization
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
        Check(Localization.TranslateOriginalTitle("de") == "Originaltitel", "de original title label");
        Check(Localization.TranslateOriginalTitle("en-GB") == "Original title", "en-GB original title label");
        Check(Localization.TranslateOriginalTitle("pt-BR") == "T\u00edtulo original", "pt-BR original title label");
        Check(Localization.TranslateOriginalTitle("zh-CN") == "\u539f\u6807\u9898", "zh-CN original title label");
        Check(Localization.TranslateOriginalTitle("fr") == "Titre original", "fr original title label");
        Check(Localization.TranslateOriginalTitle("xx") == "Original title", "unknown culture falls back to English");
        return failures == 0 ? 0 : 1;
    }
}
