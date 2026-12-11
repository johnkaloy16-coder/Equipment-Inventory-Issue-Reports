using System.Data;
using System.Drawing.Drawing2D;
namespace Inventory_System_STI

{
    public partial class Form1 : Form
    {


        public Form1()
        {
            InitializeComponent();

            RoundPanel(panel1);
            RoundPanel(panel2);
            RoundPanel(panel3);
            RoundPanel(panel4);
            RoundPanel(panel5);
            RoundPanel(panel6);
            RoundPanel(panel8);
            RoundPanel(panel9);
            RoundButton(btnAE);
            RoundButton(btnVE);
            RoundButton(btnRI);

            Activated += (s, e) => LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                DataTable counts = Database.Query("SELECT * FROM vw_DashboardCounts");
                if (counts.Rows.Count > 0)
                {
                    DataRow r = counts.Rows[0];
<<<<<<< Updated upstream
                    lblTE.Text = Convert.ToString(r["TotalEquipment"]);
                    lblAvail.Text = Convert.ToString(r["AvailableEquipment"]);
                    lblDam.Text = Convert.ToString(r["DamagedEquipment"]);
                    lblIE.Text = Convert.ToString(r["IssuedEquipment"]);
=======
                    lblTE.Text = Convert.ToString(r["TotalEquipment"] == DBNull.Value ? 0 : r["TotalEquipment"]);
                    lblAvail.Text = Convert.ToString(r["AvailableEquipment"] == DBNull.Value ? 0 : r["AvailableEquipment"]);
                    lblDam.Text = Convert.ToString(r["DamagedEquipment"] == DBNull.Value ? 0 : r["DamagedEquipment"]);
                    lblIE.Text = Convert.ToString(r["IssuedEquipment"] == DBNull.Value ? 0 : r["IssuedEquipment"]);
>>>>>>> Stashed changes
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Could not load dashboard totals", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            try
            {
                List<ReportedIssue> reports = ReportedIssueStore.GetReports();
                dataGridView1.DataSource = reports;
                lblISSUE.Text = reports.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Could not load reported equipment", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            try
            {
                List<ReportedIssue> reports = ReportedIssueStore.GetReports();
                dataGridView1.Rows.Clear();

                foreach (ReportedIssue report in reports)
                {
                    dataGridView1.Rows.Add(
                        report.EquipmentId,
                        report.EquipmentName,
                        report.DateReported.ToString("d"),
                        report.ReportedBy,
                        report.Location,
                        report.IssueType,
                        report.IssueDescription);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Could not load reported equipment", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    btn.Region = new Region(path);
                }
            }

            btn.Resize += (s, e) => ApplyRoundedCorners();
            ApplyRoundedCorners();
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

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }
        private void RoundPanel(Panel panel)
        {
            void ApplyRoundedCorners()
            {
                if (panel.Width <= 0 || panel.Height <= 0)
                    return;

                int radius = 25;

                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddArc(0, 0, radius * 2, radius * 2, 180, 90);
                    path.AddArc(panel.Width - radius * 2, 0,
                        radius * 2, radius * 2, 270, 90);
                    path.AddArc(panel.Width - radius * 2,
                        panel.Height - radius * 2,
                        radius * 2, radius * 2, 0, 90);
                    path.AddArc(0, panel.Height - radius * 2,
                        radius * 2, radius * 2, 90, 90);

                    path.CloseFigure();
                    panel.Region = new Region(path);
                }
            }

            panel.Resize += (s, e) => ApplyRoundedCorners();
            ApplyRoundedCorners();
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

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

        private void btnAE_Click_1(object sender, EventArgs e)
        {
            AddEquipment AE = new AddEquipment();
            AE.Show();
        }
    }
}





