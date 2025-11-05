using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace _222_Titorenko.Pages
{
    public partial class ChangePassPage : Page
    {
        public ChangePassPage()
        {
            InitializeComponent();
        }

        // Хэширование пароля
        private string GetHash(string input)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(input);
                var hashBytes = sha.ComputeHash(bytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        // Обработка кнопки "Сохранить изменения"
        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbLogin.Text) ||
                string.IsNullOrEmpty(CurrentPasswordBox.Password) ||
                string.IsNullOrEmpty(NewPasswordBox.Password) ||
                string.IsNullOrEmpty(ConfirmPasswordBox.Password))
            {
                MessageBox.Show("Все поля обязательны к заполнению!");
                return;
            }

            string currentHash = GetHash(CurrentPasswordBox.Password);
            var user = DBConnect.GetContext().User
                .FirstOrDefault(u => u.Login == TbLogin.Text && u.Password == currentHash);

            if (user == null)
            {
                MessageBox.Show("Текущий логин или пароль неверный!");
                return;
            }

            // Проверка нового пароля
            bool hasLetter = NewPasswordBox.Password.Any(char.IsLetter);
            bool hasDigit = NewPasswordBox.Password.Any(char.IsDigit);

            if (!hasLetter || !hasDigit || NewPasswordBox.Password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов, буквы и цифры!");
                return;
            }

            if (NewPasswordBox.Password != ConfirmPasswordBox.Password)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }

            // Сохраняем новый пароль
            user.Password = GetHash(NewPasswordBox.Password);
            DBConnect.GetContext().SaveChanges();

            MessageBox.Show("Пароль успешно изменён!");
            NavigationService?.Navigate(new AuthPage());
        }
    }
}
