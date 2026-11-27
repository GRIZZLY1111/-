using System.Windows;
using System.Windows.Controls;

namespace CSharpTrainer.Pages
{
    public partial class ProfilePage : Page
    {
        public ProfilePage(string playerName)
        {
            InitializeComponent();
            ProfileName.Text = playerName;
            AttemptsGrid.ItemsSource = new[]
            {
                new { Level = "Цикл for", Result = "успех", Date = "26.11.2026" },
                new { Level = "Переменные", Result = "ошибка", Date = "25.11.2026" },
                new { Level = "Первый шаг", Result = "успех", Date = "24.11.2026" }
            };
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
