namespace Inventory_System_STI
{
    partial class Issue_Equipment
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
            cbAVAILE = new ComboBox();
            tbISSUEDTO = new TextBox();
            tbSTUEMPID = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            ISSUEDATE = new DateTimePicker();
            RETURNDATE = new DateTimePicker();
            QUANTITYISSUE = new NumericUpDown();
            panel1 = new Panel();
            btnII = new Button();
            btnIICANCEL = new Button();
            ((System.ComponentModel.ISupportInitialize)QUANTITYISSUE).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // cbAVAILE
            // 
            cbAVAILE.Font = new Font("Segoe UI", 12F);
            cbAVAILE.FormattingEnabled = true;
            cbAVAILE.Location = new Point(14, 67);
            cbAVAILE.Name = "cbAVAILE";
            cbAVAILE.Size = new Size(714, 36);
            cbAVAILE.TabIndex = 0;
            // 
            // tbISSUEDTO
            // 
            tbISSUEDTO.Font = new Font("Segoe UI", 12F);
            tbISSUEDTO.Location = new Point(13, 148);
            tbISSUEDTO.Name = "tbISSUEDTO";
            tbISSUEDTO.Size = new Size(316, 34);
            tbISSUEDTO.TabIndex = 1;
            // 
            // tbSTUEMPID
            // 
            tbSTUEMPID.Font = new Font("Segoe UI", 12F);
            tbSTUEMPID.Location = new Point(360, 148);
            tbSTUEMPID.Name = "tbSTUEMPID";
            tbSTUEMPID.Size = new Size(368, 34);
            tbSTUEMPID.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(207, 35);
            label1.TabIndex = 3;
            label1.Text = "Equipment Issue";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(14, 36);
            label2.Name = "label2";
            label2.Size = new Size(198, 28);
            label2.TabIndex = 4;
            label2.Text = "Available Equipment";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Lime;
            label3.Location = new Point(542, 43);
            label3.Name = "label3";
            label3.Size = new Size(118, 20);
            label3.TabIndex = 5;
            label3.Text = "Available Stock:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(14, 117);
            label4.Name = "label4";
            label4.Size = new Size(96, 28);
            label4.TabIndex = 6;
            label4.Text = "Issued to";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(360, 117);
            label5.Name = "label5";
            label5.Size = new Size(206, 28);
            label5.TabIndex = 7;
            label5.Text = "Student/Employee ID";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(438, 208);
            label6.Name = "label6";
            label6.Size = new Size(90, 28);
            label6.TabIndex = 8;
            label6.Text = "Quantity";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(14, 208);
            label7.Name = "label7";
            label7.Size = new Size(105, 28);
            label7.TabIndex = 9;
            label7.Text = "Issue date";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(13, 302);
            label8.Name = "label8";
            label8.Size = new Size(208, 28);
            label8.TabIndex = 10;
            label8.Text = "Expected Return Date";
            // 
            // ISSUEDATE
            // 
            ISSUEDATE.Font = new Font("Segoe UI", 12F);
            ISSUEDATE.Location = new Point(14, 239);
            ISSUEDATE.Name = "ISSUEDATE";
            ISSUEDATE.Size = new Size(342, 34);
            ISSUEDATE.TabIndex = 11;
            // 
            // RETURNDATE
            // 
            RETURNDATE.Font = new Font("Segoe UI", 12F);
            RETURNDATE.Location = new Point(14, 334);
            RETURNDATE.Name = "RETURNDATE";
            RETURNDATE.Size = new Size(342, 34);
            RETURNDATE.TabIndex = 12;
            // 
            // QUANTITYISSUE
            // 
            QUANTITYISSUE.Font = new Font("Segoe UI", 12F);
            QUANTITYISSUE.Location = new Point(438, 239);
            QUANTITYISSUE.Name = "QUANTITYISSUE";
            QUANTITYISSUE.Size = new Size(97, 34);
            QUANTITYISSUE.TabIndex = 13;
            // 
            // panel1
            // 
            panel1.BackColor = Color.MediumPurple;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(RETURNDATE);
            panel1.Controls.Add(QUANTITYISSUE);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(ISSUEDATE);
            panel1.Controls.Add(cbAVAILE);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(tbISSUEDTO);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(tbSTUEMPID);
            panel1.Location = new Point(23, 47);
            panel1.Name = "panel1";
            panel1.Size = new Size(751, 401);
            panel1.TabIndex = 14;
            // 
            // btnII
            // 
            btnII.BackColor = Color.FromArgb(0, 192, 0);
            btnII.FlatStyle = FlatStyle.Popup;
            btnII.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnII.Location = new Point(480, 463);
            btnII.Name = "btnII";
            btnII.Size = new Size(141, 45);
            btnII.TabIndex = 15;
            btnII.Text = "ISSUE ITEM";
            btnII.UseVisualStyleBackColor = false;
            btnII.Click += btnII_Click;
            // 
            // btnIICANCEL
            // 
            btnIICANCEL.BackColor = Color.IndianRed;
            btnIICANCEL.FlatStyle = FlatStyle.Popup;
            btnIICANCEL.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnIICANCEL.Location = new Point(640, 463);
            btnIICANCEL.Name = "btnIICANCEL";
            btnIICANCEL.Size = new Size(134, 45);
            btnIICANCEL.TabIndex = 16;
            btnIICANCEL.Text = "CANCEL";
            btnIICANCEL.UseVisualStyleBackColor = false;
            btnIICANCEL.Click += btnIICANCEL_Click;
            // 
            // Issue_Equipment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateBlue;
            ClientSize = new Size(800, 521);
            Controls.Add(btnIICANCEL);
            Controls.Add(btnII);
            Controls.Add(panel1);
            Controls.Add(label1);
            MaximizeBox = false;
            Name = "Issue_Equipment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Issue_Equipment";
            ((System.ComponentModel.ISupportInitialize)QUANTITYISSUE).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbAVAILE;
        private TextBox tbISSUEDTO;
        private TextBox tbSTUEMPID;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private DateTimePicker ISSUEDATE;
        private DateTimePicker RETURNDATE;
        private NumericUpDown QUANTITYISSUE;
        private Panel panel1;
        private Button btnII;
        private Button btnIICANCEL;
    }
}