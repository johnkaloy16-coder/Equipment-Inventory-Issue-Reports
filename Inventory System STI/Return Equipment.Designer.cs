namespace Inventory_System_STI
{
    partial class Return_Equipment
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            cbCONDI = new ComboBox();
            dateRETURNEQUIP = new DateTimePicker();
            btnRRETURN = new Button();
            btnCancel = new Button();
            panel1 = new Panel();
            cbEQUIPMENT = new ComboBox();
            label5 = new Label();
            cbNAME = new ComboBox();
            label4 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(22, 9);
            label1.Name = "label1";
            label1.Size = new Size(222, 35);
            label1.TabIndex = 1;
            label1.Text = "Return Equipment";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(32, 132);
            label2.Name = "label2";
            label2.Size = new Size(101, 28);
            label2.TabIndex = 2;
            label2.Text = "Condition";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(368, 132);
            label3.Name = "label3";
            label3.Size = new Size(120, 28);
            label3.TabIndex = 3;
            label3.Text = "Return Date";
            // 
            // cbCONDI
            // 
            cbCONDI.Font = new Font("Segoe UI", 12F);
            cbCONDI.FormattingEnabled = true;
            cbCONDI.Location = new Point(32, 163);
            cbCONDI.Name = "cbCONDI";
            cbCONDI.Size = new Size(306, 36);
            cbCONDI.TabIndex = 4;
            // 
            // dateRETURNEQUIP
            // 
            dateRETURNEQUIP.Font = new Font("Segoe UI", 12F);
            dateRETURNEQUIP.Location = new Point(371, 165);
            dateRETURNEQUIP.Name = "dateRETURNEQUIP";
            dateRETURNEQUIP.Size = new Size(349, 34);
            dateRETURNEQUIP.TabIndex = 5;
            // 
            // btnRRETURN
            // 
            btnRRETURN.BackColor = Color.DodgerBlue;
            btnRRETURN.FlatStyle = FlatStyle.Popup;
            btnRRETURN.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRRETURN.Location = new Point(480, 311);
            btnRRETURN.Name = "btnRRETURN";
            btnRRETURN.Size = new Size(154, 48);
            btnRRETURN.TabIndex = 6;
            btnRRETURN.Text = "Return";
            btnRRETURN.UseVisualStyleBackColor = false;
            btnRRETURN.Click += btnRRETURN_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.IndianRed;
            btnCancel.FlatStyle = FlatStyle.Popup;
            btnCancel.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(663, 311);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(144, 48);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "CANCEL";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.MediumSlateBlue;
            panel1.Controls.Add(cbEQUIPMENT);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(cbNAME);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(dateRETURNEQUIP);
            panel1.Controls.Add(cbCONDI);
            panel1.Location = new Point(22, 47);
            panel1.Name = "panel1";
            panel1.Size = new Size(785, 239);
            panel1.TabIndex = 8;
            // 
            // cbEQUIPMENT
            // 
            cbEQUIPMENT.Font = new Font("Segoe UI", 12F);
            cbEQUIPMENT.FormattingEnabled = true;
            cbEQUIPMENT.Location = new Point(371, 75);
            cbEQUIPMENT.Name = "cbEQUIPMENT";
            cbEQUIPMENT.Size = new Size(349, 36);
            cbEQUIPMENT.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(371, 44);
            label5.Name = "label5";
            label5.Size = new Size(117, 28);
            label5.TabIndex = 8;
            label5.Text = "Equipment";
            // 
            // cbNAME
            // 
            cbNAME.Font = new Font("Segoe UI", 12F);
            cbNAME.FormattingEnabled = true;
            cbNAME.Location = new Point(32, 75);
            cbNAME.Name = "cbNAME";
            cbNAME.Size = new Size(306, 36);
            cbNAME.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(32, 44);
            label4.Name = "label4";
            label4.Size = new Size(146, 28);
            label4.TabIndex = 6;
            label4.Text = "Borrower Name";
            // 
            // Return_Equipment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateBlue;
            ClientSize = new Size(831, 378);
            Controls.Add(panel1);
            Controls.Add(btnCancel);
            Controls.Add(btnRRETURN);
            Controls.Add(label1);
            MaximizeBox = false;
            Name = "Return_Equipment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Return Equipment";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox cbCONDI;
        private DateTimePicker dateRETURNEQUIP;
        private Button btnRRETURN;
        private Button btnCancel;
        private Panel panel1;
        private ComboBox cbNAME;
        private Label label4;
        private ComboBox cbEQUIPMENT;
        private Label label5;
    }
}
