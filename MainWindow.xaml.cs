using Microsoft.Win32;
using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private string lastOperation = string.Empty;

        public MainWindow()
        {
            InitializeComponent();
            UpdateButtonsState();
        }

        private void Input_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateInput(amountTextBox, false);
            ValidateInput(rateTextBox, false);
            ValidateInput(monthsTextBox, true);

            UpdateButtonsState();
        }

        private void ValidateInput(TextBox textBox, bool mustBeInteger)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                SetError(textBox, "Поле не може бути порожнім");
                return;
            }

            if (mustBeInteger)
            {
                if (!int.TryParse(textBox.Text, out int value) || value <= 0)
                    SetError(textBox, "Введіть додатне ціле число");
                else
                    ClearError(textBox);
            }
            else
            {
                if (!double.TryParse(textBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double value) || value <= 0)
                    SetError(textBox, "Введіть додатне число");
                else
                    ClearError(textBox);
            }
        }

        private void SetError(TextBox textBox, string message)
        {
            textBox.BorderBrush = Brushes.Red;
            textBox.ToolTip = message;
        }

        private void ClearError(TextBox textBox)
        {
            textBox.ClearValue(Border.BorderBrushProperty);
            textBox.ToolTip = null;
        }

        private bool InputsAreValid()
        {
            return double.TryParse(amountTextBox.Text, out double a) && a > 0 &&
                   double.TryParse(rateTextBox.Text, out double r) && r > 0 &&
                   int.TryParse(monthsTextBox.Text, out int m) && m > 0;
        }

        private void UpdateButtonsState()
        {
            bool valid = InputsAreValid();

            calculateCreditButton.IsEnabled = valid;
            calculateDepositButton.IsEnabled = valid;
            saveResultButton.IsEnabled = valid && !string.IsNullOrEmpty(lastOperation);
        }

        private void CalculateCredit_Click(object sender, RoutedEventArgs e)
        {
            if (!InputsAreValid()) return;

            double amount = double.Parse(amountTextBox.Text);
            double rate = double.Parse(rateTextBox.Text) / 100;
            int months = int.Parse(monthsTextBox.Text);

            double monthlyRate = rate / 12;

            double monthlyPayment = amount *
                (monthlyRate * Math.Pow(1 + monthlyRate, months)) /
                (Math.Pow(1 + monthlyRate, months) - 1);

            double totalPayment = monthlyPayment * months;
            double overpayment = totalPayment - amount;

            resultTextBlock.Text =
                $"Щомісячний платіж: {monthlyPayment:F2}\n" +
                $"Переплата: {overpayment:F2}";

            lastOperation = "Кредит";
            UpdateButtonsState();
        }

        private void CalculateDeposit_Click(object sender, RoutedEventArgs e)
        {
            if (!InputsAreValid()) return;

            double amount = double.Parse(amountTextBox.Text);
            double rate = double.Parse(rateTextBox.Text) / 100;
            int months = int.Parse(monthsTextBox.Text);

            double totalAmount = amount * Math.Pow(1 + rate / 12, months);
            double profit = totalAmount - amount;

            resultTextBlock.Text =
                $"Кінцева сума: {totalAmount:F2}\n" +
                $"Прибуток: {profit:F2}";

            lastOperation = "Депозит";
            UpdateButtonsState();
        }

        private void SaveResult_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(lastOperation))
            {
                MessageBox.Show("Спочатку виконайте розрахунок");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "Text files (*.txt)|*.txt"
            };

            if (dialog.ShowDialog() == true)
            {
                string content =
                    $"Сума: {amountTextBox.Text}\n" +
                    $"Ставка: {rateTextBox.Text}\n" +
                    $"Термін: {monthsTextBox.Text}\n" +
                    $"Тип: {lastOperation}\n\n" +
                    resultTextBlock.Text;

                File.WriteAllText(dialog.FileName, content);
                MessageBox.Show("Файл успішно збережено");

                ResetForm();
            }
        }

        private void ResetForm()
        {
            amountTextBox.Clear();
            rateTextBox.Clear();
            monthsTextBox.Clear();
            resultTextBlock.Text = "";
            lastOperation = string.Empty;

            UpdateButtonsState();
        }
    }
}