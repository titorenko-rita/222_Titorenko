using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace _222_Titorenko.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddPaymentPage.xaml
    /// </summary>
    public partial class AddPaymentPage : Page
    {
        private Payment _currentPayment = new Payment();

        public AddPaymentPage(Payment selectedPayment)
        {
            InitializeComponent();

            // Загружаем категории и пользователей
            CBCategory.ItemsSource = DBConnect.GetContext().Category.ToList();
            CBCategory.DisplayMemberPath = "Name";
            CBUser.ItemsSource = DBConnect.GetContext().User.ToList();
            CBUser.DisplayMemberPath = "FIO";

            if (selectedPayment != null)
                _currentPayment = selectedPayment;

            DataContext = _currentPayment;
        }

        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(TBPaymentName.Text))
                errors.AppendLine("Укажите название платежа!");
            if (string.IsNullOrWhiteSpace(TBAmount.Text))
                errors.AppendLine("Укажите сумму!");
            if (string.IsNullOrWhiteSpace(TBCount.Text))
                errors.AppendLine("Укажите количество!");
            if (string.IsNullOrWhiteSpace(TBDate.Text))
                errors.AppendLine("Укажите дату!");
            if (CBUser.SelectedItem == null)
                errors.AppendLine("Выберите пользователя!");
            if (CBCategory.SelectedItem == null)
                errors.AppendLine("Выберите категорию!");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Присваиваем данные из элементов управления объекту
                _currentPayment.Name = TBPaymentName.Text;
                _currentPayment.Price = decimal.Parse(TBAmount.Text);
                _currentPayment.Num = int.Parse(TBCount.Text);
                _currentPayment.Date = DateTime.Parse(TBDate.Text);
                _currentPayment.UserID = (int)CBUser.SelectedValue;
                _currentPayment.CategoryID = (int)CBCategory.SelectedValue;

                // Добавляем или обновляем запись
                if (_currentPayment.ID == 0)
                    DBConnect.GetContext().Payment.Add(_currentPayment);

                DBConnect.GetContext().SaveChanges();
                MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Проверьте формат числовых и датовых полей!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ButtonClean_Click(object sender, RoutedEventArgs e)
        {
            TBPaymentName.Text = "";
            TBAmount.Text = "";
            TBCount.Text = "";
            TBDate.Text = "";
            CBCategory.SelectedIndex = -1;
            CBUser.SelectedIndex = -1;
        }
    }
}
