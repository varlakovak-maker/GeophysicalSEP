using GeophysicalSEP.Models;
using GeophysicalSEP.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace GeophysicalSEP.Views
{
    public partial class MeasurementDialog : Window
    {
        private DatabaseService _db;
        private int _picketId;
        private Measurement _editingMeasurement;

        public MeasurementDialog(DatabaseService db, int picketId)
        {
            InitializeComponent();
            _db = db;
            _picketId = picketId;
            LoadData();
        }

        public MeasurementDialog(DatabaseService db, Measurement measurement)
        {
            InitializeComponent();
            _db = db;
            _editingMeasurement = measurement;
            _picketId = measurement.PicketId;
            LoadData();
            FillForm();
        }

        private void LoadData()
        {
            cboGenerator.ItemsSource = _db.GetEquipmentByType("Генератор");
            cboMeter.ItemsSource = _db.GetEquipmentByType("Измеритель");
            cboOperator.ItemsSource = _db.GetEmployees();

            var picket = _db.GetPickets(_picketId).FirstOrDefault();
            if (picket != null)
            {
                var profile = _db.GetProfiles(picket.ProfileId).FirstOrDefault();
                if (profile != null)
                {
                    var area = _db.GetAreas(profile.AreaId).FirstOrDefault();
                    if (area != null)
                    {
                        var project = _db.GetProject(area.ProjectId);
                        if (project != null) txtProject.Text = project.Name;
                    }
                    txtProfile.Text = profile.ProfileName;
                }
                txtPicket.Text = picket.PicketNumber;
            }
        }

        private void FillForm()
        {
            if (_editingMeasurement == null) return;

            cboSetupType.SelectedItem = cboSetupType.Items.Cast<ComboBoxItem>()
                .FirstOrDefault(x => x.Content.ToString() == _editingMeasurement.SetupType);

            txtAbDistance.Text = _editingMeasurement.AbDistance?.ToString();
            txtMnDistance.Text = _editingMeasurement.MnDistance?.ToString();
            txtCurrentI.Text = _editingMeasurement.CurrentI?.ToString();
            txtVoltageDeltaU.Text = _editingMeasurement.VoltageDeltaU?.ToString();
            txtCoefficientK.Text = _editingMeasurement.CoefficientK?.ToString();
            txtResistanceRoK.Text = _editingMeasurement.RoDisplay;

            dpDate.SelectedDate = _editingMeasurement.MeasurementTime;
            txtTime.Text = _editingMeasurement.MeasurementTime.ToString("HH:mm");
            txtNotes.Text = _editingMeasurement.Notes;

            if (_editingMeasurement.GeneratorId.HasValue)
            {
                cboGenerator.SelectedValue = _editingMeasurement.GeneratorId;
            }
            if (_editingMeasurement.MeterId.HasValue)
            {
                cboMeter.SelectedValue = _editingMeasurement.MeterId;
            }
            if (_editingMeasurement.EmployeeId > 0)
            {
                cboOperator.SelectedValue = _editingMeasurement.EmployeeId;
            }
        }

        private void CalculateRoK(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (double.TryParse(txtAbDistance.Text, out double ab) &&
                double.TryParse(txtMnDistance.Text, out double mn) &&
                double.TryParse(txtCurrentI.Text, out double i) &&
                double.TryParse(txtVoltageDeltaU.Text, out double du))
            {
                double k = (Math.PI * (Math.Pow(ab, 2) - Math.Pow(mn, 2))) / (2 * mn);
                txtCoefficientK.Text = k.ToString("F1");
                double ro = (du / 1000.0) / i * k;
                txtResistanceRoK.Text = ro.ToString("F1");
            }
        }

        private void RefreshGenerator_Click(object sender, RoutedEventArgs e)
        {
            cboGenerator.ItemsSource = _db.GetEquipmentByType("Генератор");
        }

        private void RefreshMeter_Click(object sender, RoutedEventArgs e)
        {
            cboMeter.ItemsSource = _db.GetEquipmentByType("Измеритель");
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(txtCurrentI.Text, out double currentI))
            {
                MessageBox.Show("Введите силу тока", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var measurement = new Measurement
            {
                PicketId = _picketId,
                EmployeeId = (cboOperator.SelectedItem as Employee)?.EmployeeId ?? 1,
                SetupType = (cboSetupType.SelectedItem as ComboBoxItem)?.Content.ToString(),
                AbDistance = double.TryParse(txtAbDistance.Text, out double ab) ? (decimal?)ab : null,
                MnDistance = double.TryParse(txtMnDistance.Text, out double mn) ? (decimal?)mn : null,
                CoefficientK = double.TryParse(txtCoefficientK.Text, out double k) ? (decimal?)k : null,
                CurrentI = (decimal)currentI,
                VoltageDeltaU = double.TryParse(txtVoltageDeltaU.Text, out double du) ? (decimal?)du : null,
                MeasurementTime = dpDate.SelectedDate.HasValue ? dpDate.SelectedDate.Value : DateTime.Now,
                Notes = txtNotes.Text,
                GeneratorId = (cboGenerator.SelectedItem as Equipment)?.EquipmentId,
                MeterId = (cboMeter.SelectedItem as Equipment)?.EquipmentId
            };

            if (TimeSpan.TryParse(txtTime.Text, out TimeSpan time))
            {
                measurement.MeasurementTime = measurement.MeasurementTime.Date + time;
            }

            if (_editingMeasurement == null)
            {
                _db.AddMeasurement(measurement);
                MessageBox.Show("Измерение добавлено", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                measurement.MeasurementId = _editingMeasurement.MeasurementId;
                _db.UpdateMeasurement(measurement);
                MessageBox.Show("Измерение обновлено", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}