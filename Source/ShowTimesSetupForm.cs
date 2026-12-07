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
        private readonly TextBox labelBox;
        private readonly TextBox nameBox;
        private readonly TextBox queryBox;
        private readonly ComboBox locationBox;
        private readonly TextBox glBox;
        private readonly TextBox hlBox;
        private readonly NumericUpDown refreshBox;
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
            ClientSize = new Size(900, 620);

            Label apiLabel = new Label();
            apiLabel.Text = "SerpApi key:";
            apiLabel.SetBounds(14, 14, 90, 22);
            Controls.Add(apiLabel);

            apiKeyBox = new TextBox();
            apiKeyBox.SetBounds(108, 12, 500, 24);
            apiKeyBox.UseSystemPasswordChar = true;
            apiKeyBox.Text = this.settings.ApiKey ?? string.Empty;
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

            GroupBox cinemasGroup = new GroupBox();
            cinemasGroup.Text = "Cinemas";
            cinemasGroup.SetBounds(14, 82, 250, 480);
            Controls.Add(cinemasGroup);

            cinemaList = new ListBox();
            cinemaList.SetBounds(12, 24, 226, 392);
            cinemaList.SelectedIndexChanged += delegate { OnCinemaSelected(); };
            cinemasGroup.Controls.Add(cinemaList);

            Button addButton = new Button();
            addButton.Text = "Add";
            addButton.SetBounds(12, 432, 70, 28);
            addButton.Click += delegate { AddCinema(); };
            cinemasGroup.Controls.Add(addButton);

            Button removeButton = new Button();
            removeButton.Text = "Remove";
            removeButton.SetBounds(88, 432, 70, 28);
            removeButton.Click += delegate { RemoveCinema(); };
            cinemasGroup.Controls.Add(removeButton);

            Button updateButton = new Button();
            updateButton.Text = "Apply";
            updateButton.SetBounds(164, 432, 74, 28);
            updateButton.Click += delegate { ApplyFields(); };
            cinemasGroup.Controls.Add(updateButton);

            GroupBox editorGroup = new GroupBox();
            editorGroup.Text = "Selected cinema";
            editorGroup.SetBounds(280, 82, 606, 480);
            Controls.Add(editorGroup);

            int y = 30;
            labelBox = AddField(editorGroup, "Label", ref y);
            nameBox = AddField(editorGroup, "Cinema name", ref y);
            queryBox = AddField(editorGroup, "SerpApi query", ref y);
            locationBox = AddLocationField(editorGroup, ref y);
            glBox = AddField(editorGroup, "Country (gl)", ref y);
            hlBox = AddField(editorGroup, "Language (hl)", ref y);

            Label hint = new Label();
            hint.Text = "Query examples:\nCinemaxX Berlin Potsdamer Platz showtimes\nOdeon Leicester Square showtimes\n\n"
                + "Broad queries such as \"movies\" or \"Kino Berlin\" return no showtimes.\n"
                + "Location: choose a supported English place or type your own.\n"
                + "Local country names such as \"Deutschland\" are not supported.";
            hint.SetBounds(18, 300, 570, 100);
            editorGroup.Controls.Add(hint);

            Button saveButton = new Button();
            saveButton.Text = "Save";
            saveButton.SetBounds(690, 580, 90, 30);
            saveButton.Click += delegate { SaveAndClose(); };
            Controls.Add(saveButton);

            Button cancelButton = new Button();
            cancelButton.Text = "Cancel";
            cancelButton.SetBounds(790, 580, 90, 30);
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
            cinema.Query = "Cinema name showtimes";
            cinema.Location = "Germany";
            cinema.Gl = "de";
            cinema.Hl = "en";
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
            settings.ApiKey = apiKeyBox.Text.Trim();
            settings.TmdbApiKey = tmdbKeyBox.Text.Trim();
            settings.RefreshMinutes = (int)refreshBox.Value;
            settings.Cinemas = cinemas;
            settings.Save();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
