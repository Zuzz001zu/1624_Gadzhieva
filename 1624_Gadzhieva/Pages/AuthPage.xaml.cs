using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace _1624_Gadzhieva.Pages
{
    /// <summary>Авторизация.</summary>
    public partial class AuthPage : Page
    {
        /// <summary>Конструктор.</summary>
        public AuthPage()
        {
            InitializeComponent();
        }

        /// <summary>Вход.</summary>
        private void ButtonEnter_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TextBoxLogin.Text) || string.IsNullOrEmpty(PasswordBox.Password))
            {
                MessageBox.Show("Введите логин и пароль!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string hash = RegPage.GetHash(PasswordBox.Password);

            using (var db = new Gadzhieva_1624Entities())
            {
                var user = db.User.AsNoTracking()
                    .FirstOrDefault(u => u.Login == TextBoxLogin.Text && u.Password == hash);

                if (user == null)
                {
                    MessageBox.Show("Пользователь с такими данными не найден!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                MessageBox.Show($"Добро пожаловать, {user.FIO}!", "Успешная авторизация",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                switch (user.Role)
                {
                    case "Администратор":
                        NavigationService.Navigate(new AdminPage());
                        break;
                    case "Пользователь":
                        NavigationService.Navigate(new UserPage());
                        break;
                }
                TextBoxLogin.Clear();
                PasswordBox.Clear();
            }
        }

        /// <summary>Регистрация.</summary>
        private void ButtonReg_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegPage());
        }
    }
}
