using System.Windows;
using System.Windows.Controls;

namespace SimpleLoginApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            if (username == "student" && password == "pass123")
            {
                MessageBox.Show("Добро пожаловать!");

                GreetingText.Text = $"Добро пожаловать, {username}!";
                LoginPanel.Visibility = Visibility.Collapsed;
                GreetingPanel.Visibility = Visibility.Visible;

                UsernameTextBox.Clear();
                PasswordBox.Clear();
            }
            else
            {
                MessageBox.Show("Неверные данные");

                UsernameTextBox.Clear();
                PasswordBox.Clear();
            }
        }
    }
}