using System.Windows;
using System.Windows.Controls;

namespace CSharpTrainer.Pages
{
    public partial class TasksPage : Page
    {
        private readonly string playerName;

        public TasksPage(string playerName)
        {
            InitializeComponent();
            this.playerName = playerName;
            TasksGrid.ItemsSource = new[]
            {
                new { Number = 1, Name = "Цикл for", Type = "Исполнитель", Stars = "★★☆", Status = "пройден" },
                new { Number = 2, Name = "Порядок строк", Type = "Расставить", Stars = "★★★", Status = "пройден" },
                new { Number = 3, Name = "Цикл while", Type = "Исполнитель", Stars = "☆☆☆", Status = "открыт" },
                new { Number = 4, Name = "Вложенные циклы", Type = "Выбрать вариант", Stars = "—", Status = "закрыт" },
                new { Number = 5, Name = "Итоговый уровень", Type = "Исполнитель", Stars = "—", Status = "закрыт" }
            };
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void OpenTask_Click(object sender, RoutedEventArgs e)
        {
            if (TasksGrid.SelectedItem == null)
            {
                MessageBox.Show("Выбери задание из списка.");
                return;
            }
            object selectedTask = TasksGrid.SelectedItem;
            object? taskName = selectedTask.GetType().GetProperty("Name")?.GetValue(selectedTask);
            string levelName = taskName?.ToString() ?? "Первый шаг";
            NavigationService.Navigate(new LessonPage(levelName));
        }
    }
}
