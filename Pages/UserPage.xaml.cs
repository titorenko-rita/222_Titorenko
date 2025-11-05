using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using _222_Titorenko.Pages;

namespace _222_Titorenko.Pages
{
    /// <summary>
    /// Логика взаимодействия для UserPage.xaml
    /// </summary>
    public partial class UserPage : Page
    {
        public UserPage()
        {
            InitializeComponent();

            // Загружаем список пользователей при открытии страницы
            var currentUser = DBConnect.GetContext().User.ToList();
            ListUser.ItemsSource = currentUser;
        }

        // === Очистка фильтров ===
        private void clearFiltersButton_Click_1(object sender, RoutedEventArgs e)
        {
            fioFilterTextBox.Text = "";
            sortComboBox.SelectedIndex = 0;
            onlyAdminCheckBox.IsChecked = false;
        }

        // === Фильтрация по ФИО ===
        private void fioFilterTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateUser();
        }

        // === Сортировка ===
        private void sortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateUser();
        }

        // === Фильтр "только админы" ===
        private void onlyAdminCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            UpdateUser();
        }

        private void onlyAdminCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            UpdateUser();
        }

        // === Метод обновления списка ===
        private void UpdateUser()
        {
            if (!IsInitialized)
                return;

            try
            {
                List<User> currentUser = DBConnect.GetContext().User.ToList();

                // Фильтрация по ФИО
                if (!string.IsNullOrWhiteSpace(fioFilterTextBox.Text))
                {
                    currentUser = currentUser
                        .Where(x => x.FIO.ToLower().Contains(fioFilterTextBox.Text.ToLower()))
                        .ToList();
                }

                // Фильтрация по роли (только администраторы)
                if (onlyAdminCheckBox.IsChecked.Value)
                {
                    currentUser = currentUser.Where(x => x.Role == "Admin").ToList();
                }

                // Сортировка по возрастанию / убыванию
                ListUser.ItemsSource = (sortComboBox.SelectedIndex == 0)
                    ? currentUser.OrderBy(x => x.FIO).ToList()
                    : currentUser.OrderByDescending(x => x.FIO).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении списка: {ex.Message}");
            }
        }
    }
}
