using System.Windows;
using RandomNumberGenerator.Model;
using RandomNumberGenerator.ViewModel;

namespace RandomNumberGenerator
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private RandomNumberModel _randomNumberModel;
        private RandomNumberViewModel _randomNumberViewModel;
        private MainWindow _mainWindow;
        public App()
        {
            Startup += App_Startup;
        }
        private void App_Startup(object sender, StartupEventArgs e)
        {
            _randomNumberModel = new RandomNumberModel();
            _randomNumberViewModel = new RandomNumberViewModel(_randomNumberModel);
            _mainWindow = new MainWindow();
            _mainWindow.DataContext = _randomNumberViewModel;
            _mainWindow.Show();
        }
    }
}
