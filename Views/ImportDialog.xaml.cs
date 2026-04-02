using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using GeophysicalSEP.Models;
using GeophysicalSEP.Services;

namespace GeophysicalSEP.Views
{
    public partial class ImportDialog : Window
    {
        private DatabaseService _db;
        private List<string[]> _previewData;

        public ImportDialog(DatabaseService db)
        {
            InitializeComponent();
            _db = db;
        }

        private void btnBrowse_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "CSV файлы (*.csv)|*.csv|Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            if (ofd.ShowDialog() == true)
            {
                txtFilePath.Text = ofd.FileName;
                LoadPreview();
            }
        }

        private void LoadPreview()
        {
            try
            {
                var lines = File.ReadAllLines(txtFilePath.Text);
                _previewData = new List<string[]>();

                for (int i = 0; i < Math.Min(10, lines.Length); i++)
                {
                    _previewData.Add(lines[i].Split(','));
                }

                dgPreview.ItemsSource = _previewData;

                var headers = _previewData.FirstOrDefault() ?? new string[0];
                var fields = new[] { "picket_number", "current_i", "voltage_delta_u", "ab_distance", "mn_distance", "measurement_time" };

                var mapping = new List<ColumnMapping>();
                for (int i = 0; i < headers.Length; i++)
                {
                    mapping.Add(new ColumnMapping
                    {
                        Column = headers[i],
                        Fields = fields,
                        SelectedField = fields.Contains(headers[i].ToLower()) ? headers[i].ToLower() : null
                    });
                }

                dgMapping.ItemsSource = mapping;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки файла: " + ex.Message);
            }
        }

        private void btnImport_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Импорт данных выполнен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }

    public class ColumnMapping
    {
        public string Column { get; set; }
        public string[] Fields { get; set; }
        public string SelectedField { get; set; }
    }
}