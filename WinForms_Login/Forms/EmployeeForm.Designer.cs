namespace WinForms_Login.Forms
{
    partial class EmployeeForm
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
            lbl_emp_heading = new Label();
            btn_add = new Button();
            btn_edit = new Button();
            btn_delete = new Button();
            btn_search = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lbl_emp_heading
            // 
            lbl_emp_heading.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbl_emp_heading.BackColor = SystemColors.ActiveCaption;
            lbl_emp_heading.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lbl_emp_heading.Location = new Point(0, 0);
            lbl_emp_heading.Name = "lbl_emp_heading";
            lbl_emp_heading.RightToLeft = RightToLeft.No;
            lbl_emp_heading.Size = new Size(946, 48);
            lbl_emp_heading.TabIndex = 0;
            lbl_emp_heading.Text = "List of Employees";
            lbl_emp_heading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btn_add
            // 
            btn_add.BackColor = Color.Lime;
            btn_add.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn_add.Location = new Point(0, 52);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(101, 34);
            btn_add.TabIndex = 1;
            btn_add.Text = "Add ";
            btn_add.UseVisualStyleBackColor = false;
            btn_add.Click += this.btn_Add_Click;
            // 
            // btn_edit
            // 
            btn_edit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_edit.BackColor = Color.FromArgb(128, 128, 255);
            btn_edit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn_edit.Location = new Point(726, 52);
            btn_edit.Name = "btn_edit";
            btn_edit.Size = new Size(108, 34);
            btn_edit.TabIndex = 2;
            btn_edit.Text = "Edit";
            btn_edit.UseVisualStyleBackColor = false;
            btn_edit.Click += this.btn_Update_Click;
            // 
            // btn_delete
            // 
            btn_delete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_delete.BackColor = Color.Red;
            btn_delete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn_delete.Location = new Point(841, 52);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(105, 34);
            btn_delete.TabIndex = 3;
            btn_delete.Text = "Delete";
            btn_delete.UseVisualStyleBackColor = false;
            btn_delete.Click += this.btn_Delete_Click;
            // 
            // btn_search
            // 
            btn_search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_search.BackColor = Color.Yellow;
            btn_search.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn_search.Location = new Point(626, 52);
            btn_search.Name = "btn_search";
            btn_search.Size = new Size(93, 34);
            btn_search.TabIndex = 4;
            btn_search.Text = "Search";
            btn_search.UseVisualStyleBackColor = false;
            btn_search.Click += this.btn_Search_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.BackgroundColor = SystemColors.GradientActiveCaption;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 92);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(946, 524);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellContentClick += this.dataGridView1_CellContentClick;
            // 
            // EmployeeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(946, 616);
            Controls.Add(dataGridView1);
            Controls.Add(btn_search);
            Controls.Add(btn_delete);
            Controls.Add(btn_edit);
            Controls.Add(btn_add);
            Controls.Add(lbl_emp_heading);
            Name = "EmployeeForm";
            Text = "Employee";
            Load += this.EmployeeForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lbl_emp_heading;
        private Button btn_add;
        private Button btn_edit;
        private Button btn_delete;
        private Button btn_search;
        private DataGridView dataGridView1;
    }
}