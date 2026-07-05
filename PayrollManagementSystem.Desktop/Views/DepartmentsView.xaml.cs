using System.Windows;
using System.Windows.Controls;
using PayrollManagementSystem.Models;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Views
{
    public partial class DepartmentsView : UserControl
    {
        private readonly DepartmentService _deptService = new();
        private int? _selectedDeptId = null;
        private bool _isLoaded = false;

        public DepartmentsView()
        {
            InitializeComponent();
            Loaded += DepartmentsView_Loaded;
        }

        private void DepartmentsView_Loaded(object sender, RoutedEventArgs e)
        {
            _isLoaded = true;
            LoadDepartments();
        }

        private void LoadDepartments()
        {
            var depts = _deptService.GetAll();
            DgDepartments.ItemsSource = depts;
            TxtDeptFooter.Text = $"Total {depts.Count} departments";
        }

        private void LoadDesignations(int deptId)
        {
            var desigs = _deptService.GetDesignationsByDepartment(deptId);
            DgDesignations.ItemsSource = desigs;
            TxtDesigFooter.Text = $"Total {desigs.Count} designations";
        }

        private void DgDepartments_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isLoaded) return;
            if (DgDepartments.SelectedItem is Department dept)
            {
                _selectedDeptId = dept.Id;
                TxtSelectedDept.Text = $"Showing designations for: {dept.Name}";
                BtnAddDesig.IsEnabled = true;
                LoadDesignations(dept.Id);
            }
        }

        // Department CRUD
        private void BtnAddDept_Click(object sender, RoutedEventArgs e)
        {
            var input = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter department name:", "Add Department", "");
            if (!string.IsNullOrWhiteSpace(input))
            {
                _deptService.Add(new Department { Name = input });
                LoadDepartments();
            }
        }

        private void BtnEditDept_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var dept = _deptService.GetById(id);
                if (dept == null) return;
                var input = Microsoft.VisualBasic.Interaction.InputBox(
                    "Edit department name:", "Edit Department", dept.Name);
                if (!string.IsNullOrWhiteSpace(input))
                {
                    dept.Name = input;
                    _deptService.Update(dept);
                    LoadDepartments();
                }
            }
        }

        private void BtnDeleteDept_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var result = MessageBox.Show(
                    "Delete this department? All designations will also be removed.",
                    "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    _deptService.Delete(id);
                    DgDesignations.ItemsSource = null;
                    TxtDesigFooter.Text = "";
                    TxtSelectedDept.Text = "Select a department to view designations";
                    BtnAddDesig.IsEnabled = false;
                    _selectedDeptId = null;
                    LoadDepartments();
                }
            }
        }

        // Designation CRUD
        private void BtnAddDesig_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedDeptId == null) return;
            var input = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter designation title:", "Add Designation", "");
            if (!string.IsNullOrWhiteSpace(input))
            {
                _deptService.AddDesignation(new Designation
                {
                    Title = input,
                    DepartmentId = _selectedDeptId.Value
                });
                LoadDesignations(_selectedDeptId.Value);
            }
        }

        private void BtnEditDesig_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var desigs = _deptService.GetDesignationsByDepartment(_selectedDeptId ?? 0);
                var desig = desigs.FirstOrDefault(d => d.Id == id);
                if (desig == null) return;
                var input = Microsoft.VisualBasic.Interaction.InputBox(
                    "Edit designation title:", "Edit Designation", desig.Title);
                if (!string.IsNullOrWhiteSpace(input))
                {
                    desig.Title = input;
                    _deptService.UpdateDesignation(desig);
                    LoadDesignations(_selectedDeptId ?? 0);
                }
            }
        }

        private void BtnDeleteDesig_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                var result = MessageBox.Show(
                    "Delete this designation?",
                    "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    using var db = new PayrollManagementSystem.Data.AppDbContext();
                    var desig = db.Designations.Find(id);
                    if (desig != null)
                    {
                        db.Designations.Remove(desig);
                        db.SaveChanges();
                    }
                    if (_selectedDeptId.HasValue)
                        LoadDesignations(_selectedDeptId.Value);
                }
            }
        }
    }
}