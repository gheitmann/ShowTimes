using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ShowTimes
{
    internal sealed class ShowTimesSetupForm : Form
    {
        private readonly ShowTimesSettings settings;
        private readonly List<CinemaConfig> cinemas;
        private readonly ListBox cinemaList;
        private readonly TextBox apiKeyBox;
        private readonly TextBox tmdbKeyBox;
        private readonly TextBox omdbKeyBox;
        private readonly TextBox fanartKeyBox;
        private readonly TextBox apiCinemaKeyBox;
        private readonly TextBox showtimesApiKeyBox;
        private readonly TextBox labelBox;
        private readonly TextBox nameBox;
        private readonly ComboBox providerBox;
        private readonly TextBox queryBox;
        private readonly ComboBox locationBox;
        private readonly TextBox glBox;
        private readonly TextBox hlBox;
        private readonly NumericUpDown refreshBox;
        private readonly ComboBox trailerBox;
        private readonly Label testResultLabel;
        private int currentIndex = -1;
        private bool loading;

        private static readonly string[] KnownLocations =
        {
            "Germany",
            "Berlin, Germany",
            "Hamburg, Germany",
            "Munich, Germany",
            "Cologne, Germany",
            "Frankfurt, Germany",
            "Austria",
            "Vienna, Austria",
            "Switzerland",
            "Zurich, Switzerland",
            "United Kingdom",
            "London, United Kingdom",
            "France",
            "Paris, France",
            "Spain",
            "Madrid, Spain",
            "Italy",
            "Rome, Italy",
            "Netherlands",
            "Amsterdam, Netherlands",
            "United States",
            "New York, United States",
            "Los Angeles, United States",
            "Austin, United States",
            "Canada",
            "Toronto, Canada",
            "Australia",
            "Sydney, Australia"
        };

        internal ShowTimesSetupForm(ShowTimesSettings settings)
        {
            this.settings = settings ?? new ShowTimesSettings();
            this.settings.Normalize();
            cinemas = new List<CinemaConfig>();
            foreach (CinemaConfig cinema in this.settings.Cinemas)
            {
                cinemas.Add(cinema.Clone());
            }

            Text = "ShowTimes Settings";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(900, 700);

            Label apiLabel = new Label();
            apiLabel.Text = "SerpApi key:";
            apiLabel.SetBounds(14, 14, 90, 22);
            Controls.Add(apiLabel);

            apiKeyBox = new TextBox();
            apiKeyBox.SetBounds(108, 12, 500, 24);
            apiKeyBox.UseSystemPasswordChar = true;
            apiKeyBox.Text = this.settings.GetProviderKey(ShowtimeProviders.SerpApi);
            Controls.Add(apiKeyBox);

            Label tmdbLabel = new Label();
            tmdbLabel.Text = "TMDB key:";
            tmdbLabel.SetBounds(14, 48, 90, 22);
            Controls.Add(tmdbLabel);

            tmdbKeyBox = new TextBox();
            tmdbKeyBox.SetBounds(108, 46, 500, 24);
            tmdbKeyBox.UseSystemPasswordChar = true;
            tmdbKeyBox.Text = this.settings.TmdbApiKey ?? string.Empty;
            Controls.Add(tmdbKeyBox);

            Label tmdbHint = new Label();
            tmdbHint.Text = "Optional: enables poster,\nfanart and trailer.";
            tmdbHint.SetBounds(630, 44, 250, 40);
            Controls.Add(tmdbHint);

            Label omdbLabel = new Label();
            omdbLabel.Text = "OMDb key:";
            omdbLabel.SetBounds(14, 150, 90, 22);
            Controls.Add(omdbLabel);

            omdbKeyBox = new TextBox();
            omdbKeyBox.SetBounds(108, 148, 500, 24);
            omdbKeyBox.UseSystemPasswordChar = true;
            omdbKeyBox.Text = this.settings.OmdbApiKey ?? string.Empty;
            Controls.Add(omdbKeyBox);

            Label fanartLabel = new Label();
            fanartLabel.Text = "Fanart.tv key:";
            fanartLabel.SetBounds(14, 184, 90, 22);
            Controls.Add(fanartLabel);

            fanartKeyBox = new TextBox();
            fanartKeyBox.SetBounds(108, 182, 500, 24);
            fanartKeyBox.UseSystemPasswordChar = true;
            fanartKeyBox.Text = this.settings.FanartApiKey ?? string.Empty;
            Controls.Add(fanartKeyBox);

            Label fallbackHint = new Label();
            fallbackHint.Text = "Optional metadata fallback:\nOMDb text, Fanart.tv images.";
            fallbackHint.SetBounds(630, 148, 250, 40);
            Controls.Add(fallbackHint);

            Label apiCinemaLabel = new Label();
            apiCinemaLabel.Text = "API Cinéma key:";
            apiCinemaLabel.SetBounds(14, 82, 100, 22);
            Controls.Add(apiCinemaLabel);

            apiCinemaKeyBox = new TextBox();
            apiCinemaKeyBox.SetBounds(120, 80, 488, 24);
            apiCinemaKeyBox.UseSystemPasswordChar = true;
            apiCinemaKeyBox.Text = this.settings.GetProviderKey(ShowtimeProviders.ApiCinema);
            Controls.Add(apiCinemaKeyBox);

            Label showtimesApiLabel = new Label();
            showtimesApiLabel.Text = "Showtimes key:";
            showtimesApiLabel.SetBounds(14, 116, 100, 22);
            Controls.Add(showtimesApiLabel);

            showtimesApiKeyBox = new TextBox();
            showtimesApiKeyBox.SetBounds(120, 114, 488, 24);
            showtimesApiKeyBox.UseSystemPasswordChar = true;
            showtimesApiKeyBox.Text = this.settings.GetProviderKey(ShowtimeProviders.ShowtimesApi);
            Controls.Add(showtimesApiKeyBox);

            Label refreshLabel = new Label();
            refreshLabel.Text = "Refresh (minutes):";
            refreshLabel.SetBounds(630, 14, 120, 22);
            Controls.Add(refreshLabel);

            refreshBox = new NumericUpDown();
            refreshBox.SetBounds(756, 12, 120, 24);
            refreshBox.Minimum = 15;
            refreshBox.Maximum = 10080;
            refreshBox.Value = Math.Max(15, Math.Min(10080, this.settings.RefreshMinutes));
            Controls.Add(refreshBox);

            Label trailerLabel = new Label();
            trailerLabel.Text = "Trailer playback:";
            trailerLabel.SetBounds(630, 88, 120, 22);
            Controls.Add(trailerLabel);

            trailerBox = new ComboBox();
            trailerBox.SetBounds(756, 86, 120, 24);
            trailerBox.DropDownStyle = ComboBoxStyle.DropDownList;
            trailerBox.Items.Add("Browser");
            trailerBox.Items.Add("OnlineVideos");
            trailerBox.Items.Add("Trailers plugin");
            string trailerMode = TrailerPlayback.Normalize(this.settings.TrailerPlayer);
            trailerBox.SelectedIndex = trailerMode == TrailerPlayback.Trailers ? 2
                : (trailerMode == TrailerPlayback.OnlineVideos ? 1 : 0);
            Controls.Add(trailerBox);

            GroupBox cinemasGroup = new GroupBox();
            cinemasGroup.Text = "Cinemas";
            cinemasGroup.SetBounds(14, 218, 250, 390);
            Controls.Add(cinemasGroup);

            cinemaList = new ListBox();
            cinemaList.SetBounds(12, 24, 226, 320);
            cinemaList.SelectedIndexChanged += delegate { OnCinemaSelected(); };
            cinemasGroup.Controls.Add(cinemaList);

            Button addButton = new Button();
            addButton.Text = "Add";
            addButton.SetBounds(12, 360, 70, 28);
            addButton.Click += delegate { AddCinema(); };
            cinemasGroup.Controls.Add(addButton);

            Button removeButton = new Button();
            removeButton.Text = "Remove";
            removeButton.SetBounds(88, 360, 70, 28);
            removeButton.Click += delegate { RemoveCinema(); };
            cinemasGroup.Controls.Add(removeButton);

            Button updateButton = new Button();
            updateButton.Text = "Apply";
            updateButton.SetBounds(164, 360, 74, 28);
            updateButton.Click += delegate { ApplyFields(); };
            cinemasGroup.Controls.Add(updateButton);

            GroupBox editorGroup = new GroupBox();
            editorGroup.Text = "Selected cinema";
            editorGroup.SetBounds(280, 218, 606, 390);
            Controls.Add(editorGroup);

            int y = 30;
            labelBox = AddField(editorGroup, "Label", ref y);
            nameBox = AddField(editorGroup, "Cinema name", ref y);
            providerBox = AddProviderField(editorGroup, ref y);
            queryBox = AddField(editorGroup, "Provider query / ID", ref y);
            locationBox = AddLocationField(editorGroup, ref y);
            glBox = AddField(editorGroup, "Country (gl)", ref y);
            hlBox = AddField(editorGroup, "Language (hl)", ref y);

            Label hint = new Label();
            hint.Text = "SerpApi: use the cinema name + showtimes and an English location.\n"
                + "API Cinéma / Showtimes API: cinema is resolved by name or query/ID.\n"
                + "Broad queries such as \"movies\" or \"Kino Berlin\" return no showtimes.";
            hint.SetBounds(18, 272, 570, 60);
            editorGroup.Controls.Add(hint);

            Button findButton = new Button();
            findButton.Text = "Find cinema";
            findButton.SetBounds(18, 340, 110, 28);
            findButton.Click += delegate { FindCinema(); };
            editorGroup.Controls.Add(findButton);

            Button testButton = new Button();
            testButton.Text = "Test cinema";
            testButton.SetBounds(136, 340, 110, 28);
            testButton.Click += delegate { TestCinema(); };
            editorGroup.Controls.Add(testButton);

            testResultLabel = new Label();
            testResultLabel.SetBounds(254, 340, 326, 28);
            testResultLabel.Text = string.Empty;
            editorGroup.Controls.Add(testResultLabel);

            Button saveButton = new Button();
            saveButton.Text = "Save";
            saveButton.SetBounds(690, 650, 90, 30);
            saveButton.Click += delegate { SaveAndClose(); };
            Controls.Add(saveButton);

            Button cancelButton = new Button();
            cancelButton.Text = "Cancel";
            cancelButton.SetBounds(790, 650, 90, 30);
            cancelButton.DialogResult = DialogResult.Cancel;
            Controls.Add(cancelButton);

            AcceptButton = saveButton;
            CancelButton = cancelButton;

            RefreshList();
            if (cinemas.Count > 0)
            {
                cinemaList.SelectedIndex = 0;
            }
        }

        private TextBox AddField(Control parent, string label, ref int y)
        {
            Label caption = new Label();
            caption.Text = label + ":";
            caption.SetBounds(18, y + 3, 130, 22);
            parent.Controls.Add(caption);

            TextBox box = new TextBox();
            box.SetBounds(152, y, 430, 24);
            parent.Controls.Add(box);
            y += 36;
            return box;
        }

        private static string NormalizeLocation(string location)
        {
            string value = (location ?? string.Empty).Trim();
            switch (value.ToLowerInvariant())
            {
                case "deutschland":
                    return "Germany";
                case "österreich":
                case "oesterreich":
                    return "Austria";
                case "schweiz":
                    return "Switzerland";
                case "frankreich":
                    return "France";
                case "spanien":
                    return "Spain";
                case "italien":
                    return "Italy";
                case "niederlande":
                    return "Netherlands";
                case "vereinigtes königreich":
                case "grossbritannien":
                case "großbritannien":
                    return "United Kingdom";
                case "usa":
                case "vereinigte staaten":
                    return "United States";
                case "kanada":
                    return "Canada";
                case "australien":
                    return "Australia";
                default:
                    return value;
            }
        }

        private ComboBox AddProviderField(Control parent, ref int y)
        {
            Label caption = new Label();
            caption.Text = "Provider:";
            caption.SetBounds(18, y + 3, 130, 22);
            parent.Controls.Add(caption);

            ComboBox box = new ComboBox();
            box.SetBounds(152, y, 430, 24);
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            foreach (string id in ShowtimeProviders.Ids)
            {
                box.Items.Add(ShowtimeProviders.DisplayName(id));
            }
            parent.Controls.Add(box);
            y += 36;
            return box;
        }

        private static string ProviderIdFromIndex(int index)
        {
            string[] ids = ShowtimeProviders.Ids;
            if (index < 0 || index >= ids.Length)
            {
                return ShowtimeProviders.SerpApi;
            }
            return ids[index];
        }

        private static int ProviderIndex(string id)
        {
            string[] ids = ShowtimeProviders.Ids;
            string normalized = ShowtimeProviders.Normalize(id);
            for (int i = 0; i < ids.Length; i++)
            {
                if (ids[i] == normalized)
                {
                    return i;
                }
            }
            return 0;
        }

        private string KeyForProvider(string providerId)
        {
            switch (ShowtimeProviders.Normalize(providerId))
            {
                case ShowtimeProviders.ApiCinema:
                    return apiCinemaKeyBox.Text.Trim();
                case ShowtimeProviders.ShowtimesApi:
                    return showtimesApiKeyBox.Text.Trim();
                default:
                    return apiKeyBox.Text.Trim();
            }
        }

        private void FindCinema()
        {
            string query = nameBox.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                query = queryBox.Text.Trim();
            }
            testResultLabel.ForeColor = System.Drawing.Color.DimGray;
            testResultLabel.Text = "Searching...";
            Cursor = Cursors.WaitCursor;
            try
            {
                List<CinemaCandidate> candidates = CinemaFinder.Search(query, locationBox.Text);
                if (candidates.Count == 0)
                {
                    testResultLabel.ForeColor = System.Drawing.Color.Firebrick;
                    testResultLabel.Text = "No cinema found.";
                    return;
                }
                using (CinemaSearchForm form = new CinemaSearchForm(candidates))
                {
                    if (form.ShowDialog() == DialogResult.OK && form.SelectedCandidate != null)
                    {
                        CinemaCandidate candidate = form.SelectedCandidate;
                        nameBox.Text = candidate.Name;
                        queryBox.Text = candidate.Name + " showtimes";
                        if (!string.IsNullOrEmpty(candidate.City))
                        {
                            locationBox.Text = candidate.City + ", " + candidate.Country;
                        }
                        testResultLabel.ForeColor = System.Drawing.Color.ForestGreen;
                        testResultLabel.Text = candidate.Description;
                    }
                }
            }
            catch (Exception ex)
            {
                testResultLabel.ForeColor = System.Drawing.Color.Firebrick;
                testResultLabel.Text = ex.Message;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void TestCinema()
        {
            ApplyFields();
            if (currentIndex < 0 || currentIndex >= cinemas.Count)
            {
                return;
            }
            CinemaConfig cinema = cinemas[currentIndex];
            string providerId = ShowtimeProviders.Normalize(cinema.Provider);
            string key = KeyForProvider(providerId);
            testResultLabel.ForeColor = System.Drawing.Color.DimGray;
            testResultLabel.Text = "Testing...";
            Cursor = Cursors.WaitCursor;
            try
            {
                CinemaSchedule schedule = ShowtimeProviders.Create(providerId).Fetch(cinema, key);
                if (!string.IsNullOrEmpty(schedule.Error))
                {
                    testResultLabel.ForeColor = System.Drawing.Color.Firebrick;
                    testResultLabel.Text = schedule.Error;
                }
                else
                {
                    testResultLabel.ForeColor = System.Drawing.Color.ForestGreen;
                    string result = schedule.Days.Count + " days, " + schedule.MovieCount + " movies";
                    if (providerId == ShowtimeProviders.SerpApi)
                    {
                        ApiUsageInfo usage = new SerpApiClient().GetUsage(key);
                        if (!string.IsNullOrEmpty(usage.Summary) && usage.Summary != "n/a")
                        {
                            result += " | " + usage.Summary;
                        }
                    }
                    testResultLabel.Text = result;
                }
            }
            catch (Exception ex)
            {
                testResultLabel.ForeColor = System.Drawing.Color.Firebrick;
                testResultLabel.Text = ex.Message;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private ComboBox AddLocationField(Control parent, ref int y)
        {
            Label caption = new Label();
            caption.Text = "Location (English):";
            caption.SetBounds(18, y + 3, 130, 22);
            parent.Controls.Add(caption);

            ComboBox box = new ComboBox();
            box.SetBounds(152, y, 430, 24);
            box.DropDownStyle = ComboBoxStyle.DropDown;
            box.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            box.AutoCompleteSource = AutoCompleteSource.ListItems;
            foreach (string location in KnownLocations)
            {
                box.Items.Add(location);
            }
            parent.Controls.Add(box);
            y += 36;
            return box;
        }

        private void RefreshList()
        {
            loading = true;
            int selected = cinemaList.SelectedIndex;
            cinemaList.Items.Clear();
            foreach (CinemaConfig cinema in cinemas)
            {
                cinemaList.Items.Add(cinema.DisplayName);
            }
            if (selected >= 0 && selected < cinemaList.Items.Count)
            {
                cinemaList.SelectedIndex = selected;
            }
            loading = false;
        }

        private void OnCinemaSelected()
        {
            if (loading)
            {
                return;
            }
            currentIndex = cinemaList.SelectedIndex;
            if (currentIndex < 0 || currentIndex >= cinemas.Count)
            {
                return;
            }
            CinemaConfig cinema = cinemas[currentIndex];
            labelBox.Text = cinema.Label ?? string.Empty;
            nameBox.Text = cinema.Name ?? string.Empty;
            providerBox.SelectedIndex = ProviderIndex(cinema.Provider);
            queryBox.Text = cinema.Query ?? string.Empty;
            locationBox.Text = cinema.Location ?? string.Empty;
            glBox.Text = cinema.Gl ?? string.Empty;
            hlBox.Text = cinema.Hl ?? string.Empty;
        }

        private void AddCinema()
        {
            CinemaConfig cinema = new CinemaConfig();
            cinema.Label = "New cinema";
            cinema.Name = "Cinema name";
            cinema.Provider = ShowtimeProviders.SerpApi;
            cinema.Query = "Cinema name showtimes";
            cinema.Location = "Germany";
            cinema.Gl = "de";
            cinema.Hl = "de";
            cinemas.Add(cinema);
            RefreshList();
            cinemaList.SelectedIndex = cinemas.Count - 1;
        }

        private void RemoveCinema()
        {
            int index = cinemaList.SelectedIndex;
            if (index < 0 || index >= cinemas.Count)
            {
                return;
            }
            cinemas.RemoveAt(index);
            currentIndex = -1;
            RefreshList();
            if (cinemas.Count > 0)
            {
                cinemaList.SelectedIndex = Math.Min(index, cinemas.Count - 1);
            }
        }

        private void ApplyFields()
        {
            if (currentIndex < 0 || currentIndex >= cinemas.Count)
            {
                return;
            }
            CinemaConfig cinema = cinemas[currentIndex];
            cinema.Label = labelBox.Text.Trim();
            cinema.Name = nameBox.Text.Trim();
            cinema.Provider = ProviderIdFromIndex(providerBox.SelectedIndex);
            cinema.Query = queryBox.Text.Trim();
            cinema.Location = NormalizeLocation(locationBox.Text);
            cinema.Gl = glBox.Text.Trim();
            cinema.Hl = hlBox.Text.Trim();
            RefreshList();
            cinemaList.SelectedIndex = currentIndex;
        }

        private void SaveAndClose()
        {
            ApplyFields();
            settings.SetProviderKey(ShowtimeProviders.SerpApi, apiKeyBox.Text.Trim());
            settings.SetProviderKey(ShowtimeProviders.ApiCinema, apiCinemaKeyBox.Text.Trim());
            settings.SetProviderKey(ShowtimeProviders.ShowtimesApi, showtimesApiKeyBox.Text.Trim());
            settings.TmdbApiKey = tmdbKeyBox.Text.Trim();
            settings.OmdbApiKey = omdbKeyBox.Text.Trim();
            settings.FanartApiKey = fanartKeyBox.Text.Trim();
            settings.RefreshMinutes = (int)refreshBox.Value;
            settings.TrailerPlayer = trailerBox.SelectedIndex == 2
                ? TrailerPlayback.Trailers
                : (trailerBox.SelectedIndex == 1 ? TrailerPlayback.OnlineVideos : TrailerPlayback.Browser);
            settings.Cinemas = cinemas;
            settings.Save();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
