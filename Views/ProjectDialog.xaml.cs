using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using GeophysicalSEP.Models;
using GeophysicalSEP.Services;

namespace GeophysicalSEP.Views
{
    public partial class ProjectDialog : Window
    {
        private DatabaseService _db;
        private Project _editingProject;

        public ProjectDialog(DatabaseService db, Project project = null)
        {
            InitializeComponent();
            _db = db;
            _editingProject = project;
            LoadData();

            if (_editingProject != null)
            {
                Title = "Редактирование проекта";
                FillForm();
            }
            else
            {
                Title = "Создание проекта";
                btnSave.Content = "СОЗДАТЬ";
            }
        }

        private void LoadData()
        {
            dgProjects.ItemsSource = _db.GetProjects();
            cboCustomer.ItemsSource = _db.GetCustomers();
            cboContract.ItemsSource = _db.GetContracts();
        }

        private void FillForm()
        {
            txtName.Text = _editingProject.Name;
            txtLocation.Text = _editingProject.Location;
            txtManager.Text = _editingProject.Manager;
            dpStart.SelectedDate = _editingProject.StartDate;
            dpEnd.SelectedDate = _editingProject.EndDate;
        }

        private void dgProjects_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = dgProjects.SelectedItem as Project;
            btnEdit.IsEnabled = selected != null;
            btnDelete.IsEnabled = selected != null;
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
            _editingProject = null;
            btnSave.Content = "СОЗДАТЬ";
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            _editingProject = dgProjects.SelectedItem as Project;
            if (_editingProject != null)
            {
                FillForm();
                btnSave.Content = "СОХРАНИТЬ";
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var project = dgProjects.SelectedItem as Project;
            if (project != null)
            {
                if (MessageBox.Show($"Удалить проект '{project.Name}'?", "Подтверждение",
                                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _db.DeleteProject(project.ProjectId);
                    LoadData();
                    ClearForm();
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название проекта", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var contract = cboContract.SelectedItem as Contract;
            if (contract == null)
            {
                MessageBox.Show("Выберите договор", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var project = new Project
            {
                ContractId = contract.ContractId,
                Name = txtName.Text,
                Location = txtLocation.Text,
                Manager = txtManager.Text,
                StartDate = dpStart.SelectedDate,
                EndDate = dpEnd.SelectedDate
            };

            if (_editingProject == null)
            {
                _db.AddProject(project);
                MessageBox.Show("Проект создан", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                project.ProjectId = _editingProject.ProjectId;
                _db.UpdateProject(project);
                MessageBox.Show("Проект обновлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            LoadData();
            ClearForm();
            DialogResult = true;
        }

        private void ClearForm()
        {
            txtName.Text = "";
            txtLocation.Text = "";
            txtManager.Text = "";
            dpStart.SelectedDate = null;
            dpEnd.SelectedDate = null;
            cboContract.SelectedItem = null;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}