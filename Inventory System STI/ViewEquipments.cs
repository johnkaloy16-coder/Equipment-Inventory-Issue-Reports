using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Inventory_System_STI
{
    public partial class ViewEquipments : Form
    {
        public ViewEquipments()
        {
            InitializeComponent();
            RoundButton(btnUPDATE);
            RoundButton(btnClose);
            RoundButton(btnDELETE);

            dgvEquipments.AutoGenerateColumns = false;
            dgvEquipments.AllowUserToAddRows = false;
            dgvEquipments.AllowUserToDeleteRows = false;
            dgvEquipments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipments.MultiSelect = false;
            EquipmentID.DataPropertyName = "EquipmentID";
            EquipmentName.DataPropertyName = "EquipmentName";
            Category.DataPropertyName = "Category";
            Location.DataPropertyName = "Location";
            Quantity.DataPropertyName = "Quantity";
            Condition.DataPropertyName = "Condition";
            DateAcquired.DataPropertyName = "DateAcquired";
            Status.DataPropertyName = "Status";
            EquipmentID.ReadOnly = true;
            DateAcquired.DefaultCellStyle.Format = "yyyy-MM-dd";

            Load += (s, e) => LoadEquipments();
        }

        private void LoadEquipments()
        {
            try
            {
                dgvEquipments.DataSource = Database.Query("SELECT * FROM vw_EquipmentRecords ORDER BY EquipmentID");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "View Equipments", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void RoundButton(Button btn)
        {
            int radius = 20;

            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, btn.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            btn.Region = new Region(path);
        }


        private void btnUPDATE_Click(object sender, EventArgs e)
        {
            dgvEquipments.EndEdit();

            DataGridViewRow? row = dgvEquipments.CurrentRow;
            if (row == null)
            {
                MessageBox.Show("Select an equipment to update.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string id = Convert.ToString(row.Cells[EquipmentID.Index].Value) ?? "";
                string name = Convert.ToString(row.Cells[EquipmentName.Index].Value) ?? "";
                string category = Convert.ToString(row.Cells[Category.Index].Value) ?? "";
                string? location = Convert.ToString(row.Cells[Location.Index].Value);
                int quantity = Convert.ToInt32(row.Cells[Quantity.Index].Value);
                string condition = Convert.ToString(row.Cells[Condition.Index].Value) ?? "";
                DateTime dateAcquired = Convert.ToDateTime(row.Cells[DateAcquired.Index].Value);
                string status = Convert.ToString(row.Cells[Status.Index].Value) ?? "";

                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(category) ||
                    string.IsNullOrWhiteSpace(condition) || string.IsNullOrWhiteSpace(status) || quantity < 0)
                {
                    MessageBox.Show("Please check the values of the selected equipment.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Database.Procedure("sp_UpdateEquipment",
                    new SqlParameter("@EquipmentID", id),
                    new SqlParameter("@EquipmentName", name.Trim()),
                    new SqlParameter("@Category", category.Trim()),
                    new SqlParameter("@Location", Database.DbValue(location)),
                    new SqlParameter("@Quantity", quantity),
                    new SqlParameter("@Condition", condition.Trim()),
                    new SqlParameter("@DateAcquired", dateAcquired.Date),
                    new SqlParameter("@Status", status.Trim()));

                MessageBox.Show("Equipment updated successfully.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEquipments();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Update", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }

        private void btnDELETE_Click(object sender, EventArgs e)
        {
            DataGridViewRow? row = dgvEquipments.CurrentRow;
            if (row == null)
            {
                MessageBox.Show("Select an equipment to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string id = Convert.ToString(row.Cells[EquipmentID.Index].Value) ?? "";
            string name = Convert.ToString(row.Cells[EquipmentName.Index].Value) ?? "";

            DialogResult confirm = MessageBox.Show("Delete " + name + " (" + id + ")?", "Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                Database.Procedure("sp_DeleteEquipment", new SqlParameter("@EquipmentID", id));
                LoadEquipments();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("This equipment has issue records and cannot be deleted.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
