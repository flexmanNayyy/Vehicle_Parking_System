namespace MyParking
{
    partial class HomeAdminForm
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
            lblWelcome = new Label();
            label1 = new Label();
            cmbFilter = new ComboBox();
            btnShowIncome = new Button();
            label2 = new Label();
            lblIncome = new Label();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dgvParkingLog = new DataGridView();
            tabPage2 = new TabPage();
            dgvUsers = new DataGridView();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParkingLog).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(12, 9);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(776, 70);
            lblWelcome.TabIndex = 24;
            lblWelcome.Text = "Welcome";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(113, 117);
            label1.Name = "label1";
            label1.Size = new Size(129, 28);
            label1.TabIndex = 25;
            label1.Text = "Select Period:";
            // 
            // cmbFilter
            // 
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Location = new Point(248, 120);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(220, 28);
            cmbFilter.TabIndex = 26;
            // 
            // btnShowIncome
            // 
            btnShowIncome.BackColor = SystemColors.ActiveCaption;
            btnShowIncome.Location = new Point(474, 115);
            btnShowIncome.Name = "btnShowIncome";
            btnShowIncome.Size = new Size(126, 36);
            btnShowIncome.TabIndex = 27;
            btnShowIncome.Text = "Show Income";
            btnShowIncome.UseVisualStyleBackColor = false;
            btnShowIncome.Click += btnShowIncome_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(115, 187);
            label2.Name = "label2";
            label2.Size = new Size(127, 28);
            label2.TabIndex = 28;
            label2.Text = "Total Income:";
            // 
            // lblIncome
            // 
            lblIncome.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIncome.Location = new Point(248, 187);
            lblIncome.Name = "lblIncome";
            lblIncome.Size = new Size(220, 28);
            lblIncome.TabIndex = 29;
            lblIncome.Text = "0000.00";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(66, 284);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(534, 242);
            tabControl1.TabIndex = 30;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dgvParkingLog);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(526, 209);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Parking Logs";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvParkingLog
            // 
            dgvParkingLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvParkingLog.Location = new Point(15, 15);
            dgvParkingLog.Name = "dgvParkingLog";
            dgvParkingLog.RowHeadersWidth = 51;
            dgvParkingLog.Size = new Size(505, 188);
            dgvParkingLog.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvUsers);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(526, 209);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Users";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvUsers
            // 
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Location = new Point(24, 15);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.Size = new Size(484, 188);
            dgvUsers.TabIndex = 0;
            // 
            // HomeAdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 552);
            Controls.Add(tabControl1);
            Controls.Add(lblIncome);
            Controls.Add(label2);
            Controls.Add(btnShowIncome);
            Controls.Add(cmbFilter);
            Controls.Add(label1);
            Controls.Add(lblWelcome);
            Name = "HomeAdminForm";
            Text = "Home";
            Load += HomeAdminForm_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvParkingLog).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Label label1;
        private ComboBox cmbFilter;
        private Button btnShowIncome;
        private Label label2;
        private Label lblIncome;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private DataGridView dgvParkingLog;
        private DataGridView dgvUsers;
    }
}