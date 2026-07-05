using System.Windows;
using System.Windows.Threading;
using PayrollManagementSystem.Data;
using QuestPDF.Infrastructure;

namespace PayrollManagementSystem.Desktop
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Global exception handler
            DispatcherUnhandledException += App_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            QuestPDF.Settings.License = LicenseType.Community;

            DatabaseHelper.InitializeDatabase();
            DatabaseSeeder.Seed();
            EmployeeSeeder.SeedEmployees();

            // ✅ PRODUCTION MODE — Login screen
            var login = new LoginWindow();
            login.Show();
        }

        private void App_DispatcherUnhandledException(object sender,
            DispatcherUnhandledExceptionEventArgs e)
        {
            var inner = e.Exception;
            while (inner.InnerException != null) inner = inner.InnerException;

            MessageBox.Show(
                $"Error: {inner.Message}\n\nType: {inner.GetType().Name}",
                "Unhandled Exception",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            e.Handled = true;
        }

        private void CurrentDomain_UnhandledException(object sender,
            UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;
            MessageBox.Show(
                $"Fatal Error: {ex?.Message}",
                "Fatal Exception",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}