namespace UserInterface
{
    partial class RegistrationForm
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
            txtUser = new TextBox();
            username = new Label();
            linkLogin = new LinkLabel();
            btnRegister = new Button();
            email = new Label();
            pass = new Label();
            conPass = new Label();
            label5 = new Label();
            txtEmail = new TextBox();
            txtPass = new TextBox();
            txtConPass = new TextBox();
            SuspendLayout();
            // 
            // txtUser
            // 
            txtUser.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUser.Location = new Point(390, 29);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(295, 34);
            txtUser.TabIndex = 0;
            // 
            // username
            // 
            username.AutoSize = true;
            username.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            username.Location = new Point(175, 32);
            username.Name = "username";
            username.Size = new Size(116, 28);
            username.TabIndex = 1;
            username.Text = "User Name";
            // 
            // linkLogin
            // 
            linkLogin.AutoSize = true;
            linkLogin.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkLogin.Location = new Point(622, 414);
            linkLogin.Name = "linkLogin";
            linkLogin.Size = new Size(63, 28);
            linkLogin.TabIndex = 2;
            linkLogin.TabStop = true;
            linkLogin.Text = "Login";
            linkLogin.LinkClicked += linkLogin_LinkClicked;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.Lime;
            btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.Location = new Point(578, 362);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(107, 36);
            btnRegister.TabIndex = 3;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // email
            // 
            email.AutoSize = true;
            email.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            email.Location = new Point(175, 118);
            email.Name = "email";
            email.Size = new Size(64, 28);
            email.TabIndex = 4;
            email.Text = "Email";
            // 
            // pass
            // 
            pass.AutoSize = true;
            pass.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pass.Location = new Point(175, 208);
            pass.Name = "pass";
            pass.Size = new Size(101, 28);
            pass.TabIndex = 5;
            pass.Text = "Password";
            // 
            // conPass
            // 
            conPass.AutoSize = true;
            conPass.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            conPass.Location = new Point(175, 292);
            conPass.Name = "conPass";
            conPass.Size = new Size(183, 28);
            conPass.TabIndex = 6;
            conPass.Text = "Confirm Password";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(373, 414);
            label5.Name = "label5";
            label5.Size = new Size(242, 28);
            label5.TabIndex = 7;
            label5.Text = "Already have an account?";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(390, 115);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(295, 34);
            txtEmail.TabIndex = 8;
            // 
            // txtPass
            // 
            txtPass.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPass.Location = new Point(390, 208);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(295, 34);
            txtPass.TabIndex = 9;
            txtPass.TextChanged += txtPass_TextChanged;
            // 
            // txtConPass
            // 
            txtConPass.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtConPass.Location = new Point(390, 286);
            txtConPass.Name = "txtConPass";
            txtConPass.Size = new Size(295, 34);
            txtConPass.TabIndex = 10;
            // 
            // RegistrationForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(800, 450);
            Controls.Add(txtConPass);
            Controls.Add(txtPass);
            Controls.Add(txtEmail);
            Controls.Add(label5);
            Controls.Add(conPass);
            Controls.Add(pass);
            Controls.Add(email);
            Controls.Add(btnRegister);
            Controls.Add(linkLogin);
            Controls.Add(username);
            Controls.Add(txtUser);
            Name = "RegistrationForm";
            Text = "RegistrationForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUser;
        private Label username;
        private LinkLabel linkLogin;
        private Button btnRegister;
        private Label email;
        private Label pass;
        private Label conPass;
        private Label label5;
        private TextBox txtEmail;
        private TextBox txtPass;
        private TextBox txtConPass;
    }
}