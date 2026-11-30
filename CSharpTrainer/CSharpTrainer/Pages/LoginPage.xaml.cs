using System.Windows;
using System.Windows.Controls;

namespace CSharpTrainer.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginInput.Text))
            {
                LoginMessage.Text = "Введи логин, чтобы продолжить.";
                return;
            }
            NavigationService.Navigate(new LevelsPage(LoginInput.Text));
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            LoginMessage.Text = "Регистрация будет добавлена в полной версии.";
        }

        private void LoginInput_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
