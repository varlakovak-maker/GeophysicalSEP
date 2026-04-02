using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using GeophysicalSEP.Models;
using GeophysicalSEP.Services;

namespace GeophysicalSEP.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private DatabaseService _db;
        private DialogService _dialog;
        private User _currentUser;

        private ObservableCollection<Project> _projects;
        private Project _selectedProject;
        private ObservableCollection<Area> _areas;
        private Area _selectedArea;
        private ObservableCollection<Profile> _profiles;
        private Profile _selectedProfile;
        private ObservableCollection<Picket> _pickets;
        private Picket _selectedPicket;
        private ObservableCollection<Measurement> _measurements;
        private Measurement _selectedMeasurement;
        private bool _isLoading;

        public MainViewModel(User user)
        {
            _currentUser = user;
            _db = new DatabaseService();
            _dialog = new DialogService();

            _projects = new ObservableCollection<Project>();
            _areas = new ObservableCollection<Area>();
            _profiles = new ObservableCollection<Profile>();
            _pickets = new ObservableCollection<Picket>();
            _measurements = new ObservableCollection<Measurement>();

            LoadProjectsCommand = new RelayCommand(LoadProjects);
            DeleteProjectCommand = new RelayCommand(DeleteProject, () => SelectedProject != null);
            DeleteMeasurementCommand = new RelayCommand(DeleteMeasurement, () => SelectedMeasurement != null);
            RefreshCommand = new RelayCommand(RefreshAll);

            LoadProjects();
        }

        public ObservableCollection<Project> Projects
        {
            get { return _projects; }
            set { SetProperty(ref _projects, value); }
        }

        public Project SelectedProject
        {
            get { return _selectedProject; }
            set
            {
                if (SetProperty(ref _selectedProject, value))
                {
                    LoadAreas();
                }
            }
        }

        public ObservableCollection<Area> Areas
        {
            get { return _areas; }
            set { SetProperty(ref _areas, value); }
        }

        public Area SelectedArea
        {
            get { return _selectedArea; }
            set
            {
                if (SetProperty(ref _selectedArea, value))
                {
                    LoadProfiles();
                }
            }
        }

        public ObservableCollection<Profile> Profiles
        {
            get { return _profiles; }
            set { SetProperty(ref _profiles, value); }
        }

        public Profile SelectedProfile
        {
            get { return _selectedProfile; }
            set
            {
                if (SetProperty(ref _selectedProfile, value))
                {
                    LoadPickets();
                }
            }
        }

        public ObservableCollection<Picket> Pickets
        {
            get { return _pickets; }
            set { SetProperty(ref _pickets, value); }
        }

        public Picket SelectedPicket
        {
            get { return _selectedPicket; }
            set
            {
                if (SetProperty(ref _selectedPicket, value))
                {
                    LoadMeasurements();
                }
            }
        }

        public ObservableCollection<Measurement> Measurements
        {
            get { return _measurements; }
            set { SetProperty(ref _measurements, value); }
        }

        public Measurement SelectedMeasurement
        {
            get { return _selectedMeasurement; }
            set { SetProperty(ref _selectedMeasurement, value); }
        }

        public bool IsLoading
        {
            get { return _isLoading; }
            set { SetProperty(ref _isLoading, value); }
        }

        public string UserInfo
        {
            get { return $"{_currentUser.Username} ({_currentUser.Role})"; }
        }

        public ICommand LoadProjectsCommand { get; private set; }
        public ICommand DeleteProjectCommand { get; private set; }
        public ICommand DeleteMeasurementCommand { get; private set; }
        public ICommand RefreshCommand { get; private set; }

        private void LoadProjects()
        {
            try
            {
                IsLoading = true;
                Projects.Clear();
                var list = _db.GetProjects();
                foreach (var p in list)
                {
                    Projects.Add(p);
                }
            }
            catch (Exception ex)
            {
                _dialog.ShowError("Ошибка загрузки проектов: " + ex.Message);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void LoadAreas()
        {
            if (SelectedProject == null) return;

            try
            {
                Areas.Clear();
                var list = _db.GetAreas(SelectedProject.ProjectId);
                foreach (var a in list)
                {
                    Areas.Add(a);
                }
            }
            catch (Exception ex)
            {
                _dialog.ShowError("Ошибка загрузки площадей: " + ex.Message);
            }
        }

        private void LoadProfiles()
        {
            if (SelectedArea == null) return;

            try
            {
                Profiles.Clear();
                var list = _db.GetProfiles(SelectedArea.AreaId);
                foreach (var p in list)
                {
                    Profiles.Add(p);
                }
            }
            catch (Exception ex)
            {
                _dialog.ShowError("Ошибка загрузки профилей: " + ex.Message);
            }
        }

        private void LoadPickets()
        {
            if (SelectedProfile == null) return;

            try
            {
                Pickets.Clear();
                var list = _db.GetPickets(SelectedProfile.ProfileId);
                foreach (var p in list)
                {
                    Pickets.Add(p);
                }
            }
            catch (Exception ex)
            {
                _dialog.ShowError("Ошибка загрузки пикетов: " + ex.Message);
            }
        }

        private void LoadMeasurements()
        {
            if (SelectedPicket == null) return;

            try
            {
                Measurements.Clear();
                var list = _db.GetMeasurements(SelectedPicket.PicketId);
                foreach (var m in list)
                {
                    Measurements.Add(m);
                }
            }
            catch (Exception ex)
            {
                _dialog.ShowError("Ошибка загрузки измерений: " + ex.Message);
            }
        }

        private void DeleteProject()
        {
            if (SelectedProject == null) return;

            if (_dialog.ShowConfirm($"Удалить проект '{SelectedProject.Name}'?"))
            {
                try
                {
                    _db.DeleteProject(SelectedProject.ProjectId);
                    LoadProjects();
                    Areas.Clear();
                    Profiles.Clear();
                    Pickets.Clear();
                    Measurements.Clear();
                    _dialog.ShowInfo("Проект удален");
                }
                catch (Exception ex)
                {
                    _dialog.ShowError("Ошибка удаления: " + ex.Message);
                }
            }
        }

        private void DeleteMeasurement()
        {
            if (SelectedMeasurement == null) return;

            if (_dialog.ShowConfirm($"Удалить измерение от {SelectedMeasurement.TimeString}?"))
            {
                try
                {
                    _db.DeleteMeasurement(SelectedMeasurement.MeasurementId);
                    LoadMeasurements();
                    _dialog.ShowInfo("Измерение удалено");
                }
                catch (Exception ex)
                {
                    _dialog.ShowError("Ошибка удаления: " + ex.Message);
                }
            }
        }

        private void RefreshAll()
        {
            LoadProjects();
            if (SelectedProject != null) LoadAreas();
            if (SelectedArea != null) LoadProfiles();
            if (SelectedProfile != null) LoadPickets();
            if (SelectedPicket != null) LoadMeasurements();
        }
    }
}