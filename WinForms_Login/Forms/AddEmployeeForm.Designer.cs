namespace WinForms_Login.Forms
{
    partial class AddEmployeeForm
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
            lbl_addemp = new Label();
            lbl_name = new Label();
            txt_name = new TextBox();
            txt_email = new TextBox();
            lbl_email = new Label();
            txt_dprt = new TextBox();
            lbl_dprt = new Label();
            txt_fxdsalary = new TextBox();
            lbl_fxdsalary = new Label();
            txt_wrkdays = new TextBox();
            lbl_wrkdays = new Label();
            btn_submit = new Button();
            SuspendLayout();
            // 
            // lbl_addemp
            // 
            lbl_addemp.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbl_addemp.BackColor = SystemColors.ActiveCaption;
            lbl_addemp.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lbl_addemp.Location = new Point(0, 0);
            lbl_addemp.Name = "lbl_addemp";
            lbl_addemp.Size = new Size(718, 79);
            lbl_addemp.TabIndex = 0;
            lbl_addemp.Text = "Add Employee";
            lbl_addemp.TextAlign = ContentAlignment.MiddleCenter;
            lbl_addemp.Click += lbl_addemp_Click;
            // 
            // lbl_name
            // 
            lbl_name.AutoSize = true;
            lbl_name.Location = new Point(165, 130);
            lbl_name.Name = "lbl_name";
            lbl_name.Size = new Size(49, 20);
            lbl_name.TabIndex = 1;
            lbl_name.Text = "Name";
            // 
            // txt_name
            // 
            txt_name.Location = new Point(264, 123);
            txt_name.Name = "txt_name";
            txt_name.PlaceholderText = "Enter your name...";
            txt_name.Size = new Size(266, 27);
            txt_name.TabIndex = 2;
            // 
            // txt_email
            // 
            txt_email.Location = new Point(264, 176);
            txt_email.Name = "txt_email";
            txt_email.PlaceholderText = "example@mail.com";
            txt_email.Size = new Size(266, 27);
            txt_email.TabIndex = 4;
            // 
            // lbl_email
            // 
            lbl_email.AutoSize = true;
            lbl_email.Location = new Point(165, 183);
            lbl_email.Name = "lbl_email";
            lbl_email.Size = new Size(46, 20);
            lbl_email.TabIndex = 3;
            lbl_email.Text = "Email";
            // 
            // txt_dprt
            // 
            txt_dprt.Location = new Point(264, 233);
            txt_dprt.Name = "txt_dprt";
            txt_dprt.PlaceholderText = "Enter your department...";
            txt_dprt.Size = new Size(266, 27);
            txt_dprt.TabIndex = 6;
            // 
            // lbl_dprt
            // 
            lbl_dprt.AutoSize = true;
            lbl_dprt.Location = new Point(165, 240);
            lbl_dprt.Name = "lbl_dprt";
            lbl_dprt.Size = new Size(89, 20);
            lbl_dprt.TabIndex = 5;
            lbl_dprt.Text = "Department";
            // 
            // txt_fxdsalary
            // 
            txt_fxdsalary.Location = new Point(264, 293);
            txt_fxdsalary.Name = "txt_fxdsalary";
            txt_fxdsalary.PlaceholderText = "Enter salary in digits...";
            txt_fxdsalary.Size = new Size(266, 27);
            txt_fxdsalary.TabIndex = 8;
            // 
            // lbl_fxdsalary
            // 
            lbl_fxdsalary.AutoSize = true;
            lbl_fxdsalary.Location = new Point(165, 300);
            lbl_fxdsalary.Name = "lbl_fxdsalary";
            lbl_fxdsalary.Size = new Size(88, 20);
            lbl_fxdsalary.TabIndex = 7;
            lbl_fxdsalary.Text = "Fixed Salary";
            // 
            // txt_wrkdays
            // 
            txt_wrkdays.Location = new Point(264, 350);
            txt_wrkdays.Name = "txt_wrkdays";
            txt_wrkdays.PlaceholderText = "Enter Total Working days...";
            txt_wrkdays.Size = new Size(266, 27);
            txt_wrkdays.TabIndex = 10;
            // 
            // lbl_wrkdays
            // 
            lbl_wrkdays.AutoSize = true;
            lbl_wrkdays.Location = new Point(165, 357);
            lbl_wrkdays.Name = "lbl_wrkdays";
            lbl_wrkdays.Size = new Size(95, 20);
            lbl_wrkdays.TabIndex = 9;
            lbl_wrkdays.Text = "Woking Days";
            // 
            // btn_submit
            // 
            btn_submit.BackColor = Color.Lime;
            btn_submit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_submit.Location = new Point(336, 407);
            btn_submit.Name = "btn_submit";
            btn_submit.Size = new Size(107, 43);
            btn_submit.TabIndex = 11;
            btn_submit.Text = "Submit";
            btn_submit.UseVisualStyleBackColor = false;
            btn_submit.Click += btn_submit_Click;
            // 
            // AddEmployeeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(718, 487);
            Controls.Add(btn_submit);
            Controls.Add(txt_wrkdays);
            Controls.Add(lbl_wrkdays);
            Controls.Add(txt_fxdsalary);
            Controls.Add(lbl_fxdsalary);
            Controls.Add(txt_dprt);
            Controls.Add(lbl_dprt);
            Controls.Add(txt_email);
            Controls.Add(lbl_email);
            Controls.Add(txt_name);
            Controls.Add(lbl_name);
            Controls.Add(lbl_addemp);
            Name = "AddEmployeeForm";
            Text = "AddEmployeeForm";
            Load += AddEmployeeForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_addemp;
        private Label lbl_name;
        private TextBox txt_name;
        private TextBox txt_email;
        private Label lbl_email;
        private TextBox txt_dprt;
        private Label lbl_dprt;
        private TextBox txt_fxdsalary;
        private Label lbl_fxdsalary;
        private TextBox txt_wrkdays;
        private Label lbl_wrkdays;
        private Button btn_submit;
    }
}