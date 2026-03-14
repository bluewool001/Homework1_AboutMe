using Avalonia.Controls;

namespace Homework1_AboutMe
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CanResize = false;
            Width = 450;
            Height = 300;
        }

        private void ShowText(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (HiddenText.IsVisible == false)
            {
                HiddenText.IsVisible = true;
                Button1.Content = "Скрыть текст";
            }
            else
            {
                HiddenText.IsVisible = false;
                Button1.Content = "Показать текст";
            }

        }

        private void Exit(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            this.Close();
        }
    }
}