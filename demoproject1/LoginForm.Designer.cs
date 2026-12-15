namespace demoproject1
{
    partial class LoginForm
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
            pnlLeft = new Panel();
            lblIcon = new Label();
            lblAppName = new Label();
            lblTagline = new Label();
            lblWelcome = new Label();
            lblSubtitle = new Label();
            label1 = new Label();
            txtUsername = new TextBox();
            label2 = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            lblFooter = new Label();
            pnlLeft.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.Teal;
            pnlLeft.Controls.Add(lblTagline);
            pnlLeft.Controls.Add(lblAppName);
            pnlLeft.Controls.Add(lblIcon);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(320, 480);
            pnlLeft.TabIndex = 0;
            // 
            // lblIcon
            // 
            lblIcon.Font = new Font("Segoe MDL2 Assets", 60F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIcon.ForeColor = Color.White;
            lblIcon.Location = new Point(0, 110);
            lblIcon.Name = "lblIcon";
            lblIcon.Size = new Size(320, 110);
            lblIcon.TabIndex = 0;
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAppName
            // 
            lblAppName.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(0, 230);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(320, 45);
            lblAppName.TabIndex = 1;
            lblAppName.Text = "User Manager";
            lblAppName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTagline
            // 
            lblTagline.ForeColor = Color.White;
            lblTagline.Location = new Point(0, 278);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(320, 25);
            lblTagline.TabIndex = 2;
            lblTagline.Text = "Sign in to manage users";
            lblTagline.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(51, 51, 51);
            lblWelcome.Location = new Point(370, 60);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(203, 37);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Welcome back";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.FromArgb(110, 110, 110);
            lblSubtitle.Location = new Point(372, 105);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(216, 17);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Enter your username and password";
            lblSubtitle.Click += lblSubtitle_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(372, 150);
            label1.Name = "label1";
            label1.Size = new Size(69, 17);
            label1.TabIndex = 3;
            label1.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(372, 175);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(300, 29);
            txtUsername.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(372, 220);
            label2.Name = "label2";
            label2.Size = new Size(66, 17);
            label2.TabIndex = 5;
            label2.Text = "Password\t";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(372, 245);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(300, 29);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(372, 285);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(119, 21);
            chkShowPassword.TabIndex = 7;
            chkShowPassword.Text = "Show password\t";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Teal;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(372, 325);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(300, 45);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // lblFooter
            // 
            lblFooter.AutoSize = true;
            lblFooter.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFooter.ForeColor = Color.FromArgb(110, 110, 110);
            lblFooter.Location = new Point(372, 430);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(100, 15);
            lblFooter.TabIndex = 9;
            lblFooter.Text = "OOP2 Lab Project";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 480);
            Controls.Add(lblFooter);
            Controls.Add(btnLogin);
            Controls.Add(chkShowPassword);
            Controls.Add(txtPassword);
            Controls.Add(label2);
            Controls.Add(txtUsername);
            Controls.Add(label1);
            Controls.Add(lblSubtitle);
            Controls.Add(lblWelcome);
            Controls.Add(pnlLeft);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MaximumSize = new Size(816, 519);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += LoginForm_Load;
            pnlLeft.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlLeft;
        private Label lblAppName;
        private Label lblIcon;
        private Label lblTagline;
        private Label lblWelcome;
        private Label lblSubtitle;
        private Label label1;
        private TextBox txtUsername;
        private Label label2;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnLogin;
        private Label lblFooter;
    }
}