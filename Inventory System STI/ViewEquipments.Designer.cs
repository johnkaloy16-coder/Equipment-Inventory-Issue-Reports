namespace Inventory_System_STI
{
    partial class ViewEquipments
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
            dataGridView1 = new DataGridView();
            EquipmentID = new DataGridViewTextBoxColumn();
            EquipmentName = new DataGridViewTextBoxColumn();
            Category = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            Condition = new DataGridViewTextBoxColumn();
            DateAcquired = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { EquipmentID, EquipmentName, Category, Quantity, Condition, DateAcquired, Status });
            dataGridView1.Location = new Point(441, 83);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(927, 655);
            dataGridView1.TabIndex = 0;
            // 
            // EquipmentID
            // 
            EquipmentID.HeaderText = "Equipment ID";
            EquipmentID.MinimumWidth = 10;
            EquipmentID.Name = "EquipmentID";
            EquipmentID.Width = 125;
            // 
            // EquipmentName
            // 
            EquipmentName.HeaderText = "EquipmentName";
            EquipmentName.MinimumWidth = 6;
            EquipmentName.Name = "EquipmentName";
            EquipmentName.Width = 125;
            // 
            // Category
            // 
            Category.HeaderText = "Category";
            Category.MinimumWidth = 6;
            Category.Name = "Category";
            Category.Width = 125;
            // 
            // Quantity
            // 
            Quantity.HeaderText = "Quantity";
            Quantity.MinimumWidth = 6;
            Quantity.Name = "Quantity";
            Quantity.Width = 125;
            // 
            // Condition
            // 
            Condition.HeaderText = "Condition";
            Condition.MinimumWidth = 6;
            Condition.Name = "Condition";
            Condition.Width = 125;
            // 
            // DateAcquired
            // 
            DateAcquired.HeaderText = "Data Acquired";
            DateAcquired.MinimumWidth = 6;
            DateAcquired.Name = "DateAcquired";
            DateAcquired.Width = 125;
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.Width = 125;
            // 
            // ViewEquipments
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(1846, 742);
            Controls.Add(dataGridView1);
            Name = "ViewEquipments";
            Text = "School Equipments";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn EquipmentID;
        private DataGridViewTextBoxColumn EquipmentName;
        private DataGridViewTextBoxColumn Category;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn Condition;
        private DataGridViewTextBoxColumn DateAcquired;
        private DataGridViewTextBoxColumn Status;
    }
}