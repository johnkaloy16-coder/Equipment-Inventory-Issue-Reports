using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Inventory_System_STI
{
    public partial class Issue_Equipment : Form
    {
        private readonly Dictionary<string, string> _nameToBorrowerId = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> _borrowerIdToName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private bool _syncingBorrower;

        public Issue_Equipment()
        {
            InitializeComponent();

            cbAVAILE.DropDownStyle = ComboBoxStyle.DropDownList;
            cbAVAILE.SelectedIndexChanged += cbAVAILE_SelectedIndexChanged;

            tbISSUEDTO.PlaceholderText = "e.g., Juan Dela Cruz";
            tbSTUEMPID.PlaceholderText = "e.g., 02000123456 or EMP-001";

            tbISSUEDTO.TextChanged += TbISSUEDTO_TextChanged;
            tbSTUEMPID.TextChanged += TbSTUEMPID_TextChanged;

            QUANTITYISSUE.DecimalPlaces = 0;
            ISSUEDATE.Value = DateTime.Today;
            RETURNDATE.Value = DateTime.Today.AddDays(1);

            Database.DataChanged += OnDatabaseDataChanged;
            Load += (s, e) => RefreshFormLookups();
            FormClosed += (s, e) => Database.DataChanged -= OnDatabaseDataChanged;
        }

        private void OnDatabaseDataChanged()
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(RefreshFormLookups));
                return;
            }

            RefreshFormLookups();
        }

        private void RefreshFormLookups()
        {
            LoadAvailable();
            LoadBorrowers();
        }

        private void LoadBorrowers()
        {
            try
            {
                DataTable borrowers = Database.Query(
                    "SELECT StudentEmployeeID, FullName FROM Borrowers " +
                    "UNION " +
                    "SELECT DISTINCT BorrowerID AS StudentEmployeeID, IssuedTo AS FullName FROM IssuedEquipment");

                _nameToBorrowerId.Clear();
                _borrowerIdToName.Clear();

                AutoCompleteStringCollection nameSource = new AutoCompleteStringCollection();
                AutoCompleteStringCollection idSource = new AutoCompleteStringCollection();

                foreach (DataRow row in borrowers.Rows)
                {
                    string id = Convert.ToString(row["StudentEmployeeID"])?.Trim() ?? "";
                    string name = Convert.ToString(row["FullName"])?.Trim() ?? "";

                    if (!string.IsNullOrEmpty(name))
                    {
                        nameSource.Add(name);
                        if (!string.IsNullOrEmpty(id) && !_nameToBorrowerId.ContainsKey(name))
                            _nameToBorrowerId[name] = id;
                    }

                    if (!string.IsNullOrEmpty(id))
                    {
                        idSource.Add(id);
                        if (!string.IsNullOrEmpty(name) && !_borrowerIdToName.ContainsKey(id))
                            _borrowerIdToName[id] = name;
                    }
                }

                tbISSUEDTO.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                tbISSUEDTO.AutoCompleteSource = AutoCompleteSource.CustomSource;
                tbISSUEDTO.AutoCompleteCustomSource = nameSource;

                tbSTUEMPID.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                tbSTUEMPID.AutoCompleteSource = AutoCompleteSource.CustomSource;
                tbSTUEMPID.AutoCompleteCustomSource = idSource;
            }
            catch
            {
            }
        }

        private void TbISSUEDTO_TextChanged(object? sender, EventArgs e)
        {
            if (_syncingBorrower)
                return;

            string key = tbISSUEDTO.Text.Trim();
            if (_nameToBorrowerId.TryGetValue(key, out string? existingId))
            {
                _syncingBorrower = true;
                tbSTUEMPID.Text = existingId;
                _syncingBorrower = false;
            }
        }

        private void TbSTUEMPID_TextChanged(object? sender, EventArgs e)
        {
            if (_syncingBorrower)
                return;

            string key = tbSTUEMPID.Text.Trim();
            if (_borrowerIdToName.TryGetValue(key, out string? existingName))
            {
                _syncingBorrower = true;
                tbISSUEDTO.Text = existingName;
                _syncingBorrower = false;
            }
        }

        private void LoadAvailable()
        {
            try
            {
                int? previousSelectedId = null;
                if (cbAVAILE.SelectedValue != null && int.TryParse(cbAVAILE.SelectedValue.ToString(), out int prevId))
                    previousSelectedId = prevId;

                DataTable table = Database.Query("SELECT EquipmentID, EquipmentName, AvailableStock FROM vw_AvailableEquipment ORDER BY EquipmentName");
                table.Columns.Add("DisplayText", typeof(string), "Convert(EquipmentID, 'System.String') + ' - ' + EquipmentName");

                cbAVAILE.DataSource = null;
                cbAVAILE.DisplayMember = "DisplayText";
                cbAVAILE.ValueMember = "EquipmentID";
                cbAVAILE.DataSource = table;

                if (previousSelectedId.HasValue)
                {
                    cbAVAILE.SelectedValue = previousSelectedId.Value;
                }

                if (cbAVAILE.SelectedIndex < 0 && table.Rows.Count > 0)
                {
                    cbAVAILE.SelectedIndex = 0;
                }

                UpdateStock();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Issue Equipment", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbAVAILE_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateStock();
        }

        private void UpdateStock()
        {
            if (cbAVAILE.SelectedItem is DataRowView item)
            {
                int stock = Convert.ToInt32(item["AvailableStock"]);
                label3.Text = "Available Stock: " + stock;
                QUANTITYISSUE.Maximum = stock;
                QUANTITYISSUE.Minimum = Math.Min(1, stock);
                QUANTITYISSUE.Value = QUANTITYISSUE.Minimum;
            }
            else
            {
                label3.Text = "Available Stock: 0";
                QUANTITYISSUE.Minimum = 0;
                QUANTITYISSUE.Maximum = 0;
                QUANTITYISSUE.Value = 0;
            }
        }

        private void btnII_Click(object sender, EventArgs e)
        {
            if (cbAVAILE.SelectedItem is not DataRowView item)
            {
                MessageBox.Show("Please select an available equipment item to issue.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbAVAILE.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(tbISSUEDTO.Text))
            {
                MessageBox.Show("Please enter or select the Borrower's Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbISSUEDTO.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(tbSTUEMPID.Text))
            {
                MessageBox.Show("Please enter or select the Borrower's Student/Employee ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbSTUEMPID.Focus();
                return;
            }

            if (QUANTITYISSUE.Value < 1 || QUANTITYISSUE.Value != Math.Floor(QUANTITYISSUE.Value))
            {
                MessageBox.Show("Quantity must be a whole number of at least 1.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                QUANTITYISSUE.Focus();
                return;
            }

            if (RETURNDATE.Value.Date < ISSUEDATE.Value.Date)
            {
                MessageBox.Show("Expected Return Date cannot be earlier than the Issue Date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RETURNDATE.Focus();
                return;
            }

            try
            {
                int equipmentId = Convert.ToInt32(item["EquipmentID"]);
                int newIssueId = Database.ProcedureScalarInt("sp_IssueEquipment",
                    new SqlParameter("@EquipmentID", equipmentId),
                    new SqlParameter("@IssuedTo", tbISSUEDTO.Text.Trim()),
                    new SqlParameter("@BorrowerID", tbSTUEMPID.Text.Trim()),
                    new SqlParameter("@Quantity", (int)QUANTITYISSUE.Value),
                    new SqlParameter("@IssueDate", ISSUEDATE.Value.Date),
                    new SqlParameter("@ExpectedReturnDate", RETURNDATE.Value.Date));

                MessageBox.Show($"Equipment issued successfully (Issue Transaction ID: {newIssueId}).", "Issue Equipment", MessageBoxButtons.OK, MessageBoxIcon.Information);

                tbISSUEDTO.Clear();
                tbSTUEMPID.Clear();
                ISSUEDATE.Value = DateTime.Today;
                RETURNDATE.Value = DateTime.Today.AddDays(1);
                RefreshFormLookups();
                Database.NotifyDataChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Issue Equipment", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIICANCEL_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
