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
            dgvEquipments = new DataGridView();
            EquipmentID = new DataGridViewTextBoxColumn();
            EquipmentName = new DataGridViewTextBoxColumn();
            Category = new DataGridViewTextBoxColumn();
            Location = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            Condition = new DataGridViewTextBoxColumn();
            DateAcquired = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            btnUPDATE = new Button();
            btnClose = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEquipments).BeginInit();
            SuspendLayout();
            // 
            // dgvEquipments
            // 
            dgvEquipments.AllowUserToOrderColumns = true;
            dgvEquipments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEquipments.BackgroundColor = Color.FromArgb(255, 201, 40);
            dgvEquipments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipments.Columns.AddRange(new DataGridViewColumn[] { EquipmentID, EquipmentName, Category, Location, Quantity, Condition, DateAcquired, Status });
            dgvEquipments.Location = new Point(-1, 0);
            dgvEquipments.Name = "dgvEquipments";
            dgvEquipments.RowHeadersWidth = 51;
            dgvEquipments.Size = new Size(1049, 349);
            dgvEquipments.Size = new Size(1051, 561);
            dgvEquipments.TabIndex = 0;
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
            // Location
            // 
            Location.HeaderText = "Location";
            Location.MinimumWidth = 6;
            Location.Name = "Location";
            Location.Width = 125;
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
            // btnUPDATE
            // 
            btnUPDATE.BackColor = Color.Goldenrod;
            btnUPDATE.FlatStyle = FlatStyle.Popup;
            btnUPDATE.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUPDATE.ForeColor = SystemColors.ButtonHighlight;
            btnUPDATE.BackColor = Color.LimeGreen;
            btnUPDATE.FlatStyle = FlatStyle.Popup;
            btnUPDATE.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUPDATE.Location = new Point(1070, 59);
            btnUPDATE.Name = "btnUPDATE";
            btnUPDATE.Size = new Size(119, 39);
            btnUPDATE.TabIndex = 1;
            btnUPDATE.Text = "UPDATE";
            btnUPDATE.UseVisualStyleBackColor = false;
            btnUPDATE.Click += btnUPDATE_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(64, 64, 64);
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.ForeColor = SystemColors.ButtonFace;
            btnClose.Location = new Point(1070, 191);
            btnClose.BackColor = Color.DarkCyan;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(1070, 119);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(119, 39);
            btnClose.TabIndex = 2;
            btnClose.Text = "CLOSE";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.DarkRed;
            btnDelete.FlatStyle = FlatStyle.Popup;
            btnDelete.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = SystemColors.ButtonHighlight;
            btnDelete.Location = new Point(1070, 126);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(119, 39);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // ViewEquipments
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoScroll = true;
            BackColor = Color.FromArgb(32, 41, 56);
            ClientSize = new Size(1203, 562);
            Controls.Add(btnDelete);
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(1203, 562);
            Controls.Add(btnClose);
            Controls.Add(btnUPDATE);
            Controls.Add(dgvEquipments);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ViewEquipments";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "School Equipments";
            ((System.ComponentModel.ISupportInitialize)dgvEquipments).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvEquipments;
        private Button btnUPDATE;
        private Button btnClose;
        private DataGridViewTextBoxColumn EquipmentID;
        private DataGridViewTextBoxColumn EquipmentName;
        private DataGridViewTextBoxColumn Category;
        private DataGridViewTextBoxColumn Location;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn Condition;
        private DataGridViewTextBoxColumn DateAcquired;
        private DataGridViewTextBoxColumn Status;
        private Button btnDelete;
    }
}