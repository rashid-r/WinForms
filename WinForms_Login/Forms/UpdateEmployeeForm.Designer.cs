namespace WinForms_Login.Forms
{
    partial class UpdateEmployeeForm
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
            btn_submit = new Button();
            txt_upd_wrkdays = new TextBox();
            lbl_updwrkdays = new Label();
            txt_upd_fxdsalary = new TextBox();
            lbl_updfxdsalary = new Label();
            txt_upd_dprt = new TextBox();
            lbl_upddprt = new Label();
            txt_upd_empid = new TextBox();
            lbl_updemail = new Label();
            txt_upd_email = new TextBox();
            lbl_upd_empid = new Label();
            lbl_updemp = new Label();
            txt_upd_name = new TextBox();
            lbl_upd_name = new Label();
            SuspendLayout();
            // 
            // btn_submit
            // 
            btn_submit.BackColor = SystemColors.MenuHighlight;
            btn_submit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_submit.Location = new Point(381, 484);
            btn_submit.Name = "btn_submit";
            btn_submit.Size = new Size(107, 43);
            btn_submit.TabIndex = 23;
            btn_submit.Text = "Submit";
            btn_submit.UseVisualStyleBackColor = false;
            btn_submit.Click += btn_submit_Click;
            // 
            // txt_upd_wrkdays
            // 
            txt_upd_wrkdays.Location = new Point(305, 417);
            txt_upd_wrkdays.Name = "txt_upd_wrkdays";
            txt_upd_wrkdays.PlaceholderText = "Enter Total Working days...";
            txt_upd_wrkdays.Size = new Size(266, 27);
            txt_upd_wrkdays.TabIndex = 22;
            // 
            // lbl_updwrkdays
            // 
            lbl_updwrkdays.AutoSize = true;
            lbl_updwrkdays.Location = new Point(206, 424);
            lbl_updwrkdays.Name = "lbl_updwrkdays";
            lbl_updwrkdays.Size = new Size(95, 20);
            lbl_updwrkdays.TabIndex = 21;
            lbl_updwrkdays.Text = "Woking Days";
            // 
            // txt_upd_fxdsalary
            // 
            txt_upd_fxdsalary.Location = new Point(305, 360);
            txt_upd_fxdsalary.Name = "txt_upd_fxdsalary";
            txt_upd_fxdsalary.PlaceholderText = "Enter salary in digits...";
            txt_upd_fxdsalary.Size = new Size(266, 27);
            txt_upd_fxdsalary.TabIndex = 20;
            // 
            // lbl_updfxdsalary
            // 
            lbl_updfxdsalary.AutoSize = true;
            lbl_updfxdsalary.Location = new Point(206, 367);
            lbl_updfxdsalary.Name = "lbl_updfxdsalary";
            lbl_updfxdsalary.Size = new Size(88, 20);
            lbl_updfxdsalary.TabIndex = 19;
            lbl_updfxdsalary.Text = "Fixed Salary";
            // 
            // txt_upd_dprt
            // 
            txt_upd_dprt.Location = new Point(305, 300);
            txt_upd_dprt.Name = "txt_upd_dprt";
            txt_upd_dprt.PlaceholderText = "Enter your department...";
            txt_upd_dprt.Size = new Size(266, 27);
            txt_upd_dprt.TabIndex = 18;
            // 
            // lbl_upddprt
            // 
            lbl_upddprt.AutoSize = true;
            lbl_upddprt.Location = new Point(206, 307);
            lbl_upddprt.Name = "lbl_upddprt";
            lbl_upddprt.Size = new Size(89, 20);
            lbl_upddprt.TabIndex = 17;
            lbl_upddprt.Text = "Department";
            // 
            // txt_upd_empid
            // 
            txt_upd_empid.Location = new Point(305, 127);
            txt_upd_empid.Name = "txt_upd_empid";
            txt_upd_empid.PlaceholderText = "Enter Employee Id";
            txt_upd_empid.Size = new Size(266, 27);
            txt_upd_empid.TabIndex = 16;
            // 
            // lbl_updemail
            // 
            lbl_updemail.AutoSize = true;
            lbl_updemail.Location = new Point(206, 250);
            lbl_updemail.Name = "lbl_updemail";
            lbl_updemail.Size = new Size(46, 20);
            lbl_updemail.TabIndex = 15;
            lbl_updemail.Text = "Email";
            // 
            // txt_upd_email
            // 
            txt_upd_email.Location = new Point(305, 247);
            txt_upd_email.Name = "txt_upd_email";
            txt_upd_email.PlaceholderText = "example@email.com...";
            txt_upd_email.Size = new Size(266, 27);
            txt_upd_email.TabIndex = 14;
            txt_upd_email.TextChanged += txt_updname_TextChanged;
            // 
            // lbl_upd_empid
            // 
            lbl_upd_empid.AutoSize = true;
            lbl_upd_empid.Location = new Point(206, 130);
            lbl_upd_empid.Name = "lbl_upd_empid";
            lbl_upd_empid.Size = new Size(92, 20);
            lbl_upd_empid.TabIndex = 13;
            lbl_upd_empid.Text = "Employee Id";
            // 
            // lbl_updemp
            // 
            lbl_updemp.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbl_updemp.BackColor = SystemColors.ActiveCaption;
            lbl_updemp.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lbl_updemp.Location = new Point(2, 0);
            lbl_updemp.Name = "lbl_updemp";
            lbl_updemp.Size = new Size(766, 79);
            lbl_updemp.TabIndex = 12;
            lbl_updemp.Text = "Update Employee";
            lbl_updemp.TextAlign = ContentAlignment.MiddleCenter;
            lbl_updemp.Click += lbl_updemp_Click;
            // 
            // txt_upd_name
            // 
            txt_upd_name.Location = new Point(305, 190);
            txt_upd_name.Name = "txt_upd_name";
            txt_upd_name.PlaceholderText = "Enter your name...";
            txt_upd_name.Size = new Size(266, 27);
            txt_upd_name.TabIndex = 25;
            // 
            // lbl_upd_name
            // 
            lbl_upd_name.AutoSize = true;
            lbl_upd_name.Location = new Point(206, 193);
            lbl_upd_name.Name = "lbl_upd_name";
            lbl_upd_name.Size = new Size(49, 20);
            lbl_upd_name.TabIndex = 24;
            lbl_upd_name.Text = "Name";
            // 
            // UpdateEmployeeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(767, 581);
            Controls.Add(txt_upd_name);
            Controls.Add(lbl_upd_name);
            Controls.Add(btn_submit);
            Controls.Add(txt_upd_wrkdays);
            Controls.Add(lbl_updwrkdays);
            Controls.Add(txt_upd_fxdsalary);
            Controls.Add(lbl_updfxdsalary);
            Controls.Add(txt_upd_dprt);
            Controls.Add(lbl_upddprt);
            Controls.Add(txt_upd_empid);
            Controls.Add(lbl_updemail);
            Controls.Add(txt_upd_email);
            Controls.Add(lbl_upd_empid);
            Controls.Add(lbl_updemp);
            Name = "UpdateEmployeeForm";
            Text = "UpdateEmployeeForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_submit;
        private TextBox txt_upd_wrkdays;
        private Label lbl_updwrkdays;
        private TextBox txt_upd_fxdsalary;
        private Label lbl_updfxdsalary;
        private TextBox txt_upd_dprt;
        private Label lbl_upddprt;
        private TextBox txt_upd_empid;
        private Label lbl_updemail;
        private TextBox txt_upd_email;
        private Label lbl_upd_empid;
        private Label lbl_updemp;
        private TextBox txt_upd_name;
        private Label lbl_upd_name;
    }
}