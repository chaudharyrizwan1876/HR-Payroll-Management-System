using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop
{
    public partial class LoginWindow : Window
    {
        private readonly AuthService _authService = new();
        private const string RememberFile = "remember.dat";

        public LoginWindow()
        {
            InitializeComponent();
            Loaded += LoginWindow_Loaded;
        }

        private void LoginWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var fadeIn = (Storyboard)FindResource("FadeIn");
            fadeIn.Begin();

            if (File.Exists(RememberFile))
            {
                TxtEmail.Text = File.ReadAllText(RememberFile);
                ChkRemember.IsChecked = true;
            }
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            DoLogin();
        }

        private void DoLogin()
        {
            ErrorBorder.Visibility = Visibility.Collapsed;

            string email = TxtEmail.Text.Trim();
            string password = TxtPassword.Password;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowError("Please enter your email and password.");
                return;
            }

            bool success = _authService.Login(email, password);

            if (success)
            {
                if (ChkRemember.IsChecked == true)
                    File.WriteAllText(RememberFile, email);
                else if (File.Exists(RememberFile))
                    File.Delete(RememberFile);

                var main = new MainWindow();
                main.Show();
                this.Close();
            }
            else
            {
                ShowError("Invalid email or password. Please try again.");
                var shake = (Storyboard)FindResource("ShakeAnimation");
                shake.Begin();
            }
        }

        private void ShowError(string message)
        {
            TxtError.Text = message;
            ErrorBorder.Visibility = Visibility.Visible;
        }

        private void Field_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender == TxtEmail)
                EmailBorder.BorderBrush = new SolidColorBrush(
                    Color.FromRgb(26, 26, 46));
            else
                PasswordBorder.BorderBrush = new SolidColorBrush(
                    Color.FromRgb(26, 26, 46));
        }

        private void Field_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender == TxtEmail)
                EmailBorder.BorderBrush = new SolidColorBrush(
                    Color.FromRgb(232, 236, 239));
            else
                PasswordBorder.BorderBrush = new SolidColorBrush(
                    Color.FromRgb(232, 236, 239));
        }

        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                this.DragMove();
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}