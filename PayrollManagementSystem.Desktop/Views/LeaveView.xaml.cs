using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Models;
using PayrollManagementSystem.Services;
using Microsoft.EntityFrameworkCore;

namespace PayrollManagementSystem.Desktop.Views
{
    public partial class LeaveView : UserControl
    {
        private readonly LeaveService _leaveService = new();
        private string _currentTab = "Pending";
        private bool _isLoaded = false;

        public LeaveView()
        {
            InitializeComponent();
            Loaded += LeaveView_Loaded;
        }

        private void LeaveView_Loaded(object sender, RoutedEventArgs e)
        {
            _isLoaded = true;
            LoadStats();
            LoadLeaves();
        }

        private void LoadStats()
        {
            var all = _leaveService.GetByEmployee(0);

            using var db = new PayrollManagementSystem.Data.AppDbContext();
            var allLeaves = db.LeaveRequests.ToList();

            TxtPendingCount.Text = allLeaves
                .Count(l => l.Status == LeaveStatus.Pending).ToString();
            TxtApprovedCount.Text = allLeaves
                .Count(l => l.Status == LeaveStatus.Approved).ToString();
            TxtRejectedCount.Text = allLeaves
                .Count(l => l.Status == LeaveStatus.Rejected).ToString();
            TxtTotalCount.Text = allLeaves
                .Count(l => l.AppliedOn.Year == DateTime.Now.Year).ToString();
        }

        private void LoadLeaves()
        {
            if (!_isLoaded) return;

            using var db = new PayrollManagementSystem.Data.AppDbContext();
            var query = db.LeaveRequests
                .Include(l => l.Employee)
                .ThenInclude(e => e!.Department)
                .AsEnumerable();

            query = _currentTab switch
            {
                "Pending"  => query.Where(l => l.Status == LeaveStatus.Pending),
                "Approved" => query.Where(l => l.Status == LeaveStatus.Approved),
                "Rejected" => query.Where(l => l.Status == LeaveStatus.Rejected),
                _          => query
            };

            var list = query.OrderByDescending(l => l.AppliedOn).ToList();
            DgLeaves.ItemsSource = list;
            TxtCount.Text = list.Count.ToString();
            TxtFooter.Text = $"Showing {list.Count} leave requests";

            TxtTableTitle.Text = _currentTab switch
            {
                "Pending"  => "Pending Leave Requests",
                "Approved" => "Approved Leave Requests",
                "Rejected" => "Rejected Leave Requests",
                _          => "All Leave Requests"
            };
        }

        private void BtnTab_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;

            // Reset all tabs
            BtnTabPending.Style  = (Style)FindResource("TabBtn");
            BtnTabAll.Style      = (Style)FindResource("TabBtn");
            BtnTabApproved.Style = (Style)FindResource("TabBtn");
            BtnTabRejected.Style = (Style)FindResource("TabBtn");

            btn.Style = (Style)FindResource("TabBtnActive");
            _currentTab = btn.Tag?.ToString() ?? "Pending";
            LoadLeaves();
        }

        private void BtnApprove_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var result = MessageBox.Show(
                    "Approve this leave request?",
                    "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _leaveService.Approve(id,
                        AuthService.CurrentUser?.Username ?? "Admin");
                    LoadStats();
                    LoadLeaves();
                }
            }
        }

        private void BtnReject_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var result = MessageBox.Show(
                    "Reject this leave request?",
                    "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _leaveService.Reject(id,
                        AuthService.CurrentUser?.Username ?? "Admin");
                    LoadStats();
                    LoadLeaves();
                }
            }
        }

        private void BtnApplyLeave_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Dialogs.ApplyLeaveDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadStats();
                LoadLeaves();
            }
        }
    }
}