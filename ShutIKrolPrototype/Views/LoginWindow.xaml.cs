using ShutIKrolPrototype.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ShutIKrolPrototype.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginBox.Text) || string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                ErrorText.Text = "Заполните все поля";
                return;
            }
            if (AuthService.Login(LoginBox.Text, PasswordBox.Password))
            {
                new MainWindow().Show();
                Close();
            }
            else
            {
                ErrorText.Text = "Неверный логин или пароль";
            }
        }

        private void RegisterBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginBox.Text) || string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                ErrorText.Text = "Заполните все поля";
                return;
            }
            if (AuthService.Register(LoginBox.Text, PasswordBox.Password,
                LoginBox.Text + "@mail.com", LoginBox.Text))
            {
                ErrorText.Text = "Регистрация успешна. Теперь войдите.";
            }
            else
            {
                ErrorText.Text = "Пользователь уже существует";
            }
        }

        // Перемещение окна за заголовок
        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }

        // Закрытие окна
        private void CloseWindow_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // Подсветка кнопки при наведении
        private void Button_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Button btn && btn.Name == "LoginBtn")
                btn.Background = new SolidColorBrush(Color.FromRgb(90, 80, 255));
        }

        // Возврат цвета кнопки
        private void Button_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Button btn && btn.Name == "LoginBtn")
                btn.Background = new SolidColorBrush(Color.FromRgb(108, 99, 255));
        }
    }
}