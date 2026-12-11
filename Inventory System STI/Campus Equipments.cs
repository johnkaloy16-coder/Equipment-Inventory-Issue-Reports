using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Inventory_System_STI
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<Type, Form> _openScreens = new Dictionary<Type, Form>();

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

            ConfigureReportedGrid();

            Database.DataChanged += OnDatabaseDataChanged;
            Activated += (s, e) => LoadDashboard();
            Load += (s, e) => LoadDashboard();
            FormClosed += (s, e) => Database.DataChanged -= OnDatabaseDataChanged;
        }

        private void OnDatabaseDataChanged()
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(LoadDashboard));
                return;
            }

            LoadDashboard();
        }

        private void ConfigureReportedGrid()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            EQUIPMENTID.DataPropertyName = "EquipmentID";
            EQUIPMENTNAME.DataPropertyName = "EquipmentName";
            DATEREPORTED.DataPropertyName = "DateReported";
            REPORTEDBY.DataPropertyName = "ReportedBy";
            LOCATION.DataPropertyName = "Location";
            ISSUETYPE.DataPropertyName = "IssueType";
            ISSUEDISCRIPTION.DataPropertyName = "IssueDescription";
            DATEREPORTED.DefaultCellStyle.Format = "yyyy-MM-dd";
        }

        private void LoadDashboard()
        {
            try
            {
                DataTable counts = Database.Query("SELECT * FROM vw_DashboardCounts");
                if (counts.Rows.Count > 0)
                {
                    DataRow r = counts.Rows[0];
                    lblTE.Text = Convert.ToString(r["TotalEquipment"] == DBNull.Value ? 0 : r["TotalEquipment"]);
                    lblAvail.Text = Convert.ToString(r["AvailableEquipment"] == DBNull.Value ? 0 : r["AvailableEquipment"]);
                    lblDam.Text = Convert.ToString(r["DamagedEquipment"] == DBNull.Value ? 0 : r["DamagedEquipment"]);
                    lblIE.Text = Convert.ToString(r["IssuedEquipment"] == DBNull.Value ? 0 : r["IssuedEquipment"]);
                    lblISSUE.Text = Convert.ToString(r["IssueReports"] == DBNull.Value ? 0 : r["IssueReports"]);
                }

                DataTable reports = Database.Query(
                    "SELECT ReportID, EquipmentID, EquipmentName, DateReported, ReportedBy, Location, IssueType, IssueDescription " +
                    "FROM vw_DamageReports ORDER BY DateReported DESC, ReportID DESC");
                dataGridView1.DataSource = reports;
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
        }

        private void OpenScreen<T>() where T : Form, new()
        {
            Type screenType = typeof(T);

            if (_openScreens.TryGetValue(screenType, out Form? existing) && existing != null && !existing.IsDisposed)
            {
                if (existing.WindowState == FormWindowState.Minimized)
                    existing.WindowState = FormWindowState.Normal;

                existing.Show();
                existing.BringToFront();
                existing.Activate();
                existing.Focus();
                return;
            }

            T screen = new T();
            screen.Owner = this;
            screen.StartPosition = FormStartPosition.CenterScreen;
            screen.FormClosed += (s, e) =>
            {
                _openScreens.Remove(screenType);
                if (!screen.IsDisposed)
                    screen.Dispose();
                LoadDashboard();
            };

            _openScreens[screenType] = screen;
            screen.Show();
            screen.BringToFront();
            screen.Activate();
            screen.Focus();
        }

        private void ShowDashboardOverview()
        {
            // Minimize open child screens without closing them so unsaved form inputs are preserved
            foreach (Form child in _openScreens.Values)
            {
                if (child != null && !child.IsDisposed && child.Visible)
                    child.WindowState = FormWindowState.Minimized;
            }

            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Maximized;

            Show();
            BringToFront();
            Activate();
            Focus();
            LoadDashboard();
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
                    Region? oldRegion = panel.Region;
                    panel.Region = new Region(path);
                    oldRegion?.Dispose();
                }
            }

            panel.Resize += (s, e) => ApplyRoundedCorners();
            ApplyRoundedCorners();
        }

        private void btnVE_Click(object sender, EventArgs e)
        {
            OpenScreen<ViewEquipments>();
        }

        private void btnAE_Click(object sender, EventArgs e)
        {
            OpenScreen<AddEquipment>();
        }

        private void btnRI_Click(object sender, EventArgs e)
        {
            OpenScreen<ReportIssue>();
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {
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
            OpenScreen<Issue_Equipment>();
        }

        private void btnReturnItems_Click(object sender, EventArgs e)
        {
            OpenScreen<RETURNED_ITEMS>();
        }

        private void btnDO_Click(object sender, EventArgs e)
        {
            ShowDashboardOverview();
        }

        private void btnER_Click(object sender, EventArgs e)
        {
            OpenScreen<ViewEquipments>();
        }

        private void btnAE2_Click(object sender, EventArgs e)
        {
            OpenScreen<AddEquipment>();
        }

        private void btnIE_Click(object sender, EventArgs e)
        {
            OpenScreen<Issue_Equipment>();
        }

        private void btnRE_Click(object sender, EventArgs e)
        {
            OpenScreen<Return_Equipment>();
        }

        private void btnRI2_Click(object sender, EventArgs e)
        {
            OpenScreen<ReportIssue>();
        }

        private void btnIR_Click(object sender, EventArgs e)
        {
            OpenScreen<ISSUE_REPORT>();
        }

        private void btnLOGOUT_Click(object sender, EventArgs e)
        {
            if (_openScreens.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "There are open screens. Closing will exit the application. Continue?",
                    "Confirm Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                foreach (Form screen in new List<Form>(_openScreens.Values))
                {
                    if (screen != null && !screen.IsDisposed)
                        screen.Close();
                }
            }

            this.Close();
        }

        private void btnAE_Click_1(object sender, EventArgs e)
        {
            OpenScreen<AddEquipment>();
        }
    }
}
