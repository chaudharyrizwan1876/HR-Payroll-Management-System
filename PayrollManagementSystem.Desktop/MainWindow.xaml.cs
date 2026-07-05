using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop
{
    public partial class MainWindow : Window
    {
        private readonly EmployeeService _empService = new();
        private readonly AttendanceService _attService = new();
        private readonly PayrollService _payrollService = new();
        private readonly AttritionMLService _mlService = new();
        private readonly DispatcherTimer _timer = new();
        private bool _isCustomMaximized = false;
        private Rect _restoreBounds;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var user = AuthService.CurrentUser;
            if (user != null)
            {
                TxtUserName.Text = user.Username;
                TxtUserRole.Text = user.Role.ToString();
                TxtUserInitial.Text = user.Username.Substring(0, 1).ToUpper();
            }

            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (s, ev) =>
                TxtDateTime.Text = DateTime.Now.ToString("ddd, dd MMM yyyy  hh:mm tt");
            _timer.Start();

            BtnDashboard.Style = (Style)FindResource("NavBtnActive");
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            TxtPageTitle.Text = "Dashboard";
            ContentArea.Content = null;
            DashboardPanel.Visibility = Visibility.Visible;

            TxtTotalEmp.Text = _empService.GetTotalCount().ToString();
            TxtPresentToday.Text = _attService.GetPresentCount(DateTime.Today).ToString();
            TxtOnLeave.Text = _attService.GetAbsentCount(DateTime.Today).ToString();

            var total = _payrollService.GetMonthlyPayrollTotal(
                DateTime.Now.Month, DateTime.Now.Year);
            TxtPayroll.Text = $"Rs {total:N0}";

            DgRecentEmployees.ItemsSource = _empService.GetAll().Take(10).ToList();

            LoadHighRiskWidget();
        }

        private async void LoadHighRiskWidget()
        {
            try
            {
                var results = await System.Threading.Tasks.Task.Run(
                    () => _mlService.PredictAll());

                var highRisk = results
                    .Where(r => r.RiskLevel == "High")
                    .Take(3)
                    .Select(r => new
                    {
                        Initial = r.EmployeeName.Length > 0
                            ? r.EmployeeName.Substring(0, 1) : "?",
                        r.EmployeeName,
                        r.Department,
                        RiskScoreText = $"{r.RiskScore:F0}%"
                    }).ToList();

                if (highRisk.Any())
                {
                    HighRiskList.ItemsSource = highRisk;
                    AttritionWidget.Visibility = Visibility.Visible;
                }
                else
                {
                    AttritionWidget.Visibility = Visibility.Collapsed;
                }
            }
            catch
            {
                AttritionWidget.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnViewAllAttrition_Click(object sender, RoutedEventArgs e)
        {
            var navBtns = new[] { BtnDashboard, BtnEmployees, BtnDepartments,
                       BtnAttendance, BtnLeave, BtnPayroll,
                       BtnSalarySlips, BtnLoans, BtnAppraisal,
                       BtnRecruitment, BtnReports, BtnAttrition,
                       BtnAnomaly, BtnPerfTrend, BtnRecruitScore,
                       BtnAttPattern };

            foreach (var b in navBtns)
                b.Style = (Style)FindResource("NavBtn");

            BtnAttrition.Style = (Style)FindResource("NavBtnActive");
            TxtPageTitle.Text = "AI Attrition Prediction";
            DashboardPanel.Visibility = Visibility.Collapsed;
            ContentArea.Content = new Views.AttritionView();
        }

        private void Nav_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;

            var navBtns = new[] { BtnDashboard, BtnEmployees, BtnDepartments,
                                   BtnAttendance, BtnLeave, BtnPayroll,
                                   BtnSalarySlips, BtnLoans, BtnAppraisal,
                                   BtnRecruitment, BtnReports, BtnAttrition, BtnAnomaly };

            foreach (var b in navBtns)
                b.Style = (Style)FindResource("NavBtn");

            btn.Style = (Style)FindResource("NavBtnActive");

            string tag = btn.Tag?.ToString() ?? "";
            TxtPageTitle.Text = tag switch
            {
                "Dashboard"   => "Dashboard",
                "Employees"   => "Employee Management",
                "Departments" => "Departments & Designations",
                "Attendance"  => "Attendance",
                "Leave"       => "Leave Management",
                "Payroll"     => "Payroll Run",
                "SalarySlips" => "Salary Slips",
                "Loans"       => "Loan Management",
                "Appraisal"   => "Performance Appraisal",
                "Recruitment" => "Recruitment Pipeline",
                "Reports"     => "Reports",
                "Attrition"   => "AI Attrition Prediction",
                "Anomaly"     => "Payroll Anomaly Detection",
                "PerfTrend"     => "Performance Trend Prediction",
                "RecruitScore"  => "Smart Recruitment Scoring",
                "AttPattern"    => "Attendance Pattern Analysis",
                _ => tag
            };

            switch (tag)
            {
                case "Dashboard":
                    DashboardPanel.Visibility = Visibility.Visible;
                    ContentArea.Content = null;
                    LoadDashboard();
                    break;

                case "Employees":
                    DashboardPanel.Visibility = Visibility.Collapsed;
                    try
                    {
                        ContentArea.Content = new Views.EmployeesView();
                    }
                    catch (Exception ex)
                    {
                        var inner = ex;
                        while (inner.InnerException != null) inner = inner.InnerException;
                        MessageBox.Show($"Error: {inner.Message}", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    break;

                case "Departments":
                    DashboardPanel.Visibility = Visibility.Collapsed;
                    ContentArea.Content = new Views.DepartmentsView();
                    break;

                case "Attendance":
                    DashboardPanel.Visibility = Visibility.Collapsed;
                    ContentArea.Content = new Views.AttendanceView();
                    break;

                case "Leave":
                    DashboardPanel.Visibility = Visibility.Collapsed;
                    ContentArea.Content = new Views.LeaveView();
                    break;

                case "Payroll":
                    DashboardPanel.Visibility = Visibility.Collapsed;
                    ContentArea.Content = new Views.PayrollView();
                    break;

                case "SalarySlips":
                    DashboardPanel.Visibility = Visibility.Collapsed;
                    ContentArea.Content = new Views.SalarySlipsView();
                    break;

                case "Loans":
                    DashboardPanel.Visibility = Visibility.Collapsed;
                    ContentArea.Content = new Views.LoansView();
                    break;

                case "Appraisal":
                    DashboardPanel.Visibility = Visibility.Collapsed;
                    ContentArea.Content = new Views.AppraisalView();
                    break;

                case "Recruitment":
                    DashboardPanel.Visibility = Visibility.Collapsed;
                    ContentArea.Content = new Views.RecruitmentView();
                    break;

                case "Reports":
                    DashboardPanel.Visibility = Visibility.Collapsed;
                    ContentArea.Content = new Views.ReportsView();
                    break;

                case "Attrition":
                    DashboardPanel.Visibility = Visibility.Collapsed;
                    ContentArea.Content = new Views.AttritionView();
                    break;

                case "Anomaly":
                    DashboardPanel.Visibility = Visibility.Collapsed;
                    ContentArea.Content = new Views.PayrollAnomalyView();
                    break;

                case "PerfTrend":
                    DashboardPanel.Visibility = Visibility.Collapsed;
                    ContentArea.Content = new Views.PerformanceTrendView();
                    break;

                    case "RecruitScore":
                    DashboardPanel.Visibility = Visibility.Collapsed;
                    ContentArea.Content = new Views.RecruitmentScoringView();
                    break;

                     case "AttPattern":
                    DashboardPanel.Visibility = Visibility.Collapsed;
                    ContentArea.Content = new Views.AttendancePatternView();
                    break;

                default:
                    DashboardPanel.Visibility = Visibility.Collapsed;
                    ContentArea.Content = null;
                    break;
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?",
                "Logout", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                _timer.Stop();
                new AuthService().Logout();
                var login = new LoginWindow();
                login.Show();
                this.Close();
            }
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void BtnMaximize_Click(object sender, RoutedEventArgs e)
        {
            if (_isCustomMaximized)
            {
                this.Left = _restoreBounds.Left;
                this.Top = _restoreBounds.Top;
                this.Width = _restoreBounds.Width;
                this.Height = _restoreBounds.Height;
                _isCustomMaximized = false;

                if (this.Content is Border border)
                    border.CornerRadius = new CornerRadius(12);
            }
            else
            {
                _restoreBounds = new Rect(this.Left, this.Top, this.Width, this.Height);
                var workArea = SystemParameters.WorkArea;
                this.Left = workArea.Left;
                this.Top = workArea.Top;
                this.Width = workArea.Width;
                this.Height = workArea.Height;
                _isCustomMaximized = true;

                if (this.Content is Border border)
                    border.CornerRadius = new CornerRadius(0);
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            this.Close();
        }

        private void TopBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                if (_isCustomMaximized)
                {
                    this.Left = _restoreBounds.Left;
                    this.Top = _restoreBounds.Top;
                    this.Width = _restoreBounds.Width;
                    this.Height = _restoreBounds.Height;
                    _isCustomMaximized = false;

                    if (this.Content is Border border)
                        border.CornerRadius = new CornerRadius(12);
                }
                this.DragMove();
            }
        }
    }
}