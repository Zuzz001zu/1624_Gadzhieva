using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace _1624_Gadzhieva.Pages
{
    /// <summary>Пользователь.</summary>
    public partial class UserPage : Page
    {
        /// <summary>Конструктор.</summary>
        public UserPage()
        {
            InitializeComponent();
            CmbSorting.SelectedIndex = 0;
            CheckUser.IsChecked = false;
            UpdateUsers();
        }

        /// <summary>Поиск, фильтр, сортировка.</summary>
        private void UpdateUsers()
        {
            if (!IsInitialized) return;

            var currentUsers = Gadzhieva_1624Entities.GetContext().User.ToList();

            currentUsers = currentUsers.Where(x =>
                (x.FIO ?? "").ToLower().Contains(TextBoxSearch.Text.ToLower())).ToList();

            if (CheckUser.IsChecked.Value)
                currentUsers = currentUsers.Where(x => x.Role.Contains("Пользователь")).ToList();

            if (CmbSorting.SelectedIndex == 0)
                ListUser.ItemsSource = currentUsers.OrderBy(x => x.FIO).ToList();
            else
                ListUser.ItemsSource = currentUsers.OrderByDescending(x => x.FIO).ToList();
        }

        /// <summary>Поиск.</summary>
        private void TextBoxSearch_TextChanged(object sender, TextChangedEventArgs e) => UpdateUsers();

        /// <summary>Сортировка.</summary>
        private void CmbSorting_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateUsers();

        /// <summary>Фильтр вкл.</summary>
        private void CheckUser_Checked(object sender, RoutedEventArgs e) => UpdateUsers();

        /// <summary>Фильтр выкл.</summary>
        private void CheckUser_Unchecked(object sender, RoutedEventArgs e) => UpdateUsers();

        /// <summary>Сброс фильтра.</summary>
        private void ButtonClear_Click(object sender, RoutedEventArgs e)
        {
            TextBoxSearch.Clear();
            CmbSorting.SelectedIndex = 0;
            CheckUser.IsChecked = false;
            UpdateUsers();
        }

        /// <summary>Транспортная задача.</summary>
        private void ButtonTransport_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new TransportPage());
        }
    }
}
