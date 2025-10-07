namespace WinForms_Login
{
    partial class LoginForm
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
            name = new Label();
            login_txt_name = new TextBox();
            login_txt_password = new TextBox();
            password = new Label();
            Register = new Button();
            Login = new Button();
            SuspendLayout();
            // 
            // name
            // 
            name.AutoSize = true;
            name.Location = new Point(74, 76);
            name.Name = "name";
            name.Size = new Size(49, 20);
            name.TabIndex = 0;
            name.Text = "Name";
            // 
            // login_txt_name
            // 
            login_txt_name.Location = new Point(154, 73);
            login_txt_name.Name = "login_txt_name";
            login_txt_name.PlaceholderText = "Enter your UserName...";
            login_txt_name.Size = new Size(254, 27);
            login_txt_name.TabIndex = 1;
            // 
            // login_txt_password
            // 
            login_txt_password.Location = new Point(154, 138);
            login_txt_password.Name = "login_txt_password";
            login_txt_password.PlaceholderText = "Enter your Password...";
            login_txt_password.Size = new Size(254, 27);
            login_txt_password.TabIndex = 3;
            // 
            // password
            // 
            password.AutoSize = true;
            password.Location = new Point(74, 141);
            password.Name = "password";
            password.Size = new Size(70, 20);
            password.TabIndex = 2;
            password.Text = "Password";
            // 
            // Register
            // 
            Register.BackColor = SystemColors.GradientInactiveCaption;
            Register.Location = new Point(302, 211);
            Register.Name = "Register";
            Register.Size = new Size(106, 46);
            Register.TabIndex = 5;
            Register.Text = "Register";
            Register.UseVisualStyleBackColor = false;
            Register.Click += Register_Click;
            // 
            // Login
            // 
            Login.BackColor = SystemColors.ActiveCaption;
            Login.Location = new Point(154, 211);
            Login.Name = "Login";
            Login.Size = new Size(106, 46);
            Login.TabIndex = 6;
            Login.Text = "Login";
            Login.UseVisualStyleBackColor = false;
            Login.Click += Login_Click_1;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(495, 335);
            Controls.Add(Login);
            Controls.Add(Register);
            Controls.Add(login_txt_password);
            Controls.Add(password);
            Controls.Add(login_txt_name);
            Controls.Add(name);
            Name = "LoginForm";
            Text = "Form1";
            Load += LoginForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label name;
        private TextBox login_txt_name;
        private TextBox login_txt_password;
        private Label password;
        private Button Register;
        private Button Login;
    }
}
