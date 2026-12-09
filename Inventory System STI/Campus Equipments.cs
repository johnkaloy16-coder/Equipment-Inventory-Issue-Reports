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
            //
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

    



