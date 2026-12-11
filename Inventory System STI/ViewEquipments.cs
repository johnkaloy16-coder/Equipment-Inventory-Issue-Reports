using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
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
            Location.DataPropertyName = "LocationID";
            Quantity.DataPropertyName = "Quantity";
            Condition.DataPropertyName = "Condition";
            DateAcquired.DataPropertyName = "DateAcquired";
            Status.DataPropertyName = "Status";

            EquipmentID.ReadOnly = true;
            DateAcquired.DefaultCellStyle.Format = "yyyy-MM-dd";

            Category.Items.AddRange(new object[]
            {
                "Electronics",
                "Computers & Peripherals",
                "Audio-Visual",
                "Laboratory Equipment",
                "Tools",
                "Furniture",
                "Others"
            });

            Condition.Items.AddRange(new object[] { "Good", "Fair", "Damaged" });
            Status.Items.AddRange(new object[] { "Available", "Issued", "Damaged", "Unavailable" });

            dgvEquipments.EditingControlShowing += DgvEquipments_EditingControlShowing;
            dgvEquipments.DataError += (s, e) => { e.ThrowException = false; };

            Database.DataChanged += OnDatabaseDataChanged;
            Load += (s, e) => LoadEquipments();
            FormClosed += (s, e) => Database.DataChanged -= OnDatabaseDataChanged;
        }

        private void OnDatabaseDataChanged()
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(LoadEquipments));
                return;
            }

            // Only reload automatically when user is not actively editing a cell
            if (!dgvEquipments.IsCurrentCellInEditMode)
                LoadEquipments();
        }

        private void DgvEquipments_EditingControlShowing(object? sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox tb)
            {
                tb.KeyPress -= Quantity_KeyPress;
                if (dgvEquipments.CurrentCell != null && dgvEquipments.CurrentCell.ColumnIndex == Quantity.Index)
                {
                    tb.KeyPress += Quantity_KeyPress;
                }
            }
        }

        private void Quantity_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void LoadEquipments()
        {
            try
            {
                DataTable locations = Database.Query("SELECT LocationID, LocationName FROM Locations ORDER BY LocationName");
                Location.DisplayMember = "LocationName";
                Location.ValueMember = "LocationID";
                Location.DataSource = locations;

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

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, radius, radius, 180, 90);
                path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90);
                path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90);
                path.AddArc(0, btn.Height - radius, radius, radius, 90, 90);

                path.CloseFigure();
                Region? oldRegion = btn.Region;
                btn.Region = new Region(path);
                oldRegion?.Dispose();
            }
        }

        private void btnUPDATE_Click(object sender, EventArgs e)
        {
            dgvEquipments.EndEdit();

            DataGridViewRow? row = dgvEquipments.CurrentRow;
            if (row == null)
            {
                MessageBox.Show("Select an equipment record to update.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!int.TryParse(Convert.ToString(row.Cells[EquipmentID.Index].Value), out int id))
                {
                    MessageBox.Show("Invalid Equipment ID.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string name = Convert.ToString(row.Cells[EquipmentName.Index].Value) ?? "";
                string category = Convert.ToString(row.Cells[Category.Index].Value) ?? "";
                object? locVal = row.Cells[Location.Index].Value;
                object dbLocationId = (locVal == null || locVal == DBNull.Value) ? DBNull.Value : Convert.ToInt32(locVal);

                if (!int.TryParse(Convert.ToString(row.Cells[Quantity.Index].Value), out int quantity) || quantity < 0)
                {
                    MessageBox.Show("Quantity must be a whole number (0 or greater).", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string condition = Convert.ToString(row.Cells[Condition.Index].Value) ?? "";
                if (!DateTime.TryParse(Convert.ToString(row.Cells[DateAcquired.Index].Value), out DateTime dateAcquired))
                {
                    MessageBox.Show("Please enter a valid Date Acquired (yyyy-MM-dd).", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string status = Convert.ToString(row.Cells[Status.Index].Value) ?? "";

                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(category) ||
                    string.IsNullOrWhiteSpace(condition) || string.IsNullOrWhiteSpace(status))
                {
                    MessageBox.Show("All required fields must be filled in before updating.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Database.Procedure("sp_UpdateEquipment",
                    new SqlParameter("@EquipmentID", id),
                    new SqlParameter("@EquipmentName", name.Trim()),
                    new SqlParameter("@Category", category.Trim()),
                    new SqlParameter("@LocationID", dbLocationId),
                    new SqlParameter("@Quantity", quantity),
                    new SqlParameter("@Condition", condition.Trim()),
                    new SqlParameter("@DateAcquired", dateAcquired.Date),
                    new SqlParameter("@Status", status.Trim()));

                MessageBox.Show("Equipment updated successfully.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEquipments();
                Database.NotifyDataChanged();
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
                MessageBox.Show("Select an equipment record to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(Convert.ToString(row.Cells[EquipmentID.Index].Value), out int id))
            {
                MessageBox.Show("Invalid Equipment ID.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = Convert.ToString(row.Cells[EquipmentName.Index].Value) ?? "";

            DialogResult confirm = MessageBox.Show($"Delete {name} (ID: {id})?", "Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                Database.Procedure("sp_DeleteEquipment", new SqlParameter("@EquipmentID", id));
                LoadEquipments();
                Database.NotifyDataChanged();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("This equipment has active issue or damage report records and cannot be deleted.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
