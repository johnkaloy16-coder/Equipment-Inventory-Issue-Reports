using System;
using System.Data;
using System.Windows.Forms;

namespace Inventory_System_STI
{
    public partial class ISSUE_REPORT : Form
    {
        public ISSUE_REPORT()
        {
            InitializeComponent();

            dataISSUEREPORT.AutoGenerateColumns = false;
            dataISSUEREPORT.AllowUserToAddRows = false;
            dataISSUEREPORT.AllowUserToDeleteRows = false;
            dataISSUEREPORT.ReadOnly = true;
            dataISSUEREPORT.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            EQUIPMENT1.DataPropertyName = "Equipment";
            BORROWER.DataPropertyName = "Name";
            STATUS.DataPropertyName = "DisplayStatus";

            Database.DataChanged += OnDatabaseDataChanged;
            Activated += (s, e) => LoadIssueReport();
            Load += (s, e) => LoadIssueReport();
            FormClosed += (s, e) => Database.DataChanged -= OnDatabaseDataChanged;
        }

        private void OnDatabaseDataChanged()
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(LoadIssueReport));
                return;
            }

            LoadIssueReport();
        }

        private void LoadIssueReport()
        {
            try
            {
                DataTable transactions = Database.Query(
                    "SELECT IssueID, EquipmentID, Equipment, Name, BorrowerID, Quantity, IssueDate, ExpectedReturnDate, DisplayStatus " +
                    "FROM vw_IssueTransactions ORDER BY IssueDate DESC, IssueID DESC");
                dataISSUEREPORT.DataSource = transactions;

                DataTable summary = Database.Query("SELECT * FROM vw_IssueReportSummary");
                if (summary.Rows.Count > 0)
                {
                    DataRow r = summary.Rows[0];
                    label5.Text = Convert.ToString(r["TotalIssued"] == DBNull.Value ? 0 : r["TotalIssued"]);
                    label6.Text = Convert.ToString(r["Returned"] == DBNull.Value ? 0 : r["Returned"]);
                    label7.Text = Convert.ToString(r["Overdue"] == DBNull.Value ? 0 : r["Overdue"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Issue Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIRCLOSE_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
