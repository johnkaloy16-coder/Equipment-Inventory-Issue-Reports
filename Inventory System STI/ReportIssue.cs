using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Inventory_System_STI
{
    public partial class ReportIssue : Form
    {
        public ReportIssue()
        {
            InitializeComponent();
        }

        private void btnSUBMIT_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbEIDIR.Text) ||
                string.IsNullOrWhiteSpace(tbENIR.Text) ||
                string.IsNullOrWhiteSpace(NameofReporter.Text) ||
                string.IsNullOrWhiteSpace(cbLOCIR.Text) ||
                string.IsNullOrWhiteSpace(cbISSUETYPE.Text) ||
                string.IsNullOrWhiteSpace(ISSUEDESCRIPT.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Report Issue", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var report = new ReportedIssue
            {
                EquipmentId = tbEIDIR.Text.Trim(),
                EquipmentName = tbENIR.Text.Trim(),
                DateReported = dateIR.Value.Date,
                ReportedBy = NameofReporter.Text.Trim(),
                Location = cbLOCIR.Text.Trim(),
                IssueType = cbISSUETYPE.Text.Trim(),
                IssueDescription = ISSUEDESCRIPT.Text.Trim()
            };

            try
            {
<<<<<<< Updated upstream
                ReportedIssueStore.Save(report);
                MessageBox.Show("Issue report submitted successfully.", "Report Issue", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
=======
                ReportedIssueStore.Save(new ReportedIssue
                {
                    EquipmentID = equipmentId,
                    EquipmentName = Convert.ToString(selectedEquipment["EquipmentName"]) ?? string.Empty,
                    DateReported = dateIR.Value.Date,
                    ReportedBy = cbReporter.Text.Trim(),
                    Location = cbLOCIR.Text.Trim(),
                    IssueType = cbISSUETYPE.SelectedItem.ToString() ?? string.Empty,
                    IssueDescription = ISSUEDESCRIPT.Text.Trim()
                });

                MessageBox.Show("Issue report submitted successfully.", "Report Issue", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ISSUEDESCRIPT.Clear();
                cbReporter.Text = "";
                cbISSUETYPE.SelectedIndex = 0;
                dateIR.Value = DateTime.Today;
                LoadFormLookups();
                Database.NotifyDataChanged();
>>>>>>> Stashed changes
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Could not submit issue report", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCANCELIR_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
