using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace _222_Titorenko.Pages
{
    /// <summary>
    /// Логика взаимодействия для CategoryTabPage.xaml
    /// </summary>
    public partial class CategoryTabPage : Page
    {
        public CategoryTabPage()
        {
            InitializeComponent();

            // Подгружаем категории из БД
            DataGridCategory.ItemsSource = DBConnect.GetContext().Category.ToList();

            // Обновляем данные при повторном открытии страницы
            this.IsVisibleChanged += Page_IsVisibleChanged;
        }

        // Обновление данных при возвращении на страницу
        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                DBConnect.GetContext().ChangeTracker.Entries().ToList().ForEach(x => x.Reload());
                DataGridCategory.ItemsSource = DBConnect.GetContext().Category.ToList();
            }
        }

        // Добавление новой категории
        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AddCategoryPage(null));
        }

        // Удаление категории
        private void ButtonDel_Click(object sender, RoutedEventArgs e)
        {
            var categoryForRemoving = DataGridCategory.SelectedItems.Cast<Category>().ToList();

            if (categoryForRemoving.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одну категорию для удаления!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Вы точно хотите удалить {categoryForRemoving.Count} категорий?",
                                "Подтверждение",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    DBConnect.GetContext().Category.RemoveRange(categoryForRemoving);
                    DBConnect.GetContext().SaveChanges();

                    MessageBox.Show("Данные успешно удалены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    DataGridCategory.ItemsSource = DBConnect.GetContext().Category.ToList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Редактирование категории
        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AddCategoryPage((sender as Button).DataContext as Category));
        }
    }
}
