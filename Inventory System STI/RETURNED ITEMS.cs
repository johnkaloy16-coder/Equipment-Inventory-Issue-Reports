using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Inventory_System_STI
{
    public partial class RETURNED_ITEMS : Form
    {
        public RETURNED_ITEMS()
        {
            InitializeComponent();

            RETURNEDEQUIPDATA.AutoGenerateColumns = false;
            RETURNEDEQUIPDATA.AllowUserToAddRows = false;
            RETURNEDEQUIPDATA.ReadOnly = true;
            NAME.DataPropertyName = "Name";
            EQUIPMENT.DataPropertyName = "Equipment";
            CONDITION.DataPropertyName = "Condition";
            DATERETURNED.DataPropertyName = "ReturnedDate";
            DATERETURNED.DefaultCellStyle.Format = "yyyy-MM-dd";

            Load += (s, e) => LoadReturned();
        }

        private void LoadReturned()
        {
            try
            {
                RETURNEDEQUIPDATA.DataSource = Database.Query("SELECT * FROM vw_ReturnedItems ORDER BY ReturnedDate DESC, ReturnID DESC");

                DataTable summary = Database.Query("SELECT * FROM vw_ReturnedSummary");
                if (summary.Rows.Count > 0)
                {
                    DataRow r = summary.Rows[0];
                    label3.Text = Convert.ToString(r["GoodCondition"] == DBNull.Value ? 0 : r["GoodCondition"]);
                    lblDAMAGE.Text = Convert.ToString(r["Damaged"] == DBNull.Value ? 0 : r["Damaged"]);
                    label2.Text = Convert.ToString(r["TotalReturned"] == DBNull.Value ? 0 : r["TotalReturned"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Returned Items", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCLOSE_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
