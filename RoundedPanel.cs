using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Inventory_System_STI
{
    public class RoundedPanel : Panel
    {
        private const int Radius = 25;

        public RoundedPanel()
        {
            UpdateRoundedCorners();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateRoundedCorners();
        }

        private void UpdateRoundedCorners()
        {
            if (Width <= 0 || Height <= 0)
                return;

            int radius = Math.Min(Radius * 2, Math.Min(Width, Height));

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, radius, radius, 180, 90);
                path.AddArc(Width - radius, 0, radius, radius, 270, 90);
                path.AddArc(Width - radius, Height - radius,
                    radius, radius, 0, 90);
                path.AddArc(0, Height - radius,
                    radius, radius, 90, 90);

                path.CloseFigure();
                Region = new Region(path);
            }
        }
    }
}