using System.Windows;
using GeophysicalSEP.Models;
using GeophysicalSEP.Services;

namespace GeophysicalSEP.Views
{
    public partial class LoginWindow : Window
    {
        private AuthenticationService _auth;

        public LoginWindow()
        {
            InitializeComponent();
            _auth = new AuthenticationService();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            User user = _auth.Authenticate(username, password);

            if (user != null)
            {
                MainWindow mainWindow = new MainWindow(user);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                txtPassword.Password = "";
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}