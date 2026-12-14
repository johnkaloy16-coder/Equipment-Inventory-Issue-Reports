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
            foreach (Label counter in new[] { lblTE, lblAvail, lblDam, lblIE, lblISSUE })
                counter.Font = new Font("Impact", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Resize += (s, e) => LayoutDashboard();
            LayoutDashboard();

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

        private void LayoutDashboard()
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;

            int sidebarWidth = Math.Max(200, Math.Min(280, (int)(ClientSize.Width * 0.16)));
            int contentLeft = sidebarWidth + 16;
            int contentWidth = Math.Max(0, ClientSize.Width - contentLeft - 16);

            panel6.SetBounds(0, 0, sidebarWidth, ClientSize.Height);
            label11.AutoSize = false;
            label11.TextAlign = ContentAlignment.MiddleCenter;
            label11.Font = new Font("Verdana", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.SetBounds(8, 24, sidebarWidth - 16, 34);
            label12.Location = new Point(Math.Max(8, (sidebarWidth - label12.Width) / 2), 70);
            panel7.SetBounds(16, 94, sidebarWidth - 32, 7);

            Button[] navigationButtons = { btnDO, btnER, btnAE2, btnIE, btnRE, btnRI2, btnIR };
            int navigationTop = 118;
            int navigationHeight = 38;
            int navigationGap = 6;
            for (int i = 0; i < navigationButtons.Length; i++)
                navigationButtons[i].SetBounds(20, navigationTop + i * (navigationHeight + navigationGap), sidebarWidth - 40, navigationHeight);

            panel8.SetBounds(contentLeft, 0, contentWidth, 54);
            label2.AutoSize = false;
            label2.Font = new Font("Impact", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.TextAlign = ContentAlignment.MiddleLeft;
            label2.SetBounds(14, 0, Math.Max(0, contentWidth - btnLOGOUT.Width - 44), 33);
            label3.AutoSize = false;
            label3.TextAlign = ContentAlignment.MiddleLeft;
            label3.SetBounds(14, 32, Math.Max(0, contentWidth - 28), 18);
            btnLOGOUT.Location = new Point(Math.Max(14, contentWidth - btnLOGOUT.Width - 14), 7);

            int metricTop = 60;
            int metricHeight = 76;
            int metricGap = 8;
            int metricWidth = Math.Max(0, (contentWidth - metricGap * 4) / 5);
            SetMetricCard(panel1, pictureBox1, label4, lblTE, contentLeft, metricTop, metricWidth, metricHeight);
            SetMetricCard(panel2, pictureBox2, label5, lblAvail, contentLeft + (metricWidth + metricGap), metricTop, metricWidth, metricHeight);
            SetMetricCard(panel4, pictureBox3, label6, lblDam, contentLeft + (metricWidth + metricGap) * 2, metricTop, metricWidth, metricHeight);
            SetMetricCard(panel9, pictureBox8, label13, lblIE, contentLeft + (metricWidth + metricGap) * 3, metricTop, metricWidth, metricHeight);
            SetMetricCard(panel3, pictureBox4, label7, lblISSUE, contentLeft + (metricWidth + metricGap) * 4, metricTop, metricWidth, metricHeight);

            int quickTop = 140;
            int quickHeight = 148;
            panel5.SetBounds(contentLeft, quickTop, contentWidth, quickHeight);
            label1.AutoSize = false;
            label1.Font = new Font("Impact", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.SetBounds(12, 0, Math.Max(0, contentWidth - 24), 28);

            Panel[] quickCards = { panel10, panel11, panel12, panel13, panel14 };
            PictureBox[] quickIcons = { pictureBox5, pictureBox6, pictureBox10, pictureBox9, pictureBox7 };
            Button[] quickButtons = { btnAE, btnVE, btnIE2, btnReturnItems, btnRI };
            Label[] quickLabels = { label8, label9, label15, label16, label10 };
            int quickGap = 10;
            int quickMargin = 12;
            int quickCardWidth = Math.Max(0, (contentWidth - quickMargin * 2 - quickGap * 4) / 5);
            int quickCardHeight = quickHeight - 38;
            for (int i = 0; i < quickCards.Length; i++)
            {
                int cardX = quickMargin + i * (quickCardWidth + quickGap);
                quickCards[i].SetBounds(cardX, 32, quickCardWidth, quickCardHeight);

                int iconSize = Math.Min(64, Math.Max(40, Math.Min(quickCardWidth - 32, quickCardHeight - 76)));
                quickIcons[i].SizeMode = PictureBoxSizeMode.Zoom;
                quickIcons[i].SetBounds((quickCardWidth - iconSize) / 2, 6, iconSize, iconSize);

                int buttonWidth = Math.Min(170, Math.Max(80, quickCardWidth - 12));
                quickButtons[i].SetBounds((quickCardWidth - buttonWidth) / 2, iconSize + 9, buttonWidth, 30);

                quickLabels[i].AutoSize = false;
                quickLabels[i].TextAlign = ContentAlignment.MiddleCenter;
                quickLabels[i].SetBounds(4, iconSize + 41, Math.Max(0, quickCardWidth - 8), 30);
            }

            int reportsTop = quickTop + quickHeight + 12;
            int reportsHeight = Math.Max(120, ClientSize.Height - reportsTop - 16);
            panel15.SetBounds(contentLeft, reportsTop, contentWidth, reportsHeight);
            aa.Location = new Point(12, 5);
            dataGridView1.SetBounds(10, 38, Math.Max(0, contentWidth - 20), Math.Max(0, reportsHeight - 48));
        }

        private static void SetMetricCard(Panel card, PictureBox icon, Label title, Label value, int x, int y, int width, int height)
        {
            card.SetBounds(x, y, width, height);
            icon.SizeMode = PictureBoxSizeMode.Zoom;
            icon.SetBounds(Math.Max(0, (width - 22) / 2), 3, 22, 22);
            title.AutoSize = false;
            title.TextAlign = ContentAlignment.MiddleCenter;
            title.SetBounds(2, 26, Math.Max(0, width - 4), 18);
            value.AutoSize = false;
            value.TextAlign = ContentAlignment.MiddleCenter;
            value.SetBounds(0, 45, width, 26);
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

            EQUIPMENTID.DataPropertyName = "EquipmentId";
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
