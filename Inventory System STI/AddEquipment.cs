using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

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
