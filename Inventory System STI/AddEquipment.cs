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
    public partial class AddEquipment : Form
    {
        public AddEquipment()
        {
            InitializeComponent();
            RoundButton(btnAdd);
            RoundButton(btnCANCEL);
            RoundButton(btnAdd);
            RoundButton(btnCANCEL);

            cbCATEGORY.Items.AddRange(new object[] { "Electronics", "Tools", "Others" });
            cbCONDITION.Items.AddRange(new object[] { "Good", "Fair", "Damaged" });
            cbSATUS.Items.AddRange(new object[] { "Available", "Damaged", "Unavailable" });
            cbCONDITION.SelectedIndex = 0;
            cbSATUS.SelectedIndex = 0;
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
                    btn.Region = new Region(path);
                }
            }

            btn.Resize += (s, e) => ApplyRoundedCorners();
            ApplyRoundedCorners();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EquipID.Text) ||
                string.IsNullOrWhiteSpace(EquipNAME.Text) ||
                string.IsNullOrWhiteSpace(cbCATEGORY.Text) ||
                string.IsNullOrWhiteSpace(cbCONDITION.Text) ||
                string.IsNullOrWhiteSpace(cbSATUS.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Add Equipment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numericQUANTITY.Value < 1)
            {
                MessageBox.Show("Quantity must be at least 1.", "Add Equipment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Database.Procedure("sp_AddEquipment",
                    new SqlParameter("@EquipmentID", EquipID.Text.Trim()),
                    new SqlParameter("@EquipmentName", EquipNAME.Text.Trim()),
                    new SqlParameter("@Category", cbCATEGORY.Text.Trim()),
                    new SqlParameter("@Location", DBNull.Value),
                    new SqlParameter("@Quantity", (int)numericQUANTITY.Value),
                    new SqlParameter("@Condition", cbCONDITION.Text.Trim()),
                    new SqlParameter("@DateAcquired", dataACQUIRED.Value.Date),
                    new SqlParameter("@Status", cbSATUS.Text.Trim()));

                MessageBox.Show("Equipment added successfully.", "Add Equipment", MessageBoxButtons.OK, MessageBoxIcon.Information);

                EquipID.Clear();
                EquipNAME.Clear();
                cbCATEGORY.SelectedIndex = -1;
                cbCATEGORY.Text = "";
                numericQUANTITY.Value = numericQUANTITY.Minimum;
                cbCONDITION.SelectedIndex = 0;
                cbSATUS.SelectedIndex = 0;
                dataACQUIRED.Value = DateTime.Today;
                EquipID.Focus();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Equipment ID already exists.", "Add Equipment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
