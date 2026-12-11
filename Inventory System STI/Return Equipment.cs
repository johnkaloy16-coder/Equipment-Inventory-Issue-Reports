using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Inventory_System_STI
{
    public partial class Return_Equipment : Form
    {
        public Return_Equipment()
        {
            InitializeComponent();

            cbCONDI.Items.AddRange(new object[] { "Good", "Damaged" });
            cbCONDI.SelectedIndex = 0;
        }

        private void btnRRETURN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbNAME.Text) ||
                string.IsNullOrWhiteSpace(tbEQUIPMENT.Text) ||
                string.IsNullOrWhiteSpace(cbCONDI.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Return Equipment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable pending = Database.Query(
                    "SELECT TOP 1 IssueID FROM vw_PendingReturns WHERE Name = @Name AND Equipment = @Equipment ORDER BY IssueDate, IssueID",
                    new SqlParameter("@Name", tbNAME.Text.Trim()),
                    new SqlParameter("@Equipment", tbEQUIPMENT.Text.Trim()));

                if (pending.Rows.Count == 0)
                {
                    MessageBox.Show("No pending issued equipment found for that name and equipment.", "Return Equipment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Database.Procedure("sp_ReturnEquipment",
                    new SqlParameter("@IssueID", Convert.ToInt32(pending.Rows[0]["IssueID"])),
                    new SqlParameter("@Condition", cbCONDI.Text.Trim()),
                    new SqlParameter("@ReturnDate", dateRETURNEQUIP.Value.Date));

                MessageBox.Show("Equipment returned successfully.", "Return Equipment", MessageBoxButtons.OK, MessageBoxIcon.Information);

                tbNAME.Clear();
                tbEQUIPMENT.Clear();
                cbCONDI.SelectedIndex = 0;
                dateRETURNEQUIP.Value = DateTime.Today;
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
