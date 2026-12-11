namespace Inventory_System_STI
{
    partial class ISSUE_REPORT
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            panel1 = new Panel();
            dataISSUEREPORT = new DataGridView();
            EQUIPMENT1 = new DataGridViewTextBoxColumn();
            BORROWER = new DataGridViewTextBoxColumn();
            STATUS = new DataGridViewTextBoxColumn();
            panel5 = new Panel();
            panel2 = new Panel();
            label5 = new Label();
            label2 = new Label();
            panel4 = new Panel();
            label7 = new Label();
            label4 = new Label();
            panel3 = new Panel();
            label6 = new Label();
            label3 = new Label();
            btnIRCLOSE = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataISSUEREPORT).BeginInit();
            panel5.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(23, 9);
            label1.Name = "label1";
            label1.Size = new Size(180, 37);
            label1.TabIndex = 1;
            label1.Text = "ISSUE REPORT";
            // 
            // panel1
            // 
            panel1.BackColor = Color.MediumSlateBlue;
            panel1.Controls.Add(dataISSUEREPORT);
            panel1.Controls.Add(panel5);
            panel1.Location = new Point(29, 64);
            panel1.Name = "panel1";
            panel1.Size = new Size(1037, 515);
            panel1.TabIndex = 2;
            // 
            // dataISSUEREPORT
            // 
            dataISSUEREPORT.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataISSUEREPORT.BackgroundColor = Color.LightSlateGray;
            dataISSUEREPORT.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataISSUEREPORT.Columns.AddRange(new DataGridViewColumn[] { EQUIPMENT1, BORROWER, STATUS });
            dataISSUEREPORT.Location = new Point(40, 259);
            dataISSUEREPORT.Name = "dataISSUEREPORT";
            dataISSUEREPORT.RowHeadersWidth = 51;
            dataISSUEREPORT.Size = new Size(942, 241);
            dataISSUEREPORT.TabIndex = 4;
            // 
            // EQUIPMENT1
            // 
            EQUIPMENT1.HeaderText = "Equipment";
            EQUIPMENT1.MinimumWidth = 6;
            EQUIPMENT1.Name = "EQUIPMENT1";
            // 
            // BORROWER
            // 
            BORROWER.HeaderText = "Name";
            BORROWER.MinimumWidth = 6;
            BORROWER.Name = "BORROWER";
            // 
            // STATUS
            // 
            STATUS.HeaderText = "Status";
            STATUS.MinimumWidth = 6;
            STATUS.Name = "STATUS";
            // 
            // panel5
            // 
            panel5.BackColor = Color.LightSlateGray;
            panel5.Controls.Add(panel2);
            panel5.Controls.Add(panel4);
            panel5.Controls.Add(panel3);
            panel5.Location = new Point(39, 14);
            panel5.Name = "panel5";
            panel5.Size = new Size(943, 177);
            panel5.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Thistle;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(38, 27);
            panel2.Name = "panel2";
            panel2.Size = new Size(250, 125);
            panel2.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Impact", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Blue;
            label5.Location = new Point(12, 59);
            label5.Name = "label5";
            label5.Size = new Size(33, 37);
            label5.TabIndex = 1;
            label5.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(12, 18);
            label2.Name = "label2";
            label2.Size = new Size(124, 28);
            label2.TabIndex = 0;
            label2.Text = "Total Issued";
            // 
            // panel4
            // 
            panel4.BackColor = Color.Thistle;
            panel4.Controls.Add(label7);
            panel4.Controls.Add(label4);
            panel4.Location = new Point(643, 27);
            panel4.Name = "panel4";
            panel4.Size = new Size(250, 125);
            panel4.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Impact", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Red;
            label7.Location = new Point(15, 59);
            label7.Name = "label7";
            label7.Size = new Size(33, 37);
            label7.TabIndex = 1;
            label7.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(15, 18);
            label4.Name = "label4";
            label4.Size = new Size(92, 28);
            label4.TabIndex = 0;
            label4.Text = "Overdue";
            // 
            // panel3
            // 
            panel3.BackColor = Color.Thistle;
            panel3.Controls.Add(label6);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(336, 27);
            panel3.Name = "panel3";
            panel3.Size = new Size(250, 125);
            panel3.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Impact", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(0, 192, 0);
            label6.Location = new Point(18, 59);
            label6.Name = "label6";
            label6.Size = new Size(33, 37);
            label6.TabIndex = 1;
            label6.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(18, 18);
            label3.Name = "label3";
            label3.Size = new Size(99, 28);
            label3.TabIndex = 0;
            label3.Text = "Returned";
            // 
            // btnIRCLOSE
            // 
            btnIRCLOSE.BackColor = Color.MediumSeaGreen;
            btnIRCLOSE.FlatStyle = FlatStyle.Popup;
            btnIRCLOSE.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnIRCLOSE.Location = new Point(889, 596);
            btnIRCLOSE.Name = "btnIRCLOSE";
            btnIRCLOSE.Size = new Size(177, 39);
            btnIRCLOSE.TabIndex = 3;
            btnIRCLOSE.Text = "CLOSE";
            btnIRCLOSE.UseVisualStyleBackColor = false;
            btnIRCLOSE.Click += btnIRCLOSE_Click;
            // 
            // ISSUE_REPORT
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateBlue;
            ClientSize = new Size(1109, 647);
            Controls.Add(btnIRCLOSE);
            Controls.Add(panel1);
            Controls.Add(label1);
            MaximizeBox = false;
            Name = "ISSUE_REPORT";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ISSUE_REPORT";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataISSUEREPORT).EndInit();
            panel5.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Panel panel5;
        private Panel panel2;
        private Panel panel4;
        private Panel panel3;
        private DataGridView dataISSUEREPORT;
        private DataGridViewTextBoxColumn EQUIPMENT1;
        private DataGridViewTextBoxColumn BORROWER;
        private DataGridViewTextBoxColumn STATUS;
        private Label label2;
        private Label label4;
        private Label label3;
        private Label label5;
        private Label label7;
        private Label label6;
        private Button btnIRCLOSE;
    }
}