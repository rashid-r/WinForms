using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinForms_Login.Data;
using WinForms_Login.Models;

namespace WinForms_Login.Forms
{
    public partial class AddEmployeeForm : Form
    {
        private readonly AppDbContext _db;
        public AddEmployeeForm(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
        }

        private void AddEmployeeForm_Load(object sender, EventArgs e)
        {

        }

        private void lbl_addemp_Click(object sender, EventArgs e)
        {

        }

        private async void btn_submit_Click(object sender, EventArgs e)
        {
            string name = txt_name.Text;
            string email = txt_email.Text;
            string department = txt_dprt.Text;
            string fixedsalary = txt_fxdsalary.Text;
            string workingdays = txt_wrkdays.Text;

            if (string.IsNullOrWhiteSpace(txt_name.Text) ||
               string.IsNullOrWhiteSpace(txt_email.Text) ||
               string.IsNullOrWhiteSpace(txt_dprt.Text) ||
               string.IsNullOrWhiteSpace(txt_fxdsalary.Text) ||
               string.IsNullOrWhiteSpace(txt_wrkdays.Text))
            {
                MessageBox.Show("Please fill all fields.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                
            }
            if (!decimal.TryParse(txt_fxdsalary.Text.Trim(), out decimal salary) || salary <= 0)
            {
                MessageBox.Show("Please enter a valid daily salary (positive number).", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            if (!int.TryParse(txt_wrkdays.Text, out int days))
            {
                MessageBox.Show("Please enter a valid number for working days.",
                      "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            var calculateSalary = salary / 30 * days;

            var addemployee = new Employee
            {
                Name = name,
                Email = email,
                Department = department,
                FixedSalary = salary,
                WorkingDays = days,
                CalculatedSalary = calculateSalary,
            };

            _db.Employees.Add(addemployee);
            await _db.SaveChangesAsync();
            MessageBox.Show("Employee Added successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Hide();
        }
    }
}
