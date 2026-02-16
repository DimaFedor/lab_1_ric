using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        string lastOperation = "";

        public Form1()
        {
            InitializeComponent();
            UpdateButtonsState(); 


        }

        private void ValidateTextBox(TextBox tb, bool isInteger = false)
        {
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                errorProvider1.SetError(tb, "Поле не може бути порожнім!");
                return;
            }

            if (isInteger)
            {
                if (!int.TryParse(tb.Text, out int value))
                {
                    errorProvider1.SetError(tb, "Введіть ціле число!");
                }
                else if (value <= 0)
                {
                    errorProvider1.SetError(tb, "Число повинно бути більше 0!");
                }
                else
                {
                    errorProvider1.SetError(tb, "");
                }
            }
            else
            {
                if (!double.TryParse(tb.Text, out double value))
                {
                    errorProvider1.SetError(tb, "Введіть тільки числове значення!");
                }
                else if (value <= 0)
                {
                    errorProvider1.SetError(tb, "Число повинно бути більше 0!");
                }
                else
                {
                    errorProvider1.SetError(tb, "");
                }
            }
        }
        private void ResetForm()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();

            label5.Text = "";
            lastOperation = "";

            errorProvider1.Clear();

            UpdateButtonsState();
        }

        private void UpdateButtonsState()
        {
            bool validAmount = double.TryParse(textBox1.Text, out double a) && a > 0;
            bool validRate = double.TryParse(textBox2.Text, out double r) && r > 0;
            bool validMonths = int.TryParse(textBox3.Text, out int m) && m > 0;

            bool allValid = validAmount && validRate && validMonths;

            button1.Enabled = allValid;
            button2.Enabled = allValid;
            button3.Enabled = allValid;

            if (allValid)
            {
              
                button1.BackColor = Color.FromArgb(33, 150, 243);
                button2.BackColor = Color.FromArgb(33, 150, 243);
                button1.ForeColor = Color.White;
                button2.ForeColor = Color.White;


                if (lastOperation != "")
                {
                   
                    button3.BackColor = Color.FromArgb(76, 175, 80);
                    button3.ForeColor = Color.White;
                }
                else
                {

                    button3.BackColor = SystemColors.Control;
                    button3.ForeColor = Color.Black;
                }
            }
            else
            {
                button1.BackColor = SystemColors.Control;
                button2.BackColor = SystemColors.Control;
                button3.BackColor = SystemColors.Control;

                button1.ForeColor = Color.Black;
                button2.ForeColor = Color.Black;
                button3.ForeColor = Color.Black;
            }
        }






        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {


            try
            {
                double amount = Convert.ToDouble(textBox1.Text);
                double rate = Convert.ToDouble(textBox2.Text) / 100;
                int months = Convert.ToInt32(textBox3.Text);

                if (amount <= 0 || rate <= 0 || months <= 0)
                {
                    MessageBox.Show("Введіть додатні значення!");
                    return;
                }

                double monthlyRate = rate / 12;

                double monthlyPayment = amount *
                    (monthlyRate * Math.Pow(1 + monthlyRate, months)) /
                    (Math.Pow(1 + monthlyRate, months) - 1);

                double totalPayment = monthlyPayment * months;
                double overpayment = totalPayment - amount;

                label5.Text = "Щомісячний платіж: " + monthlyPayment.ToString("F2") +
                              "\nПереплата: " + overpayment.ToString("F2");

                lastOperation = "Кредит";
                UpdateButtonsState();
            }
            catch
            {
                MessageBox.Show("Помилка введення даних!");
            }
    

        }

        private void button2_Click(object sender, EventArgs e)
        {


            try
            {
                double amount = Convert.ToDouble(textBox1.Text);
                double rate = Convert.ToDouble(textBox2.Text) / 100;
                int months = Convert.ToInt32(textBox3.Text);

                if (amount <= 0 || rate <= 0 || months <= 0)
                {
                    MessageBox.Show("Введіть додатні значення!");
                    return;
                }

                double totalAmount = amount * Math.Pow(1 + rate / 12, months);
                double profit = totalAmount - amount;

                label5.Text = "Кінцева сума: " + totalAmount.ToString("F2") +
                              "\nПрибуток: " + profit.ToString("F2");

                lastOperation = "Депозит";
                UpdateButtonsState();
            }
            catch
            {
                MessageBox.Show("Помилка введення даних!");
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (lastOperation == "")
            {
                MessageBox.Show("Спочатку виконайте розрахунок!");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text files (*.txt)|*.txt";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                System.IO.File.WriteAllText(saveFileDialog.FileName,
                    "Сума: " + textBox1.Text +
                    "\r\nСтавка: " + textBox2.Text +
                    "\r\nТермін: " + textBox3.Text +
                    "\r\nТип: " + lastOperation +
                    "\r\n\r\n" + label5.Text);

                MessageBox.Show("Файл збережено!");
                ResetForm();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ValidateTextBox(textBox1);
            UpdateButtonsState();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            ValidateTextBox(textBox2);
            UpdateButtonsState();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            ValidateTextBox(textBox3, true);
            UpdateButtonsState();
        }
    }
}
