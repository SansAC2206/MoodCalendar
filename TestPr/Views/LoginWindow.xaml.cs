using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using TestPr.Services;

namespace TestPr.Views
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly UserService _userService = new UserService();

        public LoginWindow()
        {
            InitializeComponent();

            LoginBox.TextChanged += (s, e) =>
            {
                LoginPlaceholder.Visibility = string.IsNullOrEmpty(LoginBox.Text)
                    ? Visibility.Visible : Visibility.Hidden;
            };
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            PasswordPlaceholder.Visibility = string.IsNullOrEmpty(PasswordBox.Password)
                ? Visibility.Visible : Visibility.Hidden;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginBox.Text.Trim();
            var password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите логин и пароль.");
                return;
            }

            int? userId = _userService.Authenticate(login, password);
            if (userId.HasValue)
            {
                var mainWindow = new MainWindow(userId.Value, login);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                ShowError("Неверный логин или пароль.");
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginBox.Text.Trim();
            var password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите логин и пароль.");
                return;
            }

            if (login.Length < 3)
            {
                ShowError("Логин должен содержать минимум 3 символа.");
                return;
            }

            if (password.Length < 4)
            {
                ShowError("Пароль должен содержать минимум 4 символа.");
                return;
            }

            int? userId = _userService.Register(login, password);
            if (userId.HasValue)
            {
                var mainWindow = new MainWindow(userId.Value, login);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                ShowError("Пользователь с таким логином уже существует.");
            }
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }
    }
}
