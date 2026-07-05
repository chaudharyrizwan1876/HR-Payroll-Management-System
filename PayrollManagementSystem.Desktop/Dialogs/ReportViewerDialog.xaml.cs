using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace PayrollManagementSystem.Desktop.Dialogs
{
    public class ReportRow
    {
        public List<string> Values { get; set; } = new();
    }

    public partial class ReportViewerDialog : Window
    {
        public ReportViewerDialog(string title, string[] headers,
            List<object[]> rows)
        {
            InitializeComponent();
            TxtReportTitle.Text = title;
            TxtGenerated.Text = $"Generated on: {DateTime.Now:dd MMM yyyy hh:mm tt}";

            // Create columns dynamically
            for (int i = 0; i < headers.Length; i++)
            {
                int index = i;
                var col = new DataGridTextColumn
                {
                    Header = headers[i],
                    Binding = new Binding($"Values[{index}]"),
                    Width = new DataGridLength(1, DataGridLengthUnitType.Star),
                    ElementStyle = new Style(typeof(TextBlock))
                };
                col.ElementStyle.Setters.Add(
                    new Setter(TextBlock.PaddingProperty,
                        new Thickness(14, 0, 14, 0)));
                col.ElementStyle.Setters.Add(
                    new Setter(TextBlock.VerticalAlignmentProperty,
                        VerticalAlignment.Center));
                DgReport.Columns.Add(col);
            }

            var data = rows.Select(r => new ReportRow
            {
                Values = r.Select(v => v?.ToString() ?? "").ToList()
            }).ToList();

            DgReport.ItemsSource = data;
            TxtRecords.Text = $"Total {data.Count} records";
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
            => Close();
    }
}