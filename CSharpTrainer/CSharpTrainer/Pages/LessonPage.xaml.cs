using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace CSharpTrainer.Pages
{
    public partial class LessonPage : Page
    {
        private int moves;

        public LessonPage(string levelName)
        {
            InitializeComponent();
            LessonTitle.Text = "Уровень - " + levelName;
            if (levelName.Contains("Цикл"))
            {
                TheoryText.Text = "Цикл for повторяет блок команд заданное число раз. Измени пример, чтобы робот прошёл сцену.";
                CodeEditor.Text = "for (int i = 0; i < 4; i++)\n{\n    robot.Move();\n}";
            }
            else
            {
                TheoryText.Text = "Команда robot.Move(); перемещает робота на одну клетку вперёд.";
                CodeEditor.Text = "robot.Move();";
            }
            DrawScene();
        }

        private async void Run_Click(object sender, RoutedEventArgs e)
        {
            moves = 0;
            DrawScene();
            MatchCollection commands = Regex.Matches(CodeEditor.Text, @"robot\.Move\s*\(\s*\)\s*;");
            if (commands.Count == 0)
            {
                DrawScene();
                DiagnosticText.Text = "Команды robot.Move(); не найдены. Проверь код и попробуй ещё раз.";
                DiagnosticText.Foreground = Brushes.DarkOrange;
                return;
            }

            Match loop = Regex.Match(CodeEditor.Text, @"for\s*\([^;]*;\s*\w+\s*<\s*(\d+)");
            int totalMoves = commands.Count;
            if (loop.Success && int.TryParse(loop.Groups[1].Value, out int repetitions))
            {
                totalMoves *= repetitions;
            }

            RunButton.IsEnabled = false;
            ResetButton.IsEnabled = false;
            DiagnosticText.Text = "Робот на старте. Выполнение начнётся через полсекунды…";
            DiagnosticText.Foreground = Brushes.SlateGray;
            await Task.Delay(500);
            for (int step = 0; step < totalMoves; step++)
            {
                moves++;
                DrawScene();
                await Task.Delay(500);
            }
            RunButton.IsEnabled = true;
            ResetButton.IsEnabled = true;

            if (moves == 4)
            {
                DiagnosticText.Text = "Все команды выполнены. Робот добрался до цели! ★★★";
                DiagnosticText.Foreground = Brushes.SeaGreen;
            }
            else if (moves > 4)
            {
                DiagnosticText.Text = "Все команды выполнены, но робот прошёл мимо цели и вышел за пределы поля.";
                DiagnosticText.Foreground = Brushes.DarkOrange;
            }
            else
            {
                DiagnosticText.Text = "Все команды выполнены. Робот прошёл " + moves + " из 4 клеток и не дошёл до цели.";
                DiagnosticText.Foreground = Brushes.DarkOrange;
            }
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            moves = 0;
            DrawScene();
            DiagnosticText.Text = "Сцена сброшена. Попробуй снова.";
            DiagnosticText.Foreground = Brushes.SlateGray;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void DrawScene()
        {
            Scene.Children.Clear();
            int cell = 42;
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 6; col++)
                {
                    Rectangle tile = new Rectangle();
                    tile.Width = cell;
                    tile.Height = cell;
                    tile.Fill = Brushes.White;
                    tile.Stroke = new SolidColorBrush(Color.FromRgb(220, 226, 236));
                    Canvas.SetLeft(tile, 15 + col * cell);
                    Canvas.SetTop(tile, 8 + row * cell);
                    Scene.Children.Add(tile);
                }
            }
            Ellipse goal = new Ellipse();
            goal.Width = 22;
            goal.Height = 22;
            goal.Fill = Brushes.MediumSeaGreen;
            Canvas.SetLeft(goal, 15 + 5 * cell + 10);
            Canvas.SetTop(goal, 8 + cell + 10);
            Scene.Children.Add(goal);
            Rectangle robot = new Rectangle();
            robot.Width = 26;
            robot.Height = 26;
            robot.Fill = new SolidColorBrush(Color.FromRgb(82, 101, 232));
            Canvas.SetLeft(robot, 15 + (1 + moves) * cell + 8);
            Canvas.SetTop(robot, 8 + cell + 8);
            Scene.Children.Add(robot);
        }
    }
}
