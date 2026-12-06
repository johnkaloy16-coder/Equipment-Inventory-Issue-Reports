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
    }
}
