using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ShowTimes
{
    internal sealed class CinemaSearchForm : Form
    {
        private readonly ListBox resultList;
        private readonly List<CinemaCandidate> candidates;

        public CinemaCandidate SelectedCandidate { get; private set; }

        public CinemaSearchForm(List<CinemaCandidate> candidates)
        {
            this.candidates = candidates ?? new List<CinemaCandidate>();
            Text = "Find cinema";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(640, 380);

            Label hint = new Label();
            hint.Text = "OpenStreetMap/Nominatim results. Choose a cinema.";
            hint.SetBounds(12, 10, 610, 22);
            Controls.Add(hint);

            resultList = new ListBox();
            resultList.SetBounds(12, 38, 616, 280);
            resultList.DoubleClick += delegate { AcceptSelection(); };
            foreach (CinemaCandidate candidate in this.candidates)
            {
                resultList.Items.Add(candidate.Description);
            }
            Controls.Add(resultList);

            Button okButton = new Button();
            okButton.Text = "OK";
            okButton.SetBounds(456, 334, 80, 28);
            okButton.Click += delegate { AcceptSelection(); };
            Controls.Add(okButton);

            Button cancelButton = new Button();
            cancelButton.Text = "Cancel";
            cancelButton.SetBounds(548, 334, 80, 28);
            cancelButton.DialogResult = DialogResult.Cancel;
            Controls.Add(cancelButton);

            AcceptButton = okButton;
            CancelButton = cancelButton;
            if (this.candidates.Count > 0)
            {
                resultList.SelectedIndex = 0;
            }
        }

        private void AcceptSelection()
        {
            int index = resultList.SelectedIndex;
            if (index < 0 || index >= candidates.Count)
            {
                return;
            }
            SelectedCandidate = candidates[index];
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
