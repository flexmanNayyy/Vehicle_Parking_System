namespace MyParking
{
    partial class HomeUsersForm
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
            components = new System.ComponentModel.Container();
            lblWelcome = new Label();
            label1 = new Label();
            label2 = new Label();
            txtVehicleNo = new TextBox();
            btnStartParking = new Button();
            btnEndParking = new Button();
            txtSlotNo = new TextBox();
            timer1 = new System.Windows.Forms.Timer(components);
            lblDuration = new Label();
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
            label1.Font = new Font("Calibri", 13.8F);
            label1.Location = new Point(41, 145);
            label1.Name = "label1";
            label1.Size = new Size(170, 58);
            label1.TabIndex = 25;
            label1.Text = "Vehicle Number";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Font = new Font("Calibri", 13.8F);
            label2.Location = new Point(41, 214);
            label2.Name = "label2";
            label2.Size = new Size(170, 53);
            label2.TabIndex = 26;
            label2.Text = "Slot Number";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtVehicleNo
            // 
            txtVehicleNo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtVehicleNo.Location = new Point(217, 156);
            txtVehicleNo.Multiline = true;
            txtVehicleNo.Name = "txtVehicleNo";
            txtVehicleNo.Size = new Size(273, 31);
            txtVehicleNo.TabIndex = 27;
            // 
            // btnStartParking
            // 
            btnStartParking.BackColor = SystemColors.ActiveCaption;
            btnStartParking.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnStartParking.Location = new Point(332, 310);
            btnStartParking.Name = "btnStartParking";
            btnStartParking.Size = new Size(158, 42);
            btnStartParking.TabIndex = 29;
            btnStartParking.Text = "Start Parking";
            btnStartParking.UseVisualStyleBackColor = false;
            btnStartParking.Click += btnStartParking_Click;
            // 
            // btnEndParking
            // 
            btnEndParking.BackColor = SystemColors.ActiveCaption;
            btnEndParking.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEndParking.ForeColor = SystemColors.ActiveCaptionText;
            btnEndParking.Location = new Point(41, 310);
            btnEndParking.Name = "btnEndParking";
            btnEndParking.Size = new Size(155, 42);
            btnEndParking.TabIndex = 30;
            btnEndParking.Text = "End Parking";
            btnEndParking.UseVisualStyleBackColor = false;
            btnEndParking.Click += btnEndParking_Click;
            // 
            // txtSlotNo
            // 
            txtSlotNo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSlotNo.Location = new Point(217, 222);
            txtSlotNo.Multiline = true;
            txtSlotNo.Name = "txtSlotNo";
            txtSlotNo.Size = new Size(273, 31);
            txtSlotNo.TabIndex = 32;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // lblDuration
            // 
            lblDuration.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDuration.Location = new Point(148, 381);
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(276, 50);
            lblDuration.TabIndex = 33;
            lblDuration.Text = "Duration: 00:00:00";
            lblDuration.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // HomeUsersForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(630, 460);
            Controls.Add(lblDuration);
            Controls.Add(txtSlotNo);
            Controls.Add(btnEndParking);
            Controls.Add(btnStartParking);
            Controls.Add(txtVehicleNo);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblWelcome);
            Name = "HomeUsersForm";
            Text = "Home";
            Load += HomeUsersForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Label label1;
        private Label label2;
        private TextBox txtVehicleNo;
        private Button btnStartParking;
        private Button btnEndParking;
        private TextBox txtSlotNo;
        private System.Windows.Forms.Timer timer1;
        private Label lblDuration;
    }
}