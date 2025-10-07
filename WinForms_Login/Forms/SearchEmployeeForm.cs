using Microsoft.EntityFrameworkCore;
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
    public partial class SearchEmployeeForm : Form
    {
        private readonly AppDbContext _db;

        public SearchEmployeeForm(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
        }

        private void lbl_fxdsalary_Click(object sender, EventArgs e)
        {

        }

        private void SearchEmployeeForm_Load(object sender, EventArgs e)
        {

        }

        private async void btn_srch_submit_Click(object sender, EventArgs e)
        {
            string employeeId = txt_srch_empid.Text;
            string name = txt_srch_name.Text;
            string email = txt_srch_email.Text;
            string department = txt_srch_dprt.Text;

            var query = _db.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(employeeId) && int.TryParse(employeeId, out int id))
            {
                query = query.Where(e => e.Id == id);
            }
            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(e => e.Name.Contains(name));
            }
            if (!string.IsNullOrWhiteSpace(email))
            {
                query = query.Where(e => e.Email.Contains(email));
            }
            if (!string.IsNullOrWhiteSpace(department))
            {
                query = query.Where(e => e.Department.Contains(department));
            }

            var results = await query.ToListAsync();

            if (results.Any())
            {
                var employeeForm = new EmployeeForm(results);
                employeeForm.Show();
                this.Close(); 
            }
            else
            {
                MessageBox.Show("No employees found matching your criteria.", "Search Results",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
