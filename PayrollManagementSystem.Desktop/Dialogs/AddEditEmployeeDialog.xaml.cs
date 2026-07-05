using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using PayrollManagementSystem.Models;
using PayrollManagementSystem.Services;

namespace PayrollManagementSystem.Desktop.Dialogs
{
    public partial class AddEditEmployeeDialog : Window
    {
        private readonly EmployeeService _empService = new();
        private readonly DepartmentService _deptService = new();
        private Employee? _employee;
        private bool _isEdit = false;

        public AddEditEmployeeDialog(Employee? employee = null)
        {
            InitializeComponent();
            _employee = employee;
            _isEdit = employee != null;
            Loaded += Dialog_Loaded;
        }

        private void Dialog_Loaded(object sender, RoutedEventArgs e)
        {
            // Load departments
            var departments = _deptService.GetAll();
            CmbDepartment.ItemsSource = departments;

            if (_isEdit && _employee != null)
            {
                TxtDialogTitle.Text = "Edit Employee";
                TxtFirstName.Text = _employee.FirstName;
                TxtLastName.Text = _employee.LastName;
                TxtCNIC.Text = _employee.CNIC;
                TxtPhone.Text = _employee.Phone;
                TxtEmail.Text = _employee.Email;
                TxtAddress.Text = _employee.Address;
                DpDOB.SelectedDate = _employee.DateOfBirth;
                DpJoiningDate.SelectedDate = _employee.JoiningDate;
                TxtBasicSalary.Text = _employee.SalaryStructure?.BasicSalary.ToString() ?? "";

                // Set gender
                foreach (ComboBoxItem item in CmbGender.Items)
                    if (item.Content.ToString() == _employee.Gender)
                        CmbGender.SelectedItem = item;

                // Set department & designation
                CmbDepartment.SelectedValue = _employee.DepartmentId;
                LoadDesignations(_employee.DepartmentId);
                CmbDesignation.SelectedValue = _employee.DesignationId;

                // Load AI risk score in background
                LoadRiskScore(_employee.Id);
            }
            else
            {
                DpJoiningDate.SelectedDate = DateTime.Today;
                DpDOB.SelectedDate = DateTime.Today.AddYears(-25);
            }
        }

        private async void LoadRiskScore(int employeeId)
        {
            try
            {
                var mlService = new AttritionMLService();
                var results = await System.Threading.Tasks.Task.Run(() => mlService.PredictAll());

                var match = results.FirstOrDefault(r => r.EmployeeId == employeeId);
                if (match != null)
                {
                    TxtRiskScore.Text = $"{match.RiskScore:F0}% — {match.RiskLevel}";

                    TxtRiskScore.Foreground = match.RiskLevel switch
                    {
                        "High" => new SolidColorBrush(Color.FromRgb(0xE5, 0x39, 0x35)),
                        "Medium" => new SolidColorBrush(Color.FromRgb(0xF5, 0x9E, 0x0B)),
                        _ => new SolidColorBrush(Color.FromRgb(0x22, 0xC5, 0x5E))
                    };

                    RiskBadge.Visibility = Visibility.Visible;
                }
            }
            catch
            {
                // Silently skip if model can't run (not enough data etc)
            }
        }

        private void CmbDepartment_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbDepartment.SelectedValue is int deptId)
                LoadDesignations(deptId);
        }

        private void LoadDesignations(int departmentId)
        {
            var designations = _deptService.GetDesignationsByDepartment(departmentId);
            CmbDesignation.ItemsSource = designations;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFirstName.Text) ||
                string.IsNullOrWhiteSpace(TxtLastName.Text))
            {
                MessageBox.Show("Please enter first and last name.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CmbDepartment.SelectedValue == null || CmbDesignation.SelectedValue == null)
            {
                MessageBox.Show("Please select department and designation.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_isEdit && _employee != null)
            {
                _employee.FirstName = TxtFirstName.Text.Trim();
                _employee.LastName = TxtLastName.Text.Trim();
                _employee.CNIC = TxtCNIC.Text.Trim();
                _employee.Phone = TxtPhone.Text.Trim();
                _employee.Email = TxtEmail.Text.Trim();
                _employee.Address = TxtAddress.Text.Trim();
                _employee.Gender = (CmbGender.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
                _employee.DateOfBirth = DpDOB.SelectedDate ?? DateTime.Today;
                _employee.JoiningDate = DpJoiningDate.SelectedDate ?? DateTime.Today;
                _employee.DepartmentId = (int)CmbDepartment.SelectedValue;
                _employee.DesignationId = (int)CmbDesignation.SelectedValue;
                _empService.Update(_employee);
            }
            else
            {
                var emp = new Employee
                {
                    FirstName = TxtFirstName.Text.Trim(),
                    LastName = TxtLastName.Text.Trim(),
                    CNIC = TxtCNIC.Text.Trim(),
                    Phone = TxtPhone.Text.Trim(),
                    Email = TxtEmail.Text.Trim(),
                    Address = TxtAddress.Text.Trim(),
                    Gender = (CmbGender.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "",
                    DateOfBirth = DpDOB.SelectedDate ?? DateTime.Today,
                    JoiningDate = DpJoiningDate.SelectedDate ?? DateTime.Today,
                    DepartmentId = (int)CmbDepartment.SelectedValue,
                    DesignationId = (int)CmbDesignation.SelectedValue,
                    Status = EmployeeStatus.Active
                };

                if (decimal.TryParse(TxtBasicSalary.Text, out decimal salary))
                {
                    emp.SalaryStructure = new SalaryStructure
                    {
                        BasicSalary = salary,
                        HouseAllowance = salary * 0.15m,
                        TransportAllowance = 5000,
                        MedicalAllowance = 3000,
                        EOBI = 850,
                        EffectiveFrom = DateTime.Now
                    };
                }

                _empService.Add(emp);
            }

            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
            => DialogResult = false;
    }
}