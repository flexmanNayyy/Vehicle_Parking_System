namespace MyParking
{
    partial class RegisterForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblReminder = new Label();
            radioBtnTC = new RadioButton();
            btnLogIn = new Button();
            btnRegister = new Button();
            txtRePassword = new TextBox();
            txtPassword = new TextBox();
            txtUserName = new TextBox();
            lblUserName = new Label();
            lblPassword = new Label();
            lblConfirmPassword = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblReminder
            // 
            lblReminder.Font = new Font("Segoe UI", 12F);
            lblReminder.ForeColor = Color.Red;
            lblReminder.Location = new Point(137, 350);
            lblReminder.Name = "lblReminder";
            lblReminder.Size = new Size(472, 28);
            lblReminder.TabIndex = 25;
            lblReminder.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // radioBtnTC
            // 
            radioBtnTC.AutoSize = true;
            radioBtnTC.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioBtnTC.ForeColor = Color.Blue;
            radioBtnTC.Location = new Point(325, 323);
            radioBtnTC.Name = "radioBtnTC";
            radioBtnTC.Size = new Size(261, 24);
            radioBtnTC.TabIndex = 24;
            radioBtnTC.TabStop = true;
            radioBtnTC.Text = "I Agrees The Terms And Conditions";
            radioBtnTC.UseVisualStyleBackColor = true;
            // 
            // btnLogIn
            // 
            btnLogIn.BackColor = SystemColors.ActiveCaption;
            btnLogIn.Location = new Point(211, 398);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(94, 40);
            btnLogIn.TabIndex = 23;
            btnLogIn.Text = "Log In";
            btnLogIn.UseVisualStyleBackColor = false;
            btnLogIn.Click += btnLogIn_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = SystemColors.ActiveCaption;
            btnRegister.Location = new Point(515, 396);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(94, 42);
            btnRegister.TabIndex = 22;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtRePassword
            // 
            txtRePassword.Location = new Point(311, 286);
            txtRePassword.Multiline = true;
            txtRePassword.Name = "txtRePassword";
            txtRePassword.Size = new Size(284, 31);
            txtRePassword.TabIndex = 21;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(311, 214);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(284, 34);
            txtPassword.TabIndex = 20;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(311, 146);
            txtUserName.Multiline = true;
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(284, 27);
            txtUserName.TabIndex = 18;
            // 
            // lblUserName
            // 
            lblUserName.Font = new Font("Segoe UI", 12F);
            lblUserName.Location = new Point(107, 132);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(198, 49);
            lblUserName.TabIndex = 17;
            lblUserName.Text = "User Name";
            lblUserName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPassword
            // 
            lblPassword.Font = new Font("Segoe UI", 12F);
            lblPassword.Location = new Point(107, 198);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(198, 53);
            lblPassword.TabIndex = 15;
            lblPassword.Text = "Password";
            lblPassword.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.Font = new Font("Segoe UI", 12F);
            lblConfirmPassword.Location = new Point(74, 269);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(231, 66);
            lblConfirmPassword.TabIndex = 14;
            lblConfirmPassword.Text = "Confirm Password";
            lblConfirmPassword.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(74, 40);
            label1.Name = "label1";
            label1.Size = new Size(652, 72);
            label1.TabIndex = 13;
            label1.Text = "Register Your Account";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblReminder);
            Controls.Add(radioBtnTC);
            Controls.Add(btnLogIn);
            Controls.Add(btnRegister);
            Controls.Add(txtRePassword);
            Controls.Add(txtPassword);
            Controls.Add(txtUserName);
            Controls.Add(lblUserName);
            Controls.Add(lblPassword);
            Controls.Add(lblConfirmPassword);
            Controls.Add(label1);
            Name = "RegisterForm";
            Text = "Register Here";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblReminder;
        private RadioButton radioBtnTC;
        private Button btnLogIn;
        private Button btnRegister;
        private TextBox txtRePassword;
        private TextBox txtPassword;
        private TextBox txtUserName;
        private Label lblUserName;
        private Label lblPassword;
        private Label lblConfirmPassword;
        private Label label1;
    }
}
