using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Inventory_System_STI
{
    public partial class ReportIssue : Form
    {
        public ReportIssue()
        {
            InitializeComponent();

            tbEIDIR.ReadOnly = true;
            tbEIDIR.TabStop = false;
            tbEIDIR.BackColor = Color.Gainsboro;
            tbEIDIR.ForeColor = Color.Black;

            cbENIR.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLOCIR.DropDownStyle = ComboBoxStyle.DropDownList;
            cbISSUETYPE.DropDownStyle = ComboBoxStyle.DropDownList;
            cbReporter.DropDownStyle = ComboBoxStyle.DropDown;

            cbISSUETYPE.Items.AddRange(new object[]
            {
                "Hardware Damage",
                "Software / System Error",
                "Missing Parts / Accessories",
                "Wear and Tear",
                "Power / Electrical Issue",
                "Other"
            });
            cbISSUETYPE.SelectedIndex = 0;

            dateIR.Value = DateTime.Today;

            cbENIR.SelectedIndexChanged += CbENIR_SelectedIndexChanged;

            Database.DataChanged += OnDatabaseDataChanged;
            Load += (s, e) => LoadFormLookups();
            FormClosed += (s, e) => Database.DataChanged -= OnDatabaseDataChanged;
        }

        private void OnDatabaseDataChanged()
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(LoadFormLookups));
                return;
            }

            LoadFormLookups();
        }

        private void LoadFormLookups()
        {
            try
            {
                int? prevEquipId = null;
                if (cbENIR.SelectedValue != null && int.TryParse(cbENIR.SelectedValue.ToString(), out int eqId))
                    prevEquipId = eqId;

                DataTable locations = Database.Query("SELECT LocationID, LocationName FROM Locations ORDER BY LocationName");
                cbLOCIR.DataSource = null;
                cbLOCIR.DisplayMember = "LocationName";
                cbLOCIR.ValueMember = "LocationID";
                cbLOCIR.DataSource = locations;
                cbLOCIR.SelectedIndex = locations.Rows.Count > 0 ? 0 : -1;

                DataTable equipment = Database.Query("SELECT EquipmentID, EquipmentName, LocationID FROM Equipment ORDER BY EquipmentName");
                cbENIR.SelectedIndexChanged -= CbENIR_SelectedIndexChanged;
                cbENIR.DataSource = null;
                cbENIR.DisplayMember = "EquipmentName";
                cbENIR.ValueMember = "EquipmentID";
                cbENIR.DataSource = equipment;

                if (prevEquipId.HasValue)
                    cbENIR.SelectedValue = prevEquipId.Value;

                if (cbENIR.SelectedIndex < 0 && equipment.Rows.Count > 0)
                    cbENIR.SelectedIndex = 0;

                cbENIR.SelectedIndexChanged += CbENIR_SelectedIndexChanged;
                SyncSelectedEquipmentDetails();

                string currentReporter = cbReporter.Text;
                DataTable reporters = Database.Query(
                    "SELECT DISTINCT FullName AS ReporterName FROM Borrowers " +
                    "UNION " +
                    "SELECT DISTINCT IssuedTo AS ReporterName FROM IssuedEquipment " +
                    "UNION " +
                    "SELECT DISTINCT ReportedBy AS ReporterName FROM DamageReports " +
                    "ORDER BY ReporterName");
                cbReporter.DataSource = null;
                cbReporter.DisplayMember = "ReporterName";
                cbReporter.ValueMember = "ReporterName";
                cbReporter.DataSource = reporters;
                cbReporter.Text = currentReporter;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Report Issue", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CbENIR_SelectedIndexChanged(object? sender, EventArgs e)
        {
            SyncSelectedEquipmentDetails();
        }

        private void SyncSelectedEquipmentDetails()
        {
            if (cbENIR.SelectedItem is DataRowView row)
            {
                int equipmentId = Convert.ToInt32(row["EquipmentID"]);
                tbEIDIR.Text = equipmentId.ToString();

                if (row["LocationID"] != DBNull.Value && cbLOCIR.DataSource != null)
                {
                    cbLOCIR.SelectedValue = Convert.ToInt32(row["LocationID"]);
                }
            }
            else
            {
                tbEIDIR.Clear();
            }
        }

        private void btnSUBMIT_Click(object sender, EventArgs e)
        {
            if (cbENIR.SelectedItem is not DataRowView selectedEquipment || !int.TryParse(tbEIDIR.Text, out int equipmentId))
            {
                MessageBox.Show("Please select a valid equipment record.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbENIR.Focus();
                return;
            }

            if (dateIR.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Date Reported cannot be in the future.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateIR.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cbReporter.Text))
            {
                MessageBox.Show("Please select or enter the name of the person reporting the issue.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbReporter.Focus();
                return;
            }

            if (cbLOCIR.SelectedValue == null || !int.TryParse(cbLOCIR.SelectedValue.ToString(), out int locationId))
            {
                MessageBox.Show("Please select a valid Location.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbLOCIR.Focus();
                return;
            }

            if (cbISSUETYPE.SelectedItem == null)
            {
                MessageBox.Show("Please select an Issue Type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbISSUETYPE.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(ISSUEDESCRIPT.Text))
            {
                MessageBox.Show("Please enter a detailed Issue Description.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ISSUEDESCRIPT.Focus();
                return;
            }

            try
            {
                int reportId = Database.ProcedureScalarInt("sp_AddDamageReport",
                    new SqlParameter("@EquipmentID", equipmentId),
                    new SqlParameter("@LocationID", locationId),
                    new SqlParameter("@ReportedBy", cbReporter.Text.Trim()),
                    new SqlParameter("@DateReported", dateIR.Value.Date),
                    new SqlParameter("@IssueType", cbISSUETYPE.SelectedItem.ToString()),
                    new SqlParameter("@IssueDescription", ISSUEDESCRIPT.Text.Trim()));

                MessageBox.Show($"Issue report submitted successfully (Damage Report ID: {reportId}).", "Report Issue", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ISSUEDESCRIPT.Clear();
                cbReporter.Text = "";
                cbISSUETYPE.SelectedIndex = 0;
                dateIR.Value = DateTime.Today;
                LoadFormLookups();
                Database.NotifyDataChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Report Issue", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCANCELIR_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
