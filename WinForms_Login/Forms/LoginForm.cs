using WinForms_Login.Data;
using WinForms_Login.Forms;

namespace WinForms_Login
{
    public partial class LoginForm : Form
    {
        private readonly AppDbContext _context;

        public LoginForm(AppDbContext context)
        {
            InitializeComponent();
            _context = context;

        }

        private void Register_Click(object sender, EventArgs e)
        {
            var registerform = new RegisterForm(_context);
            registerform.Show();
            this.Hide();
        }

        private void Login_Click_1(object sender, EventArgs e)
        {
            string username = login_txt_name.Text;
            string password = login_txt_password.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var validUser = _context.Users
                .FirstOrDefault(x => x.Name == username && x.Password == password);

            if (validUser != null)
            {
                MessageBox.Show("Login Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var employeeForm = new EmployeeForm(_context);
                employeeForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
