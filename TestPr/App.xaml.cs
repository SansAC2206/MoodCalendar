using Microsoft.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Windows;
using TestPr.Data;
using TestPr.Views;

namespace TestPr
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                DatabaseInitializer.Initialize();
                var loginWindow = new LoginWindow();
                loginWindow.Show();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Не удалось подключиться к серверу", "Ошибка подключения",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Критическая ошибка при запуске:\n{ex.Message}\n\n{ex.StackTrace}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }
    }
}
