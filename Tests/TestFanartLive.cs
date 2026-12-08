using System;
using System.IO;
using ShowTimes;

internal static class TestFanartLive
{
    private static int Main(string[] args)
    {
        string key = File.ReadAllText(args[0]).Trim();
        TmdbMovieInfo info = new TmdbMovieInfo();
        info.Id = 1300968;
        FanartClient client = new FanartClient();
        bool changed = client.Apply(info, key);
        Console.WriteLine("PASS: changed=" + changed);
        Console.WriteLine("poster=" + (string.IsNullOrEmpty(info.PosterDirectUrl) ? "(none)" : info.PosterDirectUrl));
        Console.WriteLine("backdrop=" + (string.IsNullOrEmpty(info.BackdropDirectUrl) ? "(none)" : info.BackdropDirectUrl));
        Console.WriteLine("imdb=" + info.ImdbId);
        if (!string.IsNullOrEmpty(client.LastError))
        {
            Console.WriteLine("error=" + client.LastError);
        }
        return changed && !string.IsNullOrEmpty(info.PosterDirectUrl) ? 0 : 1;
    }
}
