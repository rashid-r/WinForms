using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinForms_Login.Data;
using WinForms_Login.Models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WinForms_Login.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly AppDbContext _db;

        public RegisterForm(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
        }

        private void login_txt_password_TextChanged(object sender, EventArgs e)
        {

        }

        private async void Register_Click(object sender, EventArgs e)
        {
            string UserName = reg_txt_username.Text;
            string Password = reg_txt_password.Text;
            string Email = reg_txt_email.Text;

            if (string.IsNullOrEmpty(UserName) ||
                string.IsNullOrEmpty(Password) ||
                string.IsNullOrEmpty(Email))
            {
                MessageBox.Show("Please fill all fields.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!IsValidEmail(Email))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (Password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (await RegisterUserAsync(UserName, Password, Email))
            {
                MessageBox.Show("Registration successful! You can now login.", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);

                //LoginForm loginForm = new LoginForm();

                var loginform = new LoginForm(_db);
                loginform.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Registration failed. User may already exist.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async Task<bool> RegisterUserAsync(string username, string password, string email)
        {
            
            var existingUser = await _db.Users
                .FirstOrDefaultAsync(x => x.Email == email || x.Name == username);

            if (existingUser != null)
            {
                return false; 
            }

            var newUser = new User
            {
                Name = username,
                Email = email,
                Password = password 
            };

            _db.Users.Add(newUser);
            await _db.SaveChangesAsync();
            return true;
        }
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private void reg_Login_Click(object sender, EventArgs e)
        {
            var loginform = new LoginForm(_db);
            loginform.Show();
            this.Hide();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}
