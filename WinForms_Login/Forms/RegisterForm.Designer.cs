namespace WinForms_Login.Forms
{
    partial class RegisterForm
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
            reg_Login = new Button();
            Register = new Button();
            reg_txt_password = new TextBox();
            password = new Label();
            reg_txt_username = new TextBox();
            reg_lbl_name = new Label();
            reg_txt_email = new TextBox();
            signup_txt_email = new Label();
            SuspendLayout();
            // 
            // reg_Login
            // 
            reg_Login.BackColor = SystemColors.InactiveCaption;
            reg_Login.Location = new Point(298, 288);
            reg_Login.Name = "reg_Login";
            reg_Login.Size = new Size(106, 46);
            reg_Login.TabIndex = 12;
            reg_Login.Text = "Login";
            reg_Login.UseVisualStyleBackColor = false;
            reg_Login.Click += reg_Login_Click;
            // 
            // Register
            // 
            Register.BackColor = SystemColors.ActiveCaption;
            Register.Location = new Point(150, 288);
            Register.Name = "Register";
            Register.Size = new Size(106, 46);
            Register.TabIndex = 11;
            Register.Text = "Register";
            Register.UseVisualStyleBackColor = false;
            Register.Click += Register_Click;
            // 
            // reg_txt_password
            // 
            reg_txt_password.Location = new Point(150, 206);
            reg_txt_password.Name = "reg_txt_password";
            reg_txt_password.PlaceholderText = "Enter your Password...";
            reg_txt_password.Size = new Size(254, 27);
            reg_txt_password.TabIndex = 10;
            reg_txt_password.TextChanged += login_txt_password_TextChanged;
            // 
            // password
            // 
            password.AutoSize = true;
            password.Location = new Point(70, 208);
            password.Name = "password";
            password.Size = new Size(70, 20);
            password.TabIndex = 9;
            password.Text = "Password";
            // 
            // reg_txt_username
            // 
            reg_txt_username.Location = new Point(150, 80);
            reg_txt_username.Name = "reg_txt_username";
            reg_txt_username.PlaceholderText = "Enter your UserName...";
            reg_txt_username.Size = new Size(254, 27);
            reg_txt_username.TabIndex = 8;
            // 
            // reg_lbl_name
            // 
            reg_lbl_name.AutoSize = true;
            reg_lbl_name.Location = new Point(70, 83);
            reg_lbl_name.Name = "reg_lbl_name";
            reg_lbl_name.Size = new Size(78, 20);
            reg_lbl_name.TabIndex = 7;
            reg_lbl_name.Text = "UserName";
            // 
            // reg_txt_email
            // 
            reg_txt_email.Location = new Point(150, 144);
            reg_txt_email.Name = "reg_txt_email";
            reg_txt_email.PlaceholderText = "Enter your EmailAddress...";
            reg_txt_email.Size = new Size(254, 27);
            reg_txt_email.TabIndex = 14;
            // 
            // signup_txt_email
            // 
            signup_txt_email.AutoSize = true;
            signup_txt_email.Location = new Point(70, 147);
            signup_txt_email.Name = "signup_txt_email";
            signup_txt_email.Size = new Size(46, 20);
            signup_txt_email.TabIndex = 13;
            signup_txt_email.Text = "Email";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(481, 395);
            Controls.Add(reg_txt_email);
            Controls.Add(signup_txt_email);
            Controls.Add(reg_Login);
            Controls.Add(Register);
            Controls.Add(reg_txt_password);
            Controls.Add(password);
            Controls.Add(reg_txt_username);
            Controls.Add(reg_lbl_name);
            Name = "RegisterForm";
            Text = "RegisterForm";
            Load += RegisterForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button reg_Login;
        private Button Register;
        private TextBox reg_txt_password;
        private Label password;
        private TextBox reg_txt_username;
        private Label reg_lbl_name;
        private TextBox reg_txt_email;
        private Label signup_txt_email;
    }
}