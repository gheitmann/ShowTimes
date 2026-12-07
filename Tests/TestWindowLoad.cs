using System;
using MediaPortal.GUI.Library;
using ShowTimes;

internal static class TestWindowLoad
{
    [STAThread]
    private static int Main(string[] args)
    {
        string skin = args.Length > 0 ? args[0] : @"Data\Skin\Backdrop";
        GUIGraphicsContext.Skin = skin;
        ShowTimesWindow window = new ShowTimesWindow();
        bool loaded = window.Init();
        Console.WriteLine("INIT=" + loaded + " ID=" + window.GetID);
        return loaded ? 0 : 1;
    }
}
