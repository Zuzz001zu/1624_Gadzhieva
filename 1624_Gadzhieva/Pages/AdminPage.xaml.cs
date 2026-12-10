using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace _1624_Gadzhieva.Pages
{
    /// <summary>Администратор.</summary>
    public partial class AdminPage : Page
    {
        /// <summary>Конструктор.</summary>
        public AdminPage()
        {
            InitializeComponent();
            DataGridUser.ItemsSource = Gadzhieva_1624Entities.GetContext().User.ToList();
        }

        /// <summary>Обновление таблицы.</summary>
        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                Gadzhieva_1624Entities.GetContext().ChangeTracker.Entries().ToList().ForEach(x => x.Reload());
                DataGridUser.ItemsSource = Gadzhieva_1624Entities.GetContext().User.ToList();
            }
        }

        /// <summary>Добавить.</summary>
        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddUserPage(null));
        }

        /// <summary>Редактировать.</summary>
        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddUserPage((sender as Button).DataContext as User));
        }

        /// <summary>Удалить.</summary>
        private void ButtonDel_Click(object sender, RoutedEventArgs e)
        {
            var usersForRemoving = DataGridUser.SelectedItems.Cast<User>().ToList();
            if (usersForRemoving.Count == 0)
            {
                MessageBox.Show("Выделите хотя бы одну запись для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Вы точно хотите удалить записи в количестве {usersForRemoving.Count()} элементов?",
                    "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    Gadzhieva_1624Entities.GetContext().User.RemoveRange(usersForRemoving);
                    Gadzhieva_1624Entities.GetContext().SaveChanges();
                    MessageBox.Show("Данные успешно удалены!");
                    DataGridUser.ItemsSource = Gadzhieva_1624Entities.GetContext().User.ToList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }

        /// <summary>Транспортная задача.</summary>
        private void ButtonTransport_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new TransportPage());
        }
    }
}
