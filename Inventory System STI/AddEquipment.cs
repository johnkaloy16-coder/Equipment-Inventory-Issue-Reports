using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Inventory_System_STI
{
    public partial class AddEquipment : Form
    {
        public AddEquipment()
        {
            InitializeComponent();
            RoundButton(btnAdd);
            RoundButton(btnCANCEL);

            // Auto-generated integer ID: read-only
            EquipID.ReadOnly = true;
            EquipID.TabStop = false;
            EquipID.BackColor = Color.Gainsboro;
            EquipID.ForeColor = Color.Black;

            EquipNAME.PlaceholderText = "e.g., Epson Projector EB-X51";

            cbCATEGORY.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCATEGORY.Items.AddRange(new object[]
            {
                "Electronics",
                "Computers & Peripherals",
                "Audio-Visual",
                "Laboratory Equipment",
                "Tools",
                "Furniture",
                "Others"
            });
            cbCATEGORY.SelectedIndex = 0;

            numericQUANTITY.Minimum = 1;
            numericQUANTITY.Maximum = 100000;
            numericQUANTITY.DecimalPlaces = 0;
            numericQUANTITY.Value = 1;

            cbCONDITION.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCONDITION.Items.AddRange(new object[] { "Good", "Fair", "Damaged" });
            cbCONDITION.SelectedIndex = 0;
            cbCONDITION.SelectedIndexChanged += cbCONDITION_SelectedIndexChanged;

            cbSATUS.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSATUS.Items.AddRange(new object[] { "Available", "Damaged", "Unavailable" });
            cbSATUS.SelectedIndex = 0;

            cbLOCATIONAE.DropDownStyle = ComboBoxStyle.DropDownList;
            dataACQUIRED.Value = DateTime.Today;

            Load += (s, e) => InitializeFormData();
        }

        private void cbCONDITION_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cbCONDITION.SelectedItem?.ToString() == "Damaged")
            {
                cbSATUS.SelectedItem = "Damaged";
            }
            else if (cbSATUS.SelectedItem?.ToString() == "Damaged")
            {
                cbSATUS.SelectedItem = "Available";
            }
        }

        private void InitializeFormData()
        {
            LoadNextEquipmentId();
            LoadLocations();
        }

        private void LoadNextEquipmentId()
        {
            try
            {
                int nextId = Database.ExecuteScalarInt(
                    "SELECT CASE WHEN EXISTS (SELECT 1 FROM Equipment) " +
                    "THEN CAST(IDENT_CURRENT('Equipment') AS INT) + 1 " +
                    "ELSE 1 END");
                EquipID.Text = nextId.ToString();
            }
            catch
            {
                EquipID.Text = "1";
            }
        }

        private void LoadLocations()
        {
            try
            {
                DataTable locations = Database.Query(
                    "SELECT LocationID, LocationName FROM Locations ORDER BY LocationName");
                cbLOCATIONAE.DataSource = null;
                cbLOCATIONAE.DisplayMember = "LocationName";
                cbLOCATIONAE.ValueMember = "LocationID";
                cbLOCATIONAE.DataSource = locations;
                cbLOCATIONAE.SelectedIndex = locations.Rows.Count > 0 ? 0 : -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load locations: " + ex.Message, "Add Equipment", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RoundButton(Button btn)
        {
            void ApplyRoundedCorners()
            {
                if (btn.Width <= 0 || btn.Height <= 0)
                    return;

                int radius = 12;

                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddArc(0, 0, radius * 2, radius * 2, 180, 90);
                    path.AddArc(btn.Width - radius * 2, 0,
                        radius * 2, radius * 2, 270, 90);
                    path.AddArc(btn.Width - radius * 2,
                        btn.Height - radius * 2,
                        radius * 2, radius * 2, 0, 90);
                    path.AddArc(0, btn.Height - radius * 2,
                        radius * 2, radius * 2, 90, 90);

                    path.CloseFigure();
                    Region? oldRegion = btn.Region;
                    btn.Region = new Region(path);
                    oldRegion?.Dispose();
                }
            }

            btn.Resize += (s, e) => ApplyRoundedCorners();
            ApplyRoundedCorners();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EquipNAME.Text))
            {
                MessageBox.Show("Please enter the Equipment Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                EquipNAME.Focus();
                return;
            }

            if (cbCATEGORY.SelectedItem == null)
            {
                MessageBox.Show("Please select a valid Category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbCATEGORY.Focus();
                return;
            }

            if (cbLOCATIONAE.SelectedValue == null || !int.TryParse(cbLOCATIONAE.SelectedValue.ToString(), out int locationId))
            {
                MessageBox.Show("Please select a valid Location.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbLOCATIONAE.Focus();
                return;
            }

            if (numericQUANTITY.Value < 1 || numericQUANTITY.Value != Math.Floor(numericQUANTITY.Value))
            {
                MessageBox.Show("Quantity must be a whole number of at least 1.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numericQUANTITY.Focus();
                return;
            }

            if (cbCONDITION.SelectedItem == null || cbSATUS.SelectedItem == null)
            {
                MessageBox.Show("Please select both Condition and Status.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataACQUIRED.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Date Acquired cannot be in the future.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dataACQUIRED.Focus();
                return;
            }

            try
            {
                int newId = Database.ProcedureScalarInt("sp_AddEquipment",
                    new SqlParameter("@EquipmentName", EquipNAME.Text.Trim()),
                    new SqlParameter("@Category", cbCATEGORY.SelectedItem.ToString()),
                    new SqlParameter("@LocationID", locationId),
                    new SqlParameter("@Quantity", (int)numericQUANTITY.Value),
                    new SqlParameter("@Condition", cbCONDITION.SelectedItem.ToString()),
                    new SqlParameter("@DateAcquired", dataACQUIRED.Value.Date),
                    new SqlParameter("@Status", cbSATUS.SelectedItem.ToString()));

                MessageBox.Show($"Equipment added successfully with Equipment ID: {newId}.", "Add Equipment", MessageBoxButtons.OK, MessageBoxIcon.Information);

                EquipNAME.Clear();
                cbCATEGORY.SelectedIndex = 0;
                if (cbLOCATIONAE.Items.Count > 0) cbLOCATIONAE.SelectedIndex = 0;
                numericQUANTITY.Value = 1;
                cbCONDITION.SelectedIndex = 0;
                cbSATUS.SelectedIndex = 0;
                dataACQUIRED.Value = DateTime.Today;
                LoadNextEquipmentId();
                EquipNAME.Focus();

                Database.NotifyDataChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Add Equipment", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCANCEL_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnVE_Click(object sender, EventArgs e)
        {
        }
    }
}
