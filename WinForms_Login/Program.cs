using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using System;
using System.Windows.Forms;
using WinForms_Login.Data;
using WinForms_Login.Forms;

namespace WinForms_Login
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var host = CreateHostBuilder().Build();

            // Resolve LoginForm from DI container
            var loginForm = host.Services.GetRequiredService<LoginForm>();
            Application.Run(loginForm);
        }

        static IHostBuilder CreateHostBuilder() =>
            Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Replace with your actual connection string
                    var connectionString = "Server = TRYCATCHER; Database = Winform_training; Trusted_Connection = true; TrustServerCertificate = true;";

                    // Register AppDbContext with SQL Server provider
                    services.AddDbContext<AppDbContext>(options =>
                        options.UseSqlServer(connectionString));

                    // Register forms and services
                    services.AddTransient<LoginForm>();
                    services.AddTransient<RegisterForm>();
                    services.AddTransient<EmployeeForm>();
                    services.AddTransient<AddEmployeeForm>();
                    services.AddTransient<UpdateEmployeeForm>();
                    services.AddTransient<DeleteEmployeeForm>();
                    services.AddTransient<SearchEmployeeForm>();
   
                });
    }
}