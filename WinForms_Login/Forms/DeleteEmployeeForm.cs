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

namespace WinForms_Login.Forms
{
    public partial class DeleteEmployeeForm : Form
    {
        private readonly AppDbContext _db;
        public DeleteEmployeeForm(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
        }

        private void DeleteEmployeeForm_Load(object sender, EventArgs e)
        {

        }

        private async void btn_srch_submit_Click(object sender, EventArgs e)
        {
            string employeeId = txt_dlt_empid.Text;
            string name = txt_dlt_name.Text;
            string email = txt_dlt_email.Text;
            string department = txt_dlt_dprt.Text;

            if (string.IsNullOrWhiteSpace(employeeId) || !int.TryParse(employeeId, out int id))
            {
                MessageBox.Show("Please enter a valid Employee ID.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var employee = await _db.Employees.FindAsync(id);
            if (employee == null)
            {
                MessageBox.Show("Employee not found.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!string.IsNullOrWhiteSpace(name) && employee.Name != name)
            {
                MessageBox.Show("Employee name does not match.", "Verification Failed",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to delete {employee.Name}?",
                                       "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _db.Employees.Remove(employee);
                await _db.SaveChangesAsync();
                MessageBox.Show("Employee deleted successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
            }
        }
    }
}
