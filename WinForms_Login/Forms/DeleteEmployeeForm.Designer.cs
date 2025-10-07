namespace WinForms_Login.Forms
{
    partial class DeleteEmployeeForm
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
            txt_dlt_empid = new TextBox();
            lbl_dlt_empid = new Label();
            btn_srch_submit = new Button();
            txt_dlt_dprt = new TextBox();
            lbl_dlt_dprt = new Label();
            txt_dlt_email = new TextBox();
            lbl_dlt_email = new Label();
            txt_dlt_name = new TextBox();
            lbl_dlt_name = new Label();
            lbl_dlt_emp = new Label();
            SuspendLayout();
            // 
            // txt_dlt_empid
            // 
            txt_dlt_empid.Location = new Point(276, 143);
            txt_dlt_empid.Name = "txt_dlt_empid";
            txt_dlt_empid.PlaceholderText = "Enter Employee Id...";
            txt_dlt_empid.Size = new Size(266, 27);
            txt_dlt_empid.TabIndex = 35;
            // 
            // lbl_dlt_empid
            // 
            lbl_dlt_empid.AutoSize = true;
            lbl_dlt_empid.Location = new Point(177, 150);
            lbl_dlt_empid.Name = "lbl_dlt_empid";
            lbl_dlt_empid.Size = new Size(92, 20);
            lbl_dlt_empid.TabIndex = 34;
            lbl_dlt_empid.Text = "Employee Id";
            // 
            // btn_srch_submit
            // 
            btn_srch_submit.BackColor = Color.Red;
            btn_srch_submit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_srch_submit.Location = new Point(331, 383);
            btn_srch_submit.Name = "btn_srch_submit";
            btn_srch_submit.Size = new Size(107, 43);
            btn_srch_submit.TabIndex = 33;
            btn_srch_submit.Text = "Submit";
            btn_srch_submit.UseVisualStyleBackColor = false;
            btn_srch_submit.Click += btn_srch_submit_Click;
            // 
            // txt_dlt_dprt
            // 
            txt_dlt_dprt.Location = new Point(276, 308);
            txt_dlt_dprt.Name = "txt_dlt_dprt";
            txt_dlt_dprt.PlaceholderText = "Enter your department...";
            txt_dlt_dprt.Size = new Size(266, 27);
            txt_dlt_dprt.TabIndex = 32;
            // 
            // lbl_dlt_dprt
            // 
            lbl_dlt_dprt.AutoSize = true;
            lbl_dlt_dprt.Location = new Point(177, 315);
            lbl_dlt_dprt.Name = "lbl_dlt_dprt";
            lbl_dlt_dprt.Size = new Size(89, 20);
            lbl_dlt_dprt.TabIndex = 31;
            lbl_dlt_dprt.Text = "Department";
            // 
            // txt_dlt_email
            // 
            txt_dlt_email.Location = new Point(276, 251);
            txt_dlt_email.Name = "txt_dlt_email";
            txt_dlt_email.PlaceholderText = "example@mail.com";
            txt_dlt_email.Size = new Size(266, 27);
            txt_dlt_email.TabIndex = 30;
            // 
            // lbl_dlt_email
            // 
            lbl_dlt_email.AutoSize = true;
            lbl_dlt_email.Location = new Point(177, 258);
            lbl_dlt_email.Name = "lbl_dlt_email";
            lbl_dlt_email.Size = new Size(46, 20);
            lbl_dlt_email.TabIndex = 29;
            lbl_dlt_email.Text = "Email";
            // 
            // txt_dlt_name
            // 
            txt_dlt_name.Location = new Point(276, 198);
            txt_dlt_name.Name = "txt_dlt_name";
            txt_dlt_name.PlaceholderText = "Enter your name...";
            txt_dlt_name.Size = new Size(266, 27);
            txt_dlt_name.TabIndex = 28;
            // 
            // lbl_dlt_name
            // 
            lbl_dlt_name.AutoSize = true;
            lbl_dlt_name.Location = new Point(177, 205);
            lbl_dlt_name.Name = "lbl_dlt_name";
            lbl_dlt_name.Size = new Size(49, 20);
            lbl_dlt_name.TabIndex = 27;
            lbl_dlt_name.Text = "Name";
            // 
            // lbl_dlt_emp
            // 
            lbl_dlt_emp.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbl_dlt_emp.BackColor = SystemColors.ActiveCaption;
            lbl_dlt_emp.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lbl_dlt_emp.Location = new Point(1, 9);
            lbl_dlt_emp.Name = "lbl_dlt_emp";
            lbl_dlt_emp.Size = new Size(705, 79);
            lbl_dlt_emp.TabIndex = 26;
            lbl_dlt_emp.Text = "Delete Employee";
            lbl_dlt_emp.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DeleteEmployeeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(718, 478);
            Controls.Add(txt_dlt_empid);
            Controls.Add(lbl_dlt_empid);
            Controls.Add(btn_srch_submit);
            Controls.Add(txt_dlt_dprt);
            Controls.Add(lbl_dlt_dprt);
            Controls.Add(txt_dlt_email);
            Controls.Add(lbl_dlt_email);
            Controls.Add(txt_dlt_name);
            Controls.Add(lbl_dlt_name);
            Controls.Add(lbl_dlt_emp);
            Name = "DeleteEmployeeForm";
            Text = "DeleteEmployeeForm";
            Load += DeleteEmployeeForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_dlt_empid;
        private Label lbl_dlt_empid;
        private Button btn_srch_submit;
        private TextBox txt_dlt_dprt;
        private Label lbl_dlt_dprt;
        private TextBox txt_dlt_email;
        private Label lbl_dlt_email;
        private TextBox txt_dlt_name;
        private Label lbl_dlt_name;
        private Label lbl_dlt_emp;
    }
}