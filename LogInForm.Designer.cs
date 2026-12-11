namespace MyParking
{
    partial class LogInForm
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
            btnLogIn = new Button();
            btnRegister = new Button();
            lblReminder = new Label();
            txtPassword = new TextBox();
            txtUserName = new TextBox();
            lblPassword = new Label();
            lblUserName = new Label();
            lable1 = new Label();
            SuspendLayout();
            // 
            // btnLogIn
            // 
            btnLogIn.BackColor = SystemColors.ActiveCaption;
            btnLogIn.Location = new Point(496, 322);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(94, 44);
            btnLogIn.TabIndex = 15;
            btnLogIn.Text = "Log In";
            btnLogIn.UseVisualStyleBackColor = false;
            btnLogIn.Click += btnLogIn_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = SystemColors.ActiveCaption;
            btnRegister.Location = new Point(183, 322);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(94, 44);
            btnRegister.TabIndex = 14;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // lblReminder
            // 
            lblReminder.ForeColor = Color.Red;
            lblReminder.Location = new Point(293, 292);
            lblReminder.Name = "lblReminder";
            lblReminder.Size = new Size(297, 27);
            lblReminder.TabIndex = 13;
            lblReminder.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(293, 243);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(297, 27);
            txtPassword.TabIndex = 12;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(293, 183);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(297, 27);
            txtUserName.TabIndex = 11;
            // 
            // lblPassword
            // 
            lblPassword.Location = new Point(124, 246);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(153, 24);
            lblPassword.TabIndex = 10;
            lblPassword.Text = "Password";
            lblPassword.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUserName
            // 
            lblUserName.Location = new Point(124, 186);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(153, 24);
            lblUserName.TabIndex = 9;
            lblUserName.Text = "User Name";
            lblUserName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lable1
            // 
            lable1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lable1.Location = new Point(98, 85);
            lable1.Name = "lable1";
            lable1.Size = new Size(604, 62);
            lable1.TabIndex = 8;
            lable1.Text = "Log In Your Account";
            lable1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LogInForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogIn);
            Controls.Add(btnRegister);
            Controls.Add(lblReminder);
            Controls.Add(txtPassword);
            Controls.Add(txtUserName);
            Controls.Add(lblPassword);
            Controls.Add(lblUserName);
            Controls.Add(lable1);
            Name = "LogInForm";
            Text = "Log In Here";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLogIn;
        private Button btnRegister;
        private Label lblReminder;
        private TextBox txtPassword;
        private TextBox txtUserName;
        private Label lblPassword;
        private Label lblUserName;
        private Label lable1;
    }
}