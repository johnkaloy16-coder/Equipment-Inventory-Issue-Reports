namespace Inventory_System_STI
{
    partial class ViewEquipments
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
            dgvEquipments = new DataGridView();
            EquipmentID = new DataGridViewTextBoxColumn();
            EquipmentName = new DataGridViewTextBoxColumn();
            Category = new DataGridViewComboBoxColumn();
            Location = new DataGridViewComboBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            Condition = new DataGridViewComboBoxColumn();
            DateAcquired = new DataGridViewTextBoxColumn();
            Status = new DataGridViewComboBoxColumn();
            btnUPDATE = new Button();
            btnClose = new Button();
            btnDELETE = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEquipments).BeginInit();
            SuspendLayout();
            // 
            // dgvEquipments
            // 
            dgvEquipments.AllowUserToOrderColumns = true;
            dgvEquipments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEquipments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipments.BackgroundColor = Color.MediumSlateBlue;
            dgvEquipments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipments.Columns.AddRange(new DataGridViewColumn[] { EquipmentID, EquipmentName, Category, Location, Quantity, Condition, DateAcquired, Status });
            dgvEquipments.GridColor = SystemColors.InactiveCaptionText;
            dgvEquipments.Location = new Point(-1, 0);
            dgvEquipments.Name = "dgvEquipments";
            dgvEquipments.RowHeadersWidth = 51;
            dgvEquipments.Size = new Size(1051, 561);
            dgvEquipments.TabIndex = 0;
            // 
            // EquipmentID
            // 
            EquipmentID.HeaderText = "Equipment ID";
            EquipmentID.MinimumWidth = 10;
            EquipmentID.Name = "EquipmentID";
            // 
            // EquipmentName
            // 
            EquipmentName.HeaderText = "Equipment Name";
            EquipmentName.MinimumWidth = 6;
            EquipmentName.Name = "EquipmentName";
            // 
            // Category
            // 
            Category.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
            Category.FlatStyle = FlatStyle.Flat;
            Category.HeaderText = "Category";
            Category.MinimumWidth = 6;
            Category.Name = "Category";
            // 
            // Location
            // 
            Location.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
            Location.FlatStyle = FlatStyle.Flat;
            Location.HeaderText = "Location";
            Location.MinimumWidth = 6;
            Location.Name = "Location";
            // 
            // Quantity
            // 
            Quantity.HeaderText = "Quantity";
            Quantity.MinimumWidth = 6;
            Quantity.Name = "Quantity";
            // 
            // Condition
            // 
            Condition.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
            Condition.FlatStyle = FlatStyle.Flat;
            Condition.HeaderText = "Condition";
            Condition.MinimumWidth = 6;
            Condition.Name = "Condition";
            // 
            // DateAcquired
            // 
            DateAcquired.HeaderText = "Date Acquired";
            DateAcquired.MinimumWidth = 6;
            DateAcquired.Name = "DateAcquired";
            // 
            // Status
            // 
            Status.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
            Status.FlatStyle = FlatStyle.Flat;
            Status.HeaderText = "Status";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            // 
            // btnUPDATE
            // 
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
            btnClose.BackColor = Color.DarkCyan;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(1070, 173);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(119, 39);
            btnClose.TabIndex = 2;
            btnClose.Text = "CLOSE";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnDELETE
            // 
            btnDELETE.BackColor = Color.IndianRed;
            btnDELETE.FlatStyle = FlatStyle.Popup;
            btnDELETE.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDELETE.Location = new Point(1070, 116);
            btnDELETE.Name = "btnDELETE";
            btnDELETE.Size = new Size(119, 39);
            btnDELETE.TabIndex = 3;
            btnDELETE.Text = "DELETE";
            btnDELETE.UseVisualStyleBackColor = false;
            btnDELETE.Click += btnDELETE_Click;
            // 
            // ViewEquipments
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoScroll = true;
            BackColor = Color.DarkSlateBlue;
            ClientSize = new Size(1203, 562);
            Controls.Add(btnDELETE);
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
        private DataGridViewComboBoxColumn Category;
        private DataGridViewComboBoxColumn Location;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewComboBoxColumn Condition;
        private DataGridViewTextBoxColumn DateAcquired;
        private DataGridViewComboBoxColumn Status;
        private Button btnDELETE;
    }
}
