using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace _1624_Gadzhieva.Pages
{
    /// <summary>Добавление и редактирование.</summary>
    public partial class AddUserPage : Page
    {
        /// <summary>Текущий пользователь.</summary>
        private User _currentUser = new User();

        /// <summary>Старый хеш пароля.</summary>
        private string _oldPasswordHash;

        /// <summary>Конструктор.</summary>
        public AddUserPage(User selectedUser)
        {
            InitializeComponent();
            if (selectedUser != null)
            {
                _currentUser = selectedUser;
                _oldPasswordHash = selectedUser.Password;
            }
            DataContext = _currentUser;
        }

        /// <summary>Сохранение.</summary>
        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrWhiteSpace(_currentUser.Login))
                errors.AppendLine("Укажите логин!");
            if (string.IsNullOrWhiteSpace(_currentUser.Password))
                errors.AppendLine("Укажите пароль!");
            if ((_currentUser.Role == null) || (cmbRole.Text == ""))
                errors.AppendLine("Выберите роль!");
            else
                _currentUser.Role = cmbRole.Text;
            if (string.IsNullOrWhiteSpace(_currentUser.FIO))
                errors.AppendLine("Укажите Ф.И.О.!");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_currentUser.Password != _oldPasswordHash)
                _currentUser.Password = RegPage.GetHash(_currentUser.Password);

            if (string.IsNullOrWhiteSpace(_currentUser.Photo))
                _currentUser.Photo = null;

            if (_currentUser.ID == 0)
                Gadzhieva_1624Entities.GetContext().User.Add(_currentUser);

            try
            {
                Gadzhieva_1624Entities.GetContext().SaveChanges();
                MessageBox.Show("Данные успешно сохранены!", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
    }
}
