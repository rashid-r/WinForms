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
    public partial class UpdateEmployeeForm : Form
    {
        private readonly AppDbContext _db;
        public UpdateEmployeeForm(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
        }

        private void lbl_updemp_Click(object sender, EventArgs e)
        {

        }

        private async void btn_submit_Click(object sender, EventArgs e)
        {
            string id = txt_upd_empid.Text;
            string name = txt_upd_name.Text;
            string email = txt_upd_email.Text;
            string department = txt_upd_dprt.Text;
            string fixedsalary = txt_upd_fxdsalary.Text;
            string workingdays = txt_upd_wrkdays.Text;

            if (string.IsNullOrWhiteSpace(txt_upd_email.Text) ||
               string.IsNullOrWhiteSpace(txt_upd_empid.Text) ||
               string.IsNullOrWhiteSpace(txt_upd_dprt.Text) ||
               string.IsNullOrWhiteSpace(txt_upd_fxdsalary.Text) ||
               string.IsNullOrWhiteSpace(txt_upd_wrkdays.Text))
            {
                MessageBox.Show("Please fill all fields.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txt_upd_fxdsalary.Text.Trim(), out decimal salary) || salary <= 0)
            {
                MessageBox.Show("Please enter a valid daily salary (positive number).", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txt_upd_wrkdays.Text, out int days))
            {
                MessageBox.Show("Please enter a valid number for working days.",
                      "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txt_upd_empid.Text, out int employeeId))
            {
                MessageBox.Show("Please enter a valid number.",
                      "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var calculateSalary = salary / 30 * days;

            var existingEmployee = await _db.Employees.FindAsync(employeeId);
            if (existingEmployee != null)
            {
                existingEmployee.Name = name;
                existingEmployee.Email = email;
                existingEmployee.Department = department;
                existingEmployee.FixedSalary = salary;
                existingEmployee.WorkingDays = days;
                existingEmployee.CalculatedSalary = calculateSalary;

                _db.Employees.Update(existingEmployee);
                await _db.SaveChangesAsync();
                MessageBox.Show("Employee updated successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
            }
        }

        private void txt_updname_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
