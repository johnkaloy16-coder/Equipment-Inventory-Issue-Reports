using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Inventory_System_STI
{
    public partial class Return_Equipment : Form
    {
        private DataTable? _pendingTable;

        public Return_Equipment()
        {
            InitializeComponent();

            cbNAME.DropDownStyle = ComboBoxStyle.DropDownList;
            cbEQUIPMENT.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCONDI.DropDownStyle = ComboBoxStyle.DropDownList;

            cbCONDI.Items.AddRange(new object[] { "Good", "Damaged" });
            cbCONDI.SelectedIndex = 0;

            dateRETURNEQUIP.Value = DateTime.Today;

            cbNAME.SelectedIndexChanged += CbNAME_SelectedIndexChanged;

            Database.DataChanged += OnDatabaseDataChanged;
            Load += (s, e) => LoadPendingReturns();
            FormClosed += (s, e) => Database.DataChanged -= OnDatabaseDataChanged;
        }

        private void OnDatabaseDataChanged()
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(LoadPendingReturns));
                return;
            }

            LoadPendingReturns();
        }

        private void LoadPendingReturns()
        {
            try
            {
                _pendingTable = Database.Query(
                    "SELECT IssueID, EquipmentID, BorrowerID, Name, Equipment, Quantity, IssueDate, ExpectedReturnDate " +
                    "FROM vw_PendingReturns ORDER BY Name, IssueDate, IssueID");

                DataTable borrowers = _pendingTable.DefaultView.ToTable(true, "Name");

                cbNAME.SelectedIndexChanged -= CbNAME_SelectedIndexChanged;
                cbNAME.DataSource = null;
                cbNAME.DisplayMember = "Name";
                cbNAME.ValueMember = "Name";
                cbNAME.DataSource = borrowers;
                cbNAME.SelectedIndex = borrowers.Rows.Count > 0 ? 0 : -1;
                cbNAME.SelectedIndexChanged += CbNAME_SelectedIndexChanged;

                FilterEquipmentForSelectedBorrower();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Return Equipment", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CbNAME_SelectedIndexChanged(object? sender, EventArgs e)
        {
            FilterEquipmentForSelectedBorrower();
        }

        private void FilterEquipmentForSelectedBorrower()
        {
            if (_pendingTable == null || cbNAME.SelectedValue == null)
            {
                cbEQUIPMENT.DataSource = null;
                return;
            }

            string selectedBorrower = cbNAME.SelectedValue.ToString() ?? "";
            DataView view = new DataView(_pendingTable)
            {
                RowFilter = $"Name = '{selectedBorrower.Replace("'", "''")}'"
            };

            DataTable filtered = view.ToTable();
            filtered.Columns.Add("DisplayText", typeof(string),
                "'#' + Convert(IssueID, 'System.String') + ' - ' + Equipment + ' (Qty: ' + Convert(Quantity, 'System.String') + ')'");

            cbEQUIPMENT.DataSource = null;
            cbEQUIPMENT.DisplayMember = "DisplayText";
            cbEQUIPMENT.ValueMember = "IssueID";
            cbEQUIPMENT.DataSource = filtered;
            cbEQUIPMENT.SelectedIndex = filtered.Rows.Count > 0 ? 0 : -1;
        }

        private void btnRRETURN_Click(object sender, EventArgs e)
        {
            if (cbNAME.SelectedValue == null)
            {
                MessageBox.Show("There are no active borrowers with unreturned equipment.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbEQUIPMENT.SelectedItem is not DataRowView selectedIssue)
            {
                MessageBox.Show("Please select the issued equipment to return.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbEQUIPMENT.Focus();
                return;
            }

            if (cbCONDI.SelectedItem == null)
            {
                MessageBox.Show("Please select the returned condition.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbCONDI.Focus();
                return;
            }

            DateTime issueDate = Convert.ToDateTime(selectedIssue["IssueDate"]).Date;
            if (dateRETURNEQUIP.Value.Date < issueDate)
            {
                MessageBox.Show($"Return Date cannot be earlier than the Issue Date ({issueDate:yyyy-MM-dd}).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateRETURNEQUIP.Focus();
                return;
            }

            try
            {
                int issueId = Convert.ToInt32(selectedIssue["IssueID"]);
                int returnId = Database.ProcedureScalarInt("sp_ReturnEquipment",
                    new SqlParameter("@IssueID", issueId),
                    new SqlParameter("@Condition", cbCONDI.SelectedItem.ToString()),
                    new SqlParameter("@ReturnDate", dateRETURNEQUIP.Value.Date));

                MessageBox.Show($"Equipment returned successfully (Return ID: {returnId}).", "Return Equipment", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cbCONDI.SelectedIndex = 0;
                dateRETURNEQUIP.Value = DateTime.Today;
                LoadPendingReturns();
                Database.NotifyDataChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Return Equipment", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
