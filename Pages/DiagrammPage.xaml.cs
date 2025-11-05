using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms.DataVisualization.Charting;
using Word = Microsoft.Office.Interop.Word;
using Excel = Microsoft.Office.Interop.Excel;

namespace _222_Titorenko.Pages
{
    public partial class DiagrammPage : Page
    {
        private Entities _context = new Entities();

        public DiagrammPage()
        {
            InitializeComponent();

            // Настройка области диаграммы
            ChartPayments.ChartAreas.Add(new ChartArea("Main"));

            var currentSeries = new Series("Платежи")
            {
                IsValueShownAsLabel = true
            };
            ChartPayments.Series.Add(currentSeries);

            // Загрузка данных в комбобоксы
            CmbUser.ItemsSource = _context.User.ToList();
            CmbDiagram.ItemsSource = Enum.GetValues(typeof(SeriesChartType));
        }

        // Обновление диаграммы
        private void UpdateChart(object sender, SelectionChangedEventArgs e)
        {
            if (CmbUser.SelectedItem is User currentUser &&
                CmbDiagram.SelectedItem is SeriesChartType currentType)
            {
                Series currentSeries = ChartPayments.Series.FirstOrDefault();
                currentSeries.ChartType = currentType;
                currentSeries.Points.Clear();

                // Загружаем все категории
                var categories = _context.Category.ToList();

                // Проходим по всем категориям и считаем сумму платежей для выбранного пользователя
                foreach (var category in categories)
                {
                    decimal total = _context.Payment
                        .Where(p => p.UserID == currentUser.ID && p.CategoryID == category.ID) // ✅ Сравнение по ID
                        .Sum(p => (decimal?)p.Price * p.Num) ?? 0;

                    currentSeries.Points.AddXY(category.Name, total);
                }
            }
        }

        // Экспорт в Excel
        private void ExportExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var excelApp = new Excel.Application();
                excelApp.Visible = true;
                var workbook = excelApp.Workbooks.Add();
                Excel._Worksheet sheet = workbook.ActiveSheet;

                sheet.Cells[1, 1] = "Категория";
                sheet.Cells[1, 2] = "Сумма платежей";

                int row = 2;
                foreach (var point in ChartPayments.Series[0].Points)
                {
                    sheet.Cells[row, 1] = point.AxisLabel;
                    sheet.Cells[row, 2] = point.YValues[0];
                    row++;
                }

                sheet.Columns.AutoFit();
                MessageBox.Show("Экспорт в Excel выполнен успешно!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в Excel: {ex.Message}");
            }
        }

        // Экспорт в Word
        private void ExportWord_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var wordApp = new Word.Application();
                wordApp.Visible = true;
                var doc = wordApp.Documents.Add();

                Word.Paragraph header = doc.Paragraphs.Add();
                header.Range.Text = "Диаграмма платежей пользователей";
                header.Range.Font.Bold = 1;
                header.Range.Font.Size = 16;
                header.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                header.Range.InsertParagraphAfter();

                var table = doc.Tables.Add(header.Range, ChartPayments.Series[0].Points.Count + 1, 2);
                table.Cell(1, 1).Range.Text = "Категория";
                table.Cell(1, 2).Range.Text = "Сумма";

                int row = 2;
                foreach (var point in ChartPayments.Series[0].Points)
                {
                    table.Cell(row, 1).Range.Text = point.AxisLabel;
                    table.Cell(row, 2).Range.Text = point.YValues[0].ToString("F2");
                    row++;
                }

                table.Borders.Enable = 1;
                MessageBox.Show("Экспорт в Word выполнен успешно!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в Word: {ex.Message}");
            }
        }

        private void ButtonExportWord_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var allUsers = _context.User.ToList();
                var allCategories = _context.Category.ToList();

                // Создаём приложение Word
                var application = new Word.Application();
                Word.Document document = application.Documents.Add();

                foreach (var user in allUsers)
                {
                    // === Заголовок (ФИО пользователя) ===
                    Word.Paragraph userParagraph = document.Paragraphs.Add();
                    Word.Range userRange = userParagraph.Range;
                    userRange.Text = user.FIO;
                    userParagraph.set_Style("Заголовок1"); // иногда "Заголовок" не срабатывает
                    userRange.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                    userRange.InsertParagraphAfter();
                    document.Paragraphs.Add(); // пустая строка

                    // === Таблица с категориями и суммами ===
                    Word.Paragraph tableParagraph = document.Paragraphs.Add();
                    Word.Range tableRange = tableParagraph.Range;
                    Word.Table paymentsTable = document.Tables.Add(tableRange, allCategories.Count + 1, 2);

                    paymentsTable.Borders.InsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;
                    paymentsTable.Borders.OutsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;
                    paymentsTable.Range.Cells.VerticalAlignment = Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter;

                    // Заголовки таблицы
                    Word.Range cellRange;
                    cellRange = paymentsTable.Cell(1, 1).Range;
                    cellRange.Text = "Категория";
                    cellRange = paymentsTable.Cell(1, 2).Range;
                    cellRange.Text = "Сумма расходов";

                    paymentsTable.Rows[1].Range.Font.Name = "Times New Roman";
                    paymentsTable.Rows[1].Range.Font.Size = 14;
                    paymentsTable.Rows[1].Range.Bold = 1;
                    paymentsTable.Rows[1].Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;

                    // Заполняем таблицу
                    for (int i = 0; i < allCategories.Count; i++)
                    {
                        var currentCategory = allCategories[i];

                        cellRange = paymentsTable.Cell(i + 2, 1).Range;
                        cellRange.Text = currentCategory.Name;
                        cellRange.Font.Name = "Times New Roman";
                        cellRange.Font.Size = 12;

                        cellRange = paymentsTable.Cell(i + 2, 2).Range;
                        decimal sum = user.Payment
                            .Where(u => u.Category == currentCategory)
                            .Sum(u => u.Num * u.Price);

                        cellRange.Text = sum.ToString("N2") + " руб.";
                        cellRange.Font.Name = "Times New Roman";
                        cellRange.Font.Size = 12;
                    }

                    document.Paragraphs.Add(); // пустая строка

                    // === Максимальный платёж ===
                    Payment maxPayment = user.Payment
                        .OrderByDescending(u => u.Price * u.Num)
                        .FirstOrDefault();

                    if (maxPayment != null)
                    {
                        Word.Paragraph maxPaymentParagraph = document.Paragraphs.Add();
                        Word.Range maxPaymentRange = maxPaymentParagraph.Range;
                        maxPaymentRange.Text = $"Самый дорогой платёж — {maxPayment.Name} на {(maxPayment.Price * maxPayment.Num):N2} руб. от {maxPayment.Date:dd.MM.yyyy}";
                        maxPaymentParagraph.set_Style("Подзаголовок");
                        maxPaymentRange.Font.Color = Word.WdColor.wdColorDarkRed;
                        maxPaymentRange.InsertParagraphAfter();
                    }

                    // === Минимальный платёж ===
                    Payment minPayment = user.Payment
                        .OrderBy(u => u.Price * u.Num)
                        .FirstOrDefault();

                    if (minPayment != null)
                    {
                        Word.Paragraph minPaymentParagraph = document.Paragraphs.Add();
                        Word.Range minPaymentRange = minPaymentParagraph.Range;
                        minPaymentRange.Text = $"Самый дешёвый платёж — {minPayment.Name} на {(minPayment.Price * minPayment.Num):N2} руб. от {minPayment.Date:dd.MM.yyyy}";
                        minPaymentParagraph.set_Style("Подзаголовок");
                        minPaymentRange.Font.Color = Word.WdColor.wdColorDarkGreen;
                        minPaymentRange.InsertParagraphAfter();
                    }

                    // Разрыв страницы между пользователями
                    if (user != allUsers.Last())
                        document.Words.Last.InsertBreak(Word.WdBreakType.wdPageBreak);
                }

                // === Колонтитулы (страницы + дата) ===
                foreach (Word.Section section in document.Sections)
                {
                    // Нижний колонтитул (номер страницы)
                    Word.HeaderFooter footer = section.Footers[Word.WdHeaderFooterIndex.wdHeaderFooterPrimary];
                    footer.PageNumbers.Add(Word.WdPageNumberAlignment.wdAlignPageNumberCenter);

                    // Верхний колонтитул (дата)
                    Word.Range headerRange = section.Headers[Word.WdHeaderFooterIndex.wdHeaderFooterPrimary].Range;
                    headerRange.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                    headerRange.Font.Size = 10;
                    headerRange.Text = DateTime.Now.ToString("dd.MM.yyyy");
                }

                // === Сохранение ===
                string docPath = @"D:\Payments.docx";
                string pdfPath = @"D:\Payments.pdf";

                document.SaveAs2(docPath);
                document.SaveAs2(pdfPath, Word.WdExportFormat.wdExportFormatPDF);
                application.Visible = true;

                MessageBox.Show("Экспорт завершён! Документ сохранён на диск D:.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}");
            }
        }

        private void ButtonExportExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var allUsers = _context.User.ToList().OrderBy(u => u.FIO).ToList();
                var application = new Excel.Application();
                application.SheetsInNewWorkbook = allUsers.Count();
                Excel.Workbook workbook = application.Workbooks.Add(Type.Missing);

                decimal grandTotal = 0; // Общая сумма всех платежей

                for (int i = 0; i < allUsers.Count; i++)
                {
                    int startRowIndex = 1;
                    Excel.Worksheet worksheet = application.Worksheets.Item[i + 1];
                    worksheet.Name = allUsers[i].FIO.Length > 30
                        ? allUsers[i].FIO.Substring(0, 30)
                        : allUsers[i].FIO;

                    // === Заголовки ===
                    worksheet.Cells[1][startRowIndex] = "Дата платежа";
                    worksheet.Cells[2][startRowIndex] = "Название";
                    worksheet.Cells[3][startRowIndex] = "Стоимость";
                    worksheet.Cells[4][startRowIndex] = "Количество";
                    worksheet.Cells[5][startRowIndex] = "Сумма";

                    Excel.Range colHeaderRange = worksheet.Range[
                        worksheet.Cells[1][1],
                        worksheet.Cells[5][1]
                    ];
                    colHeaderRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    colHeaderRange.Font.Bold = true;
                    startRowIndex++;

                    // === Группировка по категориям ===
                    var userCategories = allUsers[i].Payment
                        .OrderBy(u => u.Date)
                        .GroupBy(u => u.Category)
                        .OrderBy(u => u.Key.Name);

                    foreach (var groupCategory in userCategories)
                    {
                        // Название категории
                        Excel.Range headerRange = worksheet.Range[
                            worksheet.Cells[1][startRowIndex],
                            worksheet.Cells[5][startRowIndex]
                        ];
                        headerRange.Merge();
                        headerRange.Value = groupCategory.Key.Name;
                        headerRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                        headerRange.Font.Italic = true;
                        startRowIndex++;

                        // === Платежи категории ===
                        foreach (var payment in groupCategory)
                        {
                            worksheet.Cells[1][startRowIndex] = payment.Date.ToString("dd.MM.yyyy");
                            worksheet.Cells[2][startRowIndex] = payment.Name;
                            worksheet.Cells[3][startRowIndex] = payment.Price;
                            (worksheet.Cells[3][startRowIndex] as Excel.Range).NumberFormat = "0.00";
                            worksheet.Cells[4][startRowIndex] = payment.Num;
                            worksheet.Cells[5][startRowIndex].Formula = $"=C{startRowIndex}*D{startRowIndex}";
                            (worksheet.Cells[5][startRowIndex] as Excel.Range).NumberFormat = "0.00";
                            startRowIndex++;
                        }

                        // === ИТОГО по категории ===
                        Excel.Range sumRange = worksheet.Range[
                            worksheet.Cells[1][startRowIndex],
                            worksheet.Cells[4][startRowIndex]
                        ];
                        sumRange.Merge();
                        sumRange.Value = "ИТОГО:";
                        sumRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignRight;

                        worksheet.Cells[5][startRowIndex].Formula =
                            $"=SUM(E{startRowIndex - groupCategory.Count()}:E{startRowIndex - 1})";
                        sumRange.Font.Bold = worksheet.Cells[5][startRowIndex].Font.Bold = true;
                        startRowIndex++;

                        // Сумма категории для общего итога
                        Excel.Range totalCell = worksheet.Cells[5][startRowIndex - 1];
                        grandTotal += Convert.ToDecimal(totalCell.Value ?? 0);
                    }

                    // === Границы таблицы ===
                    Excel.Range bordersRange = worksheet.Range[
                        worksheet.Cells[1][1],
                        worksheet.Cells[5][startRowIndex - 1]
                    ];
                    bordersRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;

                    // === Автоширина ===
                    worksheet.Columns.AutoFit();
                }

                // === Общий итог (новый лист) ===
                Excel.Worksheet summarySheet = workbook.Worksheets.Add(After: workbook.Worksheets[workbook.Worksheets.Count]);
                summarySheet.Name = "Общий итог";

                summarySheet.Cells[1, 1] = "Общий итог:";
                summarySheet.Cells[1, 2] = grandTotal;
                Excel.Range summaryRange = summarySheet.Range[summarySheet.Cells[1, 1], summarySheet.Cells[1, 2]];
                summaryRange.Font.Color = Excel.XlRgbColor.rgbRed;
                summaryRange.Font.Bold = true;
                summarySheet.Columns.AutoFit();

                // === Показ Excel ===
                application.Visible = true;

                MessageBox.Show("Экспорт в Excel завершён успешно!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}");
            }
        }


    }
}
