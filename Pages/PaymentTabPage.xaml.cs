using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity; // ✅ для Include()

namespace _222_Titorenko.Pages
{
    public partial class PaymentTabPage : Page
    {
        public PaymentTabPage()
        {
            InitializeComponent();

            // ✅ Загружаем связанные данные
            DataGridPayment.ItemsSource = DBConnect.GetContext()
                .Payment
                .Include("User")       // 🔹 исправлено
                .Include("Category")   // 🔹 категория тоже грузим
                .ToList();

            this.IsVisibleChanged += Page_IsVisibleChanged;
        }

        // ✅ Обновление данных при возврате на страницу
        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                DBConnect.GetContext().ChangeTracker.Entries().ToList().ForEach(x => x.Reload());

                DataGridPayment.ItemsSource = DBConnect.GetContext()
                    .Payment
                    .Include("User")      // 🔹 исправлено
                    .Include("Category")  // 🔹 исправлено
                    .ToList();
            }
        }

        // ✅ Добавление нового платежа
        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AddPaymentPage(null));
        }

        // ✅ Удаление платежей
        private void ButtonDel_Click(object sender, RoutedEventArgs e)
        {
            var paymentsForRemoving = DataGridPayment.SelectedItems.Cast<Payment>().ToList();

            if (paymentsForRemoving.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одну запись для удаления!",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Вы действительно хотите удалить {paymentsForRemoving.Count} запись(ей)?",
                                "Подтверждение удаления",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    DBConnect.GetContext().Payment.RemoveRange(paymentsForRemoving);
                    DBConnect.GetContext().SaveChanges();

                    MessageBox.Show("Записи успешно удалены!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    // 🔹 Исправляем здесь тоже
                    DataGridPayment.ItemsSource = DBConnect.GetContext()
                        .Payment
                        .Include("User")
                        .Include("Category")
                        .ToList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ✅ Редактирование платежа
        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new Pages.AddPaymentPage((sender as Button).DataContext as Payment));
        }
    }
}
