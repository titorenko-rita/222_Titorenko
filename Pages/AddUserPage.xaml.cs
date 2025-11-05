using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.IO;
using System.Windows.Media.Imaging;

namespace _222_Titorenko.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddUserPage.xaml
    /// </summary>
    public partial class AddUserPage : Page
    {
        private User _currentUser = new User();
        private string selectedPhotoPath = null; // ← новое поле для хранения пути фото

        public AddUserPage()
        {
            InitializeComponent();
            DataContext = _currentUser;
        }

        public AddUserPage(User selectedUser)
        {
            InitializeComponent();
            _currentUser = selectedUser ?? new User();
            DataContext = _currentUser;

            // === Если редактируем пользователя, сразу отображаем фото ===
            if (!string.IsNullOrEmpty(_currentUser.Photo) && File.Exists(_currentUser.Photo))
            {
                UserPhoto.Source = new BitmapImage(new Uri(_currentUser.Photo));
                selectedPhotoPath = _currentUser.Photo;
            }
        }

        // === Выбор фото ===
        private void ButtonSelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Изображения (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                selectedPhotoPath = openFileDialog.FileName;
                UserPhoto.Source = new BitmapImage(new Uri(selectedPhotoPath));
            }
        }

        // === Сохранение пользователя ===
        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(_currentUser.Login))
                errors.AppendLine("Укажите логин!");
            if (string.IsNullOrWhiteSpace(_currentUser.Password))
                errors.AppendLine("Укажите пароль!");
            if (string.IsNullOrWhiteSpace(cmbRole.Text))
                errors.AppendLine("Выберите роль!");
            else
                _currentUser.Role = cmbRole.Text;
            if (string.IsNullOrWhiteSpace(_currentUser.FIO))
                errors.AppendLine("Укажите ФИО!");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка заполнения", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // === Сохраняем путь к фото, если он выбран ===
            if (selectedPhotoPath != null)
                _currentUser.Photo = selectedPhotoPath;

            // Если это новый пользователь — добавляем
            if (_currentUser.ID == 0)
                DBConnect.GetContext().User.Add(_currentUser);

            try
            {
                DBConnect.GetContext().SaveChanges();
                MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // === Очистка полей ===
        private void ButtonClean_Click(object sender, RoutedEventArgs e)
        {
            TBLogin.Clear();
            TBPass.Clear();
            cmbRole.SelectedIndex = -1;
            TBFio.Clear();
            UserPhoto.Source = null;
            selectedPhotoPath = null;
        }
    }
}
