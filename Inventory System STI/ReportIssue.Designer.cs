namespace Inventory_System_STI
{
    partial class ReportIssue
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
            panel1 = new Panel();
            ISSUEDESCRIPT = new RichTextBox();
            cbLOCIR = new ComboBox();
            label8 = new Label();
            label7 = new Label();
            cbReporter = new ComboBox();
            cbISSUETYPE = new ComboBox();
            dateIR = new DateTimePicker();
            cbENIR = new ComboBox();
            tbEIDIR = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnSUBMIT = new Button();
            btnCANCELIR = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.MediumSlateBlue;
            panel1.Controls.Add(ISSUEDESCRIPT);
            panel1.Controls.Add(cbLOCIR);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(cbReporter);
            panel1.Controls.Add(cbISSUETYPE);
            panel1.Controls.Add(dateIR);
            panel1.Controls.Add(cbENIR);
            panel1.Controls.Add(tbEIDIR);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 28);
            panel1.Name = "panel1";
            panel1.Size = new Size(1072, 399);
            panel1.TabIndex = 0;
            // 
            // ISSUEDESCRIPT
            // 
            ISSUEDESCRIPT.Font = new Font("Segoe UI", 11F);
            ISSUEDESCRIPT.Location = new Point(14, 254);
            ISSUEDESCRIPT.Name = "ISSUEDESCRIPT";
            ISSUEDESCRIPT.Size = new Size(1021, 131);
            ISSUEDESCRIPT.TabIndex = 14;
            ISSUEDESCRIPT.Text = "";
            // 
            // cbLOCIR
            // 
            cbLOCIR.Font = new Font("Segoe UI", 12F);
            cbLOCIR.FormattingEnabled = true;
            cbLOCIR.Location = new Point(338, 173);
            cbLOCIR.Name = "cbLOCIR";
            cbLOCIR.Size = new Size(277, 36);
            cbLOCIR.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(14, 223);
            label8.Name = "label8";
            label8.Size = new Size(168, 28);
            label8.TabIndex = 12;
            label8.Text = "Issue Description";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(338, 142);
            label7.Name = "label7";
            label7.Size = new Size(89, 28);
            label7.TabIndex = 11;
            label7.Text = "Location";
            // 
            // cbReporter
            // 
            cbReporter.Font = new Font("Segoe UI", 12F);
            cbReporter.FormattingEnabled = true;
            cbReporter.Location = new Point(14, 173);
            cbReporter.Name = "cbReporter";
            cbReporter.Size = new Size(274, 36);
            cbReporter.TabIndex = 10;
            // 
            // cbISSUETYPE
            // 
            cbISSUETYPE.Font = new Font("Segoe UI", 12F);
            cbISSUETYPE.FormattingEnabled = true;
            cbISSUETYPE.Location = new Point(677, 173);
            cbISSUETYPE.Name = "cbISSUETYPE";
            cbISSUETYPE.Size = new Size(358, 36);
            cbISSUETYPE.TabIndex = 9;
            // 
            // dateIR
            // 
            dateIR.Font = new Font("Segoe UI", 12F);
            dateIR.Location = new Point(677, 84);
            dateIR.Name = "dateIR";
            dateIR.Size = new Size(358, 34);
            dateIR.TabIndex = 8;
            // 
            // cbENIR
            // 
            cbENIR.Font = new Font("Segoe UI", 12F);
            cbENIR.FormattingEnabled = true;
            cbENIR.Location = new Point(338, 84);
            cbENIR.Name = "cbENIR";
            cbENIR.Size = new Size(277, 36);
            cbENIR.TabIndex = 7;
            // 
            // tbEIDIR
            // 
            tbEIDIR.Font = new Font("Segoe UI", 12F);
            tbEIDIR.Location = new Point(14, 89);
            tbEIDIR.Name = "tbEIDIR";
            tbEIDIR.ReadOnly = true;
            tbEIDIR.Size = new Size(274, 34);
            tbEIDIR.TabIndex = 6;
            tbEIDIR.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(14, 142);
            label6.Name = "label6";
            label6.Size = new Size(129, 28);
            label6.TabIndex = 5;
            label6.Text = "Reported by:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(677, 142);
            label5.Name = "label5";
            label5.Size = new Size(108, 28);
            label5.TabIndex = 4;
            label5.Text = "Issue Type";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(677, 58);
            label4.Name = "label4";
            label4.Size = new Size(144, 28);
            label4.TabIndex = 3;
            label4.Text = "Date Reported";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(14, 58);
            label3.Name = "label3";
            label3.Size = new Size(137, 28);
            label3.TabIndex = 2;
            label3.Text = "Equipment ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(338, 58);
            label2.Name = "label2";
            label2.Size = new Size(171, 28);
            label2.TabIndex = 1;
            label2.Text = "Equipment Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(14, 9);
            label1.Name = "label1";
            label1.Size = new Size(309, 37);
            label1.TabIndex = 0;
            label1.Text = "Equipment Issue Report";
            // 
            // btnSUBMIT
            // 
            btnSUBMIT.BackColor = Color.DodgerBlue;
            btnSUBMIT.FlatStyle = FlatStyle.Popup;
            btnSUBMIT.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSUBMIT.Location = new Point(734, 448);
            btnSUBMIT.Name = "btnSUBMIT";
            btnSUBMIT.Size = new Size(148, 39);
            btnSUBMIT.TabIndex = 1;
            btnSUBMIT.Text = "SUBMIT";
            btnSUBMIT.UseVisualStyleBackColor = false;
            btnSUBMIT.Click += btnSUBMIT_Click;
            // 
            // btnCANCELIR
            // 
            btnCANCELIR.BackColor = Color.IndianRed;
            btnCANCELIR.FlatStyle = FlatStyle.Popup;
            btnCANCELIR.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCANCELIR.Location = new Point(908, 448);
            btnCANCELIR.Name = "btnCANCELIR";
            btnCANCELIR.Size = new Size(139, 39);
            btnCANCELIR.TabIndex = 2;
            btnCANCELIR.Text = "CANCEL";
            btnCANCELIR.UseVisualStyleBackColor = false;
            btnCANCELIR.Click += btnCANCELIR_Click;
            // 
            // ReportIssue
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateBlue;
            ClientSize = new Size(1096, 499);
            Controls.Add(btnCANCELIR);
            Controls.Add(btnSUBMIT);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ReportIssue";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Report Issue";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label6;
        private Label label5;
        private Label label4;
        private ComboBox cbLOCIR;
        private Label label8;
        private Label label7;
        private ComboBox cbReporter;
        private ComboBox cbISSUETYPE;
        private DateTimePicker dateIR;
        private ComboBox cbENIR;
        private TextBox tbEIDIR;
        private RichTextBox ISSUEDESCRIPT;
        private Button btnSUBMIT;
        private Button btnCANCELIR;
    }
}
