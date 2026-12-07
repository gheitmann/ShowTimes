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
        int failures = 0;

        failures += CheckForm(formType, settings, "with settings");
        failures += CheckForm(formType, null, "with null settings");
        failures += CheckShowPlugin();

        Console.WriteLine(failures == 0 ? "PASS: ShowTimesSetupForm" : "FAIL: ShowTimesSetupForm");
        return failures == 0 ? 0 : 1;
    }

    private static int CheckShowPlugin()
    {
        try
        {
            ShowTimesWindow window = new ShowTimesWindow();
            Timer timer = new Timer();
            timer.Interval = 500;
            timer.Tick += delegate
            {
                foreach (Form form in Application.OpenForms)
                {
                    if (form != null && form.Text == "ShowTimes Settings")
                    {
                        form.Close();
                    }
                }
                timer.Stop();
            };
            timer.Start();
            window.ShowPlugin();
            timer.Stop();
            timer.Dispose();
            Console.WriteLine("PASS: ShowPlugin from Configuration path");
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("FAIL: ShowPlugin from Configuration path " + ex.GetType().Name + ": " + ex.Message);
            return 1;
        }
    }

    private static int CheckForm(Type formType, ShowTimesSettings settings, string label)
    {
        try
        {
            using (Form form = (Form)Activator.CreateInstance(formType,
                BindingFlags.NonPublic | BindingFlags.Instance, null, new object[] { settings }, null))
            {
                bool ok = form.Controls.Count > 0;
                Console.WriteLine((ok ? "PASS: " : "FAIL: ") + label + " controls=" + form.Controls.Count);
                return ok ? 0 : 1;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("FAIL: " + label + " " + ex.GetType().Name + ": " + ex.Message);
            return 1;
        }
    }
}
