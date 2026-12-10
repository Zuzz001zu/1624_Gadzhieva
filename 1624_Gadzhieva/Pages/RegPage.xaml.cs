using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace _1624_Gadzhieva.Pages
{
    /// <summary>Регистрация.</summary>
    public partial class RegPage : Page
    {
        /// <summary>Конструктор.</summary>
        public RegPage()
        {
            InitializeComponent();
        }

        /// <summary>Хеш SHA-1.</summary>
        public static string GetHash(string password)
        {
            using (var hash = SHA1.Create())
            {
                return string.Concat(hash.ComputeHash(Encoding.UTF8.GetBytes(password))
                    .Select(x => x.ToString("X2")));
            }
        }

        /// <summary>Ввод только русских букв.</summary>
        private void TextBoxFIO_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[а-яА-ЯёЁ\s\-]+$");
        }

        /// <summary>Регистрация пользователя.</summary>
        private void ButtonRegister_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TextBoxLogin.Text) || string.IsNullOrEmpty(TextBoxFIO.Text) ||
                string.IsNullOrEmpty(PasswordBox.Password) || string.IsNullOrEmpty(PasswordBoxRepeat.Password))
            {
                MessageBox.Show("Заполните все поля!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new Gadzhieva_1624Entities())
            {
                if (db.User.Any(u => u.Login == TextBoxLogin.Text))
                {
                    MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string password = PasswordBox.Password;
                if (password.Length < 6)
                {
                    MessageBox.Show("Пароль должен содержать не менее 6 символов!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if (!Regex.IsMatch(password, @"^[a-zA-Z0-9!@#$%^&*_\-]+$"))
                {
                    MessageBox.Show("Пароль должен быть набран в английской раскладке!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if (!password.Any(char.IsDigit))
                {
                    MessageBox.Show("Пароль должен содержать хотя бы одну цифру!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (password != PasswordBoxRepeat.Password)
                {
                    MessageBox.Show("Пароли не совпадают!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                User userObject = new User
                {
                    FIO = TextBoxFIO.Text.Trim(),
                    Login = TextBoxLogin.Text.Trim(),
                    Password = GetHash(password),
                    Role = CmbRole.Text
                };
                db.User.Add(userObject);
                db.SaveChanges();
            }

            MessageBox.Show("Пользователь успешно зарегистрирован!", "Регистрация",
                MessageBoxButton.OK, MessageBoxImage.Information);

            TextBoxFIO.Clear();
            TextBoxLogin.Clear();
            PasswordBox.Clear();
            PasswordBoxRepeat.Clear();
            CmbRole.SelectedIndex = 1;
        }
    }
}
