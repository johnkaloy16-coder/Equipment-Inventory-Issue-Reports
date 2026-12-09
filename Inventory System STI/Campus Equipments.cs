namespace Inventory_System_STI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnVE_Click(object sender, EventArgs e)
        {
            ViewEquipments VE = new ViewEquipments();
            VE.Show();
        }

        private void btnAE_Click(object sender, EventArgs e)
        {
            AddEquipment AE = new AddEquipment();
            AE.Show();
        }

        private void btnRI_Click(object sender, EventArgs e)
        {
            ReportIssue RI = new ReportIssue();
            RI.Show();
        }

        private void btnIE2_Click(object sender, EventArgs e)
        {
            Issue_Equipment IE = new Issue_Equipment();
            IE.Show();
        }

        private void btnReturnItems_Click(object sender, EventArgs e)
        {
            RETURNED_ITEMS RI = new RETURNED_ITEMS();
            RI.Show();
        }

        private void btnDO_Click(object sender, EventArgs e)
        {
            this.Show();
        }

        private void btnER_Click(object sender, EventArgs e)
        {
            ViewEquipments E = new ViewEquipments();
            E.Show();
        }

        private void btnAE2_Click(object sender, EventArgs e)
        {
            AddEquipment AE2 = new AddEquipment();
            AE2.Show();
        }

        private void btnIE_Click(object sender, EventArgs e)
        {
            Issue_Equipment IE2 = new Issue_Equipment();
            IE2.Show();
        }

        private void btnRE_Click(object sender, EventArgs e)
        {
            Return_Equipment RE = new Return_Equipment();
            RE.Show();
        }

        private void btnRI2_Click(object sender, EventArgs e)
        {
            ReportIssue RI2 = new ReportIssue();
            RI2.Show();
        }

        private void btnIR_Click(object sender, EventArgs e)
        {
            ISSUE_REPORT IR = new ISSUE_REPORT();
            IR.Show();
        }

        private void btnLOGOUT_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
