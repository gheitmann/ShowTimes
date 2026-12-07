using System;
using System.Reflection;
using System.Windows.Forms;
using ShowTimes;

internal static class TestSetupForm
{
    [STAThread]
    private static int Main()
    {
        ShowTimesSettings settings = new ShowTimesSettings();
        settings.ApiKey = string.Empty;
        settings.Cinemas.Add(new CinemaConfig
        {
            Label = "Berlin",
            Name = "CinemaxX Berlin Potsdamer Platz",
            Query = "CinemaxX Berlin Potsdamer Platz showtimes",
            Location = "Berlin, Germany",
            Gl = "de",
            Hl = "de"
        });

        Assembly assembly = typeof(ShowTimesWindow).Assembly;
        Type formType = assembly.GetType("ShowTimes.ShowTimesSetupForm", true);
        using (Form form = (Form)Activator.CreateInstance(formType,
            BindingFlags.NonPublic | BindingFlags.Instance, null, new object[] { settings }, null))
        {
            Console.WriteLine("TITLE=" + form.Text);
            Console.WriteLine("CONTROLS=" + form.Controls.Count);
            return form.Controls.Count > 0 ? 0 : 1;
        }
    }
}
