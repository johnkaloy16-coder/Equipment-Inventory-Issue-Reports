namespace Inventory_System_STI
{
    partial class AddEquipment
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
            EquipID = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            panel1 = new Panel();
            label8 = new Label();
            dataACQUIRED = new DateTimePicker();
            cbSATUS = new ComboBox();
            cbCONDITION = new ComboBox();
            numericQUANTITY = new NumericUpDown();
            cbCATEGORY = new ComboBox();
            EquipNAME = new TextBox();
            btnAdd = new Button();
            btnCANCEL = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericQUANTITY).BeginInit();
            SuspendLayout();
            // 
            // EquipID
            // 
            EquipID.Font = new Font("Segoe UI", 12F);
            EquipID.Location = new Point(19, 96);
            EquipID.Margin = new Padding(3, 2, 3, 2);
            EquipID.Multiline = true;
            EquipID.Name = "EquipID";
            EquipID.Size = new Size(186, 27);
            EquipID.Location = new Point(22, 128);
            EquipID.Multiline = true;
            EquipID.Name = "EquipID";
            EquipID.Size = new Size(212, 35);
            EquipID.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(19, 73);
            label1.Name = "label1";
            label1.Size = new Size(109, 21);
            label1.Location = new Point(22, 97);
            label1.Name = "label1";
            label1.Size = new Size(137, 28);
            label1.TabIndex = 1;
            label1.Text = "Equipment ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(246, 73);
            label2.Name = "label2";
            label2.Size = new Size(136, 21);
            label2.Location = new Point(281, 97);
            label2.Name = "label2";
            label2.Size = new Size(171, 28);
            label2.TabIndex = 2;
            label2.Text = "Equipment Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(471, 72);
            label3.Name = "label3";
            label3.Size = new Size(78, 21);
            label3.Location = new Point(538, 96);
            label3.Name = "label3";
            label3.Size = new Size(94, 28);
            label3.TabIndex = 3;
            label3.Text = "Category";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(677, 72);
            label4.Name = "label4";
            label4.Size = new Size(72, 21);
            label4.Location = new Point(774, 96);
            label4.Name = "label4";
            label4.Size = new Size(90, 28);
            label4.TabIndex = 4;
            label4.Text = "Quantity";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(19, 141);
            label5.Name = "label5";
            label5.Size = new Size(82, 21);
            label5.Location = new Point(22, 188);
            label5.Name = "label5";
            label5.Size = new Size(101, 28);
            label5.TabIndex = 5;
            label5.Text = "Condition";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(471, 141);
            label6.Name = "label6";
            label6.Size = new Size(114, 21);
            label6.Location = new Point(538, 188);
            label6.Name = "label6";
            label6.Size = new Size(140, 28);
            label6.TabIndex = 6;
            label6.Text = "Data Acquired";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(246, 141);
            label7.Name = "label7";
            label7.Size = new Size(55, 21);
            label7.Location = new Point(281, 188);
            label7.Name = "label7";
            label7.Size = new Size(67, 28);
            label7.TabIndex = 7;
            label7.Text = "Status";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 201, 40);
            panel1.BackColor = Color.DodgerBlue;
            panel1.Controls.Add(label8);
            panel1.Controls.Add(dataACQUIRED);
            panel1.Controls.Add(cbSATUS);
            panel1.Controls.Add(cbCONDITION);
            panel1.Controls.Add(numericQUANTITY);
            panel1.Controls.Add(cbCATEGORY);
            panel1.Controls.Add(EquipNAME);
            panel1.Controls.Add(EquipID);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label6);
            panel1.Location = new Point(18, 21);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(921, 226);
            panel1.Location = new Point(20, 28);
            panel1.Name = "panel1";
            panel1.Size = new Size(1053, 301);
            panel1.TabIndex = 8;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Impact", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(19, 25);
            label8.Name = "label8";
            label8.Size = new Size(191, 27);
            label8.Location = new Point(22, 33);
            label8.Name = "label8";
            label8.Size = new Size(246, 35);
            label8.TabIndex = 14;
            label8.Text = "Add  New Equipment";
            // 
            // dataACQUIRED
            // 
            dataACQUIRED.Font = new Font("Segoe UI", 12F);
            dataACQUIRED.Location = new Point(471, 166);
            dataACQUIRED.Margin = new Padding(3, 2, 3, 2);
            dataACQUIRED.Name = "dataACQUIRED";
            dataACQUIRED.Size = new Size(297, 29);
            dataACQUIRED.Location = new Point(538, 221);
            dataACQUIRED.Name = "dataACQUIRED";
            dataACQUIRED.Size = new Size(339, 34);
            dataACQUIRED.TabIndex = 13;
            // 
            // cbSATUS
            // 
            cbSATUS.Font = new Font("Segoe UI", 12F);
            cbSATUS.FormattingEnabled = true;
            cbSATUS.Location = new Point(246, 164);
            cbSATUS.Margin = new Padding(3, 2, 3, 2);
            cbSATUS.Name = "cbSATUS";
            cbSATUS.Size = new Size(186, 29);
            cbSATUS.Location = new Point(281, 219);
            cbSATUS.Name = "cbSATUS";
            cbSATUS.Size = new Size(212, 36);
            cbSATUS.TabIndex = 12;
            // 
            // cbCONDITION
            // 
            cbCONDITION.Font = new Font("Segoe UI", 12F);
            cbCONDITION.FormattingEnabled = true;
            cbCONDITION.Location = new Point(19, 164);
            cbCONDITION.Margin = new Padding(3, 2, 3, 2);
            cbCONDITION.Name = "cbCONDITION";
            cbCONDITION.Size = new Size(186, 29);
            cbCONDITION.Location = new Point(22, 219);
            cbCONDITION.Name = "cbCONDITION";
            cbCONDITION.Size = new Size(212, 36);
            cbCONDITION.TabIndex = 11;
            // 
            // numericQUANTITY
            // 
            numericQUANTITY.Font = new Font("Segoe UI", 12F);
            numericQUANTITY.Location = new Point(677, 95);
            numericQUANTITY.Margin = new Padding(3, 2, 3, 2);
            numericQUANTITY.Name = "numericQUANTITY";
            numericQUANTITY.Size = new Size(90, 29);
            numericQUANTITY.Location = new Point(774, 127);
            numericQUANTITY.Name = "numericQUANTITY";
            numericQUANTITY.Size = new Size(103, 34);
            numericQUANTITY.TabIndex = 10;
            // 
            // cbCATEGORY
            // 
            cbCATEGORY.Font = new Font("Segoe UI", 12F);
            cbCATEGORY.FormattingEnabled = true;
            cbCATEGORY.Location = new Point(471, 95);
            cbCATEGORY.Margin = new Padding(3, 2, 3, 2);
            cbCATEGORY.Name = "cbCATEGORY";
            cbCATEGORY.Size = new Size(168, 29);
            cbCATEGORY.Location = new Point(538, 127);
            cbCATEGORY.Name = "cbCATEGORY";
            cbCATEGORY.Size = new Size(191, 36);
            cbCATEGORY.TabIndex = 9;
            // 
            // EquipNAME
            // 
            EquipNAME.Font = new Font("Segoe UI", 12F);
            EquipNAME.Location = new Point(246, 96);
            EquipNAME.Margin = new Padding(3, 2, 3, 2);
            EquipNAME.Multiline = true;
            EquipNAME.Name = "EquipNAME";
            EquipNAME.Size = new Size(186, 27);
            EquipNAME.Location = new Point(281, 128);
            EquipNAME.Multiline = true;
            EquipNAME.Name = "EquipNAME";
            EquipNAME.Size = new Size(212, 35);
            EquipNAME.TabIndex = 8;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.RoyalBlue;
            btnAdd.FlatStyle = FlatStyle.Popup;
            btnAdd.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(274, 274);
            btnAdd.Margin = new Padding(3, 2, 3, 2);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 27);
            btnAdd.Location = new Point(313, 366);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(172, 36);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnCANCEL
            // 
            btnCANCEL.BackColor = Color.IndianRed;
            btnCANCEL.FlatStyle = FlatStyle.Popup;
            btnCANCEL.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCANCEL.Location = new Point(464, 274);
            btnCANCEL.Margin = new Padding(3, 2, 3, 2);
            btnCANCEL.Name = "btnCANCEL";
            btnCANCEL.Size = new Size(156, 27);
            btnCANCEL.Location = new Point(530, 366);
            btnCANCEL.Name = "btnCANCEL";
            btnCANCEL.Size = new Size(178, 36);
            btnCANCEL.TabIndex = 10;
            btnCANCEL.Text = "Cancel";
            btnCANCEL.UseVisualStyleBackColor = false;
            btnCANCEL.Click += btnCANCEL_Click;
            // 
            // AddEquipment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 23, 29);
            ClientSize = new Size(959, 321);
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(1096, 428);
            Controls.Add(btnCANCEL);
            Controls.Add(btnAdd);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "AddEquipment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddEquipment";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericQUANTITY).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox EquipID;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Panel panel1;
        private TextBox EquipNAME;
        private ComboBox cbSATUS;
        private ComboBox cbCONDITION;
        private NumericUpDown numericQUANTITY;
        private ComboBox cbCATEGORY;
        private Label label8;
        private DateTimePicker dataACQUIRED;
        private Button btnAdd;
        private Button btnCANCEL;
    }
}