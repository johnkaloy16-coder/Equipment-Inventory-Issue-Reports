namespace Inventory_System_STI
{
    partial class RETURNED_ITEMS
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RETURNED_ITEMS));
            RETURNEDEQUIPDATA = new DataGridView();
            NAME = new DataGridViewTextBoxColumn();
            EQUIPMENT = new DataGridViewTextBoxColumn();
            CONDITION = new DataGridViewTextBoxColumn();
            DATERETURNED = new DataGridViewTextBoxColumn();
            panel1 = new Panel();
            lblGOODCONDI = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            label7 = new Label();
            lblDAMAGE = new Label();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            panel3 = new Panel();
            lblTOTALRET = new Label();
            label2 = new Label();
            pictureBox3 = new PictureBox();
            panel4 = new Panel();
            btnCLOSE = new Button();
            ((System.ComponentModel.ISupportInitialize)RETURNEDEQUIPDATA).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // RETURNEDEQUIPDATA
            // 
            RETURNEDEQUIPDATA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            RETURNEDEQUIPDATA.Columns.AddRange(new DataGridViewColumn[] { NAME, EQUIPMENT, CONDITION, DATERETURNED });
            RETURNEDEQUIPDATA.Location = new Point(26, 248);
            RETURNEDEQUIPDATA.Name = "RETURNEDEQUIPDATA";
            RETURNEDEQUIPDATA.RowHeadersWidth = 51;
            RETURNEDEQUIPDATA.Size = new Size(554, 271);
            RETURNEDEQUIPDATA.TabIndex = 0;
            // 
            // NAME
            // 
            NAME.HeaderText = "Name";
            NAME.MinimumWidth = 6;
            NAME.Name = "NAME";
            NAME.Width = 125;
            // 
            // EQUIPMENT
            // 
            EQUIPMENT.HeaderText = "Equipment";
            EQUIPMENT.MinimumWidth = 6;
            EQUIPMENT.Name = "EQUIPMENT";
            EQUIPMENT.Width = 125;
            // 
            // CONDITION
            // 
            CONDITION.HeaderText = "Condition";
            CONDITION.MinimumWidth = 6;
            CONDITION.Name = "CONDITION";
            CONDITION.Width = 125;
            // 
            // DATERETURNED
            // 
            DATERETURNED.HeaderText = "Returned Date";
            DATERETURNED.MinimumWidth = 6;
            DATERETURNED.Name = "DATERETURNED";
            DATERETURNED.Width = 125;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Thistle;
            panel1.Controls.Add(lblGOODCONDI);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(233, 28);
            panel1.Name = "panel1";
            panel1.Size = new Size(153, 113);
            panel1.TabIndex = 2;
            // 
            // lblGOODCONDI
            // 
            lblGOODCONDI.AutoSize = true;
            lblGOODCONDI.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGOODCONDI.Location = new Point(0, 82);
            lblGOODCONDI.Name = "lblGOODCONDI";
            lblGOODCONDI.Size = new Size(119, 20);
            lblGOODCONDI.TabIndex = 2;
            lblGOODCONDI.Text = "Good Condition";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Impact", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Lime;
            label3.Location = new Point(15, 34);
            label3.Name = "label3";
            label3.Size = new Size(33, 37);
            label3.TabIndex = 1;
            label3.Text = "0";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(32, 27);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Thistle;
            panel2.Controls.Add(label7);
            panel2.Controls.Add(lblDAMAGE);
            panel2.Controls.Add(pictureBox2);
            panel2.Location = new Point(432, 28);
            panel2.Name = "panel2";
            panel2.Size = new Size(145, 113);
            panel2.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(3, 82);
            label7.Name = "label7";
            label7.Size = new Size(76, 20);
            label7.TabIndex = 2;
            label7.Text = "Damaged";
            // 
            // lblDAMAGE
            // 
            lblDAMAGE.AutoSize = true;
            lblDAMAGE.Font = new Font("Impact", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDAMAGE.ForeColor = Color.Red;
            lblDAMAGE.Location = new Point(16, 34);
            lblDAMAGE.Name = "lblDAMAGE";
            lblDAMAGE.Size = new Size(33, 37);
            lblDAMAGE.TabIndex = 1;
            lblDAMAGE.Text = "0";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(3, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(27, 27);
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(264, 35);
            label1.TabIndex = 4;
            label1.Text = "Returned Equipments";
            // 
            // panel3
            // 
            panel3.BackColor = Color.Thistle;
            panel3.Controls.Add(lblTOTALRET);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(pictureBox3);
            panel3.Location = new Point(23, 28);
            panel3.Name = "panel3";
            panel3.Size = new Size(154, 113);
            panel3.TabIndex = 5;
            // 
            // lblTOTALRET
            // 
            lblTOTALRET.AutoSize = true;
            lblTOTALRET.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTOTALRET.Location = new Point(3, 82);
            lblTOTALRET.Name = "lblTOTALRET";
            lblTOTALRET.Size = new Size(113, 20);
            lblTOTALRET.TabIndex = 2;
            lblTOTALRET.Text = "Total Returned";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Impact", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Cyan;
            label2.Location = new Point(17, 34);
            label2.Name = "label2";
            label2.Size = new Size(33, 37);
            label2.TabIndex = 1;
            label2.Text = "0";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(3, 3);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(31, 28);
            pictureBox3.TabIndex = 0;
            pictureBox3.TabStop = false;
            // 
            // panel4
            // 
            panel4.BackColor = Color.MediumSlateBlue;
            panel4.Controls.Add(panel1);
            panel4.Controls.Add(panel3);
            panel4.Controls.Add(RETURNEDEQUIPDATA);
            panel4.Controls.Add(panel2);
            panel4.Location = new Point(12, 47);
            panel4.Name = "panel4";
            panel4.Size = new Size(598, 533);
            panel4.TabIndex = 6;
            // 
            // btnCLOSE
            // 
            btnCLOSE.BackColor = Color.DodgerBlue;
            btnCLOSE.FlatStyle = FlatStyle.Popup;
            btnCLOSE.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCLOSE.Location = new Point(462, 586);
            btnCLOSE.Name = "btnCLOSE";
            btnCLOSE.Size = new Size(127, 44);
            btnCLOSE.TabIndex = 7;
            btnCLOSE.Text = "CLOSE";
            btnCLOSE.UseVisualStyleBackColor = true;
            btnCLOSE.Click += btnCLOSE_Click;
            // 
            // RETURNED_ITEMS
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateBlue;
            ClientSize = new Size(634, 642);
            Controls.Add(btnCLOSE);
            Controls.Add(panel4);
            Controls.Add(label1);
            MaximizeBox = false;
            Name = "RETURNED_ITEMS";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RETURNED_ITEMS";
            ((System.ComponentModel.ISupportInitialize)RETURNEDEQUIPDATA).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView RETURNEDEQUIPDATA;
        private DataGridViewTextBoxColumn NAME;
        private DataGridViewTextBoxColumn EQUIPMENT;
        private DataGridViewTextBoxColumn CONDITION;
        private DataGridViewTextBoxColumn DATERETURNED;
        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Panel panel3;
        private PictureBox pictureBox3;
        private Panel panel4;
        private Label lblGOODCONDI;
        private Label label3;
        private Label label7;
        private Label lblDAMAGE;
        private Label lblTOTALRET;
        private Label label2;
        private Button btnCLOSE;
    }
}