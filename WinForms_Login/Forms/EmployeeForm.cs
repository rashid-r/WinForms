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
using WinForms_Login.Models;

namespace WinForms_Login.Forms
{
    public partial class EmployeeForm : Form
    {
        private readonly AppDbContext _db;
        private List<Employee> _employees;
        public EmployeeForm(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
            LoadAllEmployees();
        }
        public EmployeeForm(List<Employee> employees)
        {
            InitializeComponent();
            _employees = employees;
            dataGridView1.DataSource = _employees; 
        }
        private async void LoadAllEmployees()
        {
            _employees = await _db.Employees.ToListAsync();
            dataGridView1.DataSource = _employees;
        }
        public void btn_Add_Click(object sender, EventArgs e)
        {
            var add = new AddEmployeeForm(_db);
            add.ShowDialog();
            LoadEmployees();
        }
        public void btn_Update_Click(object sender, EventArgs e)
        {
            var update = new UpdateEmployeeForm(_db);
            update.ShowDialog();
        }
        public void btn_Search_Click(object sender, EventArgs e)
        {
            var search = new SearchEmployeeForm(_db);
            search.ShowDialog();
            this.Hide();
        }
        public void btn_Delete_Click(object sender, EventArgs e)
        {
            var delete = new DeleteEmployeeForm(_db);
            delete.ShowDialog();
            LoadEmployees();
        }
        public void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
        public void EmployeeForm_Load(object sender, EventArgs e)
        {
            LoadEmployees();
        }
        private async void LoadEmployees()
        {
            try
            {
                var employees = await _db.Employees.ToListAsync();
                dataGridView1.DataSource = employees;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading employees: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
