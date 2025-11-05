using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace _222_Titorenko.Pages
{
    /// <summary>
    /// Логика взаимодействия для UsersTabPage.xaml
    /// </summary>
    public partial class UsersTabPage : Page
    {
        public UsersTabPage()
        {
            InitializeComponent();
            LoadUsers();
        }

        // === Загрузка данных в таблицу ===
        private void LoadUsers()
        {
            try
            {
                DataGridUser.ItemsSource = DBConnect.GetContext().User.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке пользователей: {ex.Message}");
            }
        }

        // === Добавить пользователя ===
        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddUserPage());
        }

        // === Редактировать выбранного пользователя ===
        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            var selectedUser = DataGridUser.SelectedItem as User;
            if (selectedUser != null)
            {
                NavigationService.Navigate(new AddUserPage(selectedUser));
            }
            else
            {
                MessageBox.Show("Выберите пользователя для редактирования!");
            }
        }

        // === Удалить пользователя ===
        private void ButtonDel_Click(object sender, RoutedEventArgs e)
        {
            var selectedUser = DataGridUser.SelectedItem as User;

            if (selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя для удаления!");
                return;
            }

            var context = DBConnect.GetContext();

            // Проверяем, есть ли у пользователя платежи
            if (selectedUser.Payment.Any())
            {
                MessageBox.Show(
                    "Нельзя удалить пользователя, у которого есть платежи!",
                    "Ошибка удаления",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            if (MessageBox.Show(
                $"Удалить пользователя {selectedUser.FIO}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    context.User.Remove(selectedUser);
                    context.SaveChanges();
                    MessageBox.Show("Пользователь успешно удалён!");
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}");
                }
            }
        }
    }
}
