using System.Windows;
using System.Windows.Controls;

namespace CSharpTrainer.Pages
{
    public partial class LevelsPage : Page
    {
        private readonly string playerName;

        public LevelsPage(string playerName)
        {
            InitializeComponent();
            this.playerName = playerName;
            WelcomeText.Text = $"{playerName} · Очки: 640 · Ур. 2";
        }

        private void Level_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string levelName = button.Tag as string ?? "Первый шаг";
            NavigationService.Navigate(new LessonPage(levelName));
        }

        private void Tasks_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new TasksPage(playerName));
        }

        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProfilePage(playerName));
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}
