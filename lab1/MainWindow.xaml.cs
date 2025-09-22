using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace lab_rab_1_1chast_FurdinNK_BPI2302
{
    public partial class MainWindow : Window
    {
        // Экземпляр нашего работника
        private Worker _currentWorker;

        public MainWindow()
        {
            InitializeComponent();
            // Инициализируем пустого работника при запуске
            _currentWorker = new Worker("", "", 0);
            UpdateResultTextBlock();
        }

        // Обработчик для кнопки "Увеличить оклад на 15%"
        private void ButtonMethod1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Обновляем данные работника из TextBox перед выполнением метода
                UpdateWorkerFromUI();

                // Вызываем метод 1
                _currentWorker.IncreaseSalaryBy15Percent();

                // Обновляем UI и выводим сообщение
                UpdateUIToWorker();
                UpdateResultTextBlock();
                MessageBox.Show("Оклад успешно увеличен на 15%!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик для кнопки "Проверить фамилию 'Иван'"
        private void ButtonMethod2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Обновляем данные работника из TextBox перед выполнением метода
                UpdateWorkerFromUI();

                // Вызываем метод 2
                _currentWorker.CheckSurnameAndSetEngineer();

                // Обновляем UI и выводим сообщение
                UpdateUIToWorker();
                UpdateResultTextBlock();
                MessageBox.Show("Проверка фамилии выполнена.", "Выполнено", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // --- Валидация ввода ---
        // Запрет ввода цифр в поле Фамилия
        private void TextBoxSurname_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (char.IsDigit(c))
                {
                    e.Handled = true; // Отклоняем ввод
                    return;
                }
            }
        }

        // Валидация ввода оклада: только цифры, точка (для десятичных) и Backspace
        private void TextBoxSalary_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Проверяем, является ли вводимый символ цифрой или точкой
            // Но точка может быть только одна
            if (!char.IsDigit(e.Text, 0))
            {
                if (e.Text == ",")
                {
                    // Если точка уже есть в тексте, отклоняем ввод новой
                    if (((TextBox)sender).Text.IndexOf(',') > -1)
                    {
                        e.Handled = true;
                    }
                }
                else
                {
                    e.Handled = true; // Отклоняем ввод всего, что не цифра и не точка
                }
            }
        }

        // Запрет ввода пробела в поле Оклад
        private void TextBoxSalary_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true; // Если пробел, отклоняем ввод
            }
        }

        // --- Вспомогательные методы ---
        // Обновляет объект Worker из значений TextBox
        private void UpdateWorkerFromUI()
        {
            _currentWorker.Surname = TextBoxSurname.Text;

            _currentWorker.Position = TextBoxPosition.Text;

            if (double.TryParse(TextBoxSalary.Text, out double salary))
            {
                _currentWorker.Salary = salary;
            }
            else
            {
                // Если не удалось распарсить оклад (поле пустое или не число)
                // Можно сбросить на 0 или выбросить исключение
                _currentWorker.Salary = 0;
                // throw new FormatException("Некорректное значение оклада.");
            }
        }

        // Обновляет TextBox из объекта Worker
        private void UpdateUIToWorker()
        {
            TextBoxSurname.Text = _currentWorker.Surname;
            TextBoxPosition.Text = _currentWorker.Position;
            TextBoxSalary.Text = _currentWorker.Salary.ToString("F2"); // Форматируем до двух знаков после запятой
        }

        // Обновляет TextBlock для вывода текущей информации о работнике
        private void UpdateResultTextBlock()
        {
            TextBlockResult.Text = _currentWorker.ToString();
        }
    }
}