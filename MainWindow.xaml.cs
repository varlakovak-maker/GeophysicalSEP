using System.Windows;
using GeophysicalSEP.Models;
using GeophysicalSEP.ViewModels;

namespace GeophysicalSEP
{
    public partial class MainWindow : Window
    {
        public MainWindow(User user)
        {
            InitializeComponent();
            DataContext = new MainViewModel(user);
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Геофизическая информационная система СЭП\nВерсия 1.0\nРазработчик: Варлаков А.К.\nГруппа: 2307е1",
                            "О программе", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}