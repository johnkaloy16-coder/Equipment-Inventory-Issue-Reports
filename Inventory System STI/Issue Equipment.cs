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
    public partial class Issue_Equipment : Form
    {
        public Issue_Equipment()
        {
            InitializeComponent();

            cbAVAILE.DropDownStyle = ComboBoxStyle.DropDownList;
            cbAVAILE.SelectedIndexChanged += cbAVAILE_SelectedIndexChanged;
            Load += (s, e) => LoadAvailable();
        }

        private void LoadAvailable()
        {
            try
            {
                DataTable table = Database.Query("SELECT EquipmentID, EquipmentName, AvailableStock FROM vw_AvailableEquipment ORDER BY EquipmentName");
                table.Columns.Add("DisplayText", typeof(string), "EquipmentID + ' - ' + EquipmentName");

                cbAVAILE.DataSource = null;
                cbAVAILE.DisplayMember = "DisplayText";
                cbAVAILE.ValueMember = "EquipmentID";
                cbAVAILE.DataSource = table;
                cbAVAILE.SelectedIndex = table.Rows.Count > 0 ? 0 : -1;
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
                MessageBox.Show("Select an equipment to issue.", "Issue Equipment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(tbISSUEDTO.Text) || string.IsNullOrWhiteSpace(tbSTUEMPID.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Issue Equipment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (QUANTITYISSUE.Value < 1)
            {
                MessageBox.Show("Quantity must be at least 1.", "Issue Equipment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (RETURNDATE.Value.Date < ISSUEDATE.Value.Date)
            {
                MessageBox.Show("Expected return date cannot be earlier than the issue date.", "Issue Equipment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Database.Procedure("sp_IssueEquipment",
                    new SqlParameter("@EquipmentID", Convert.ToString(item["EquipmentID"])),
                    new SqlParameter("@IssuedTo", tbISSUEDTO.Text.Trim()),
                    new SqlParameter("@BorrowerID", tbSTUEMPID.Text.Trim()),
                    new SqlParameter("@Quantity", (int)QUANTITYISSUE.Value),
                    new SqlParameter("@IssueDate", ISSUEDATE.Value.Date),
                    new SqlParameter("@ExpectedReturnDate", RETURNDATE.Value.Date));

                MessageBox.Show("Equipment issued successfully.", "Issue Equipment", MessageBoxButtons.OK, MessageBoxIcon.Information);

                tbISSUEDTO.Clear();
                tbSTUEMPID.Clear();
                ISSUEDATE.Value = DateTime.Today;
                RETURNDATE.Value = DateTime.Today;
                LoadAvailable();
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
