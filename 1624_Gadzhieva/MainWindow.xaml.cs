using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace _1624_Gadzhieva
{
    /// <summary>Главное окно.</summary>
    public partial class MainWindow : Window
    {
        /// <summary>Выход подтверждён.</summary>
        private bool _exitConfirmed = false;

        /// <summary>Конструктор, запуск таймера.</summary>
        public MainWindow()
        {
            InitializeComponent();
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) => TextBlockDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            timer.Start();
            TextBlockDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }

        /// <summary>Смена заголовка окна.</summary>
        private void MainFrame_Navigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {
            if (!(e.Content is Page page)) return;
            this.Title = $"Gadzhieva_1624 - {page.Title}";

            if (page is Pages.AuthPage)
                ButtonBack.Visibility = Visibility.Hidden;
            else
                ButtonBack.Visibility = Visibility.Visible;
        }

        /// <summary>Назад.</summary>
        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
                MainFrame.GoBack();
        }

        /// <summary>Выход.</summary>
        private void ButtonExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        /// <summary>Подтверждение выхода.</summary>
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (_exitConfirmed) return;
            if (MessageBox.Show("Вы действительно хотите выйти?", "Выход",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                _exitConfirmed = true;
            else
                e.Cancel = true;
        }
    }
}
