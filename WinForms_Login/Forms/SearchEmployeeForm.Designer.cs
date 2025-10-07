namespace WinForms_Login.Forms
{
    partial class SearchEmployeeForm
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
            btn_srch_submit = new Button();
            txt_srch_dprt = new TextBox();
            lbl_srch_dprt = new Label();
            txt_srch_email = new TextBox();
            lbl_srch_email = new Label();
            txt_srch_name = new TextBox();
            lbl_srch_name = new Label();
            lbl_addemp = new Label();
            txt_srch_empid = new TextBox();
            lbl_srch_empid = new Label();
            SuspendLayout();
            // 
            // btn_srch_submit
            // 
            btn_srch_submit.BackColor = Color.Yellow;
            btn_srch_submit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_srch_submit.Location = new Point(305, 374);
            btn_srch_submit.Name = "btn_srch_submit";
            btn_srch_submit.Size = new Size(107, 43);
            btn_srch_submit.TabIndex = 23;
            btn_srch_submit.Text = "Submit";
            btn_srch_submit.UseVisualStyleBackColor = false;
            btn_srch_submit.Click += btn_srch_submit_Click;
            // 
            // txt_srch_dprt
            // 
            txt_srch_dprt.Location = new Point(250, 299);
            txt_srch_dprt.Name = "txt_srch_dprt";
            txt_srch_dprt.PlaceholderText = "Enter your department...";
            txt_srch_dprt.Size = new Size(266, 27);
            txt_srch_dprt.TabIndex = 18;
            // 
            // lbl_srch_dprt
            // 
            lbl_srch_dprt.AutoSize = true;
            lbl_srch_dprt.Location = new Point(151, 306);
            lbl_srch_dprt.Name = "lbl_srch_dprt";
            lbl_srch_dprt.Size = new Size(89, 20);
            lbl_srch_dprt.TabIndex = 17;
            lbl_srch_dprt.Text = "Department";
            // 
            // txt_srch_email
            // 
            txt_srch_email.Location = new Point(250, 242);
            txt_srch_email.Name = "txt_srch_email";
            txt_srch_email.PlaceholderText = "example@mail.com";
            txt_srch_email.Size = new Size(266, 27);
            txt_srch_email.TabIndex = 16;
            // 
            // lbl_srch_email
            // 
            lbl_srch_email.AutoSize = true;
            lbl_srch_email.Location = new Point(151, 249);
            lbl_srch_email.Name = "lbl_srch_email";
            lbl_srch_email.Size = new Size(46, 20);
            lbl_srch_email.TabIndex = 15;
            lbl_srch_email.Text = "Email";
            // 
            // txt_srch_name
            // 
            txt_srch_name.Location = new Point(250, 189);
            txt_srch_name.Name = "txt_srch_name";
            txt_srch_name.PlaceholderText = "Enter your name...";
            txt_srch_name.Size = new Size(266, 27);
            txt_srch_name.TabIndex = 14;
            // 
            // lbl_srch_name
            // 
            lbl_srch_name.AutoSize = true;
            lbl_srch_name.Location = new Point(151, 196);
            lbl_srch_name.Name = "lbl_srch_name";
            lbl_srch_name.Size = new Size(49, 20);
            lbl_srch_name.TabIndex = 13;
            lbl_srch_name.Text = "Name";
            // 
            // lbl_addemp
            // 
            lbl_addemp.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbl_addemp.BackColor = SystemColors.ActiveCaption;
            lbl_addemp.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lbl_addemp.Location = new Point(-14, 0);
            lbl_addemp.Name = "lbl_addemp";
            lbl_addemp.Size = new Size(715, 79);
            lbl_addemp.TabIndex = 12;
            lbl_addemp.Text = "Search Employee";
            lbl_addemp.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txt_srch_empid
            // 
            txt_srch_empid.Location = new Point(250, 134);
            txt_srch_empid.Name = "txt_srch_empid";
            txt_srch_empid.PlaceholderText = "Enter Employee Id...";
            txt_srch_empid.Size = new Size(266, 27);
            txt_srch_empid.TabIndex = 25;
            // 
            // lbl_srch_empid
            // 
            lbl_srch_empid.AutoSize = true;
            lbl_srch_empid.Location = new Point(151, 141);
            lbl_srch_empid.Name = "lbl_srch_empid";
            lbl_srch_empid.Size = new Size(92, 20);
            lbl_srch_empid.TabIndex = 24;
            lbl_srch_empid.Text = "Employee Id";
            // 
            // SearchEmployeeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(687, 478);
            Controls.Add(txt_srch_empid);
            Controls.Add(lbl_srch_empid);
            Controls.Add(btn_srch_submit);
            Controls.Add(txt_srch_dprt);
            Controls.Add(lbl_srch_dprt);
            Controls.Add(txt_srch_email);
            Controls.Add(lbl_srch_email);
            Controls.Add(txt_srch_name);
            Controls.Add(lbl_srch_name);
            Controls.Add(lbl_addemp);
            Name = "SearchEmployeeForm";
            Text = "SearchEmployeeForm";
            Load += SearchEmployeeForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_srch_submit;
        private TextBox txt_srch_dprt;
        private Label lbl_srch_dprt;
        private TextBox txt_srch_email;
        private Label lbl_srch_email;
        private TextBox txt_srch_name;
        private Label lbl_srch_name;
        private Label lbl_addemp;
        private TextBox txt_srch_empid;
        private Label lbl_srch_empid;
    }
}