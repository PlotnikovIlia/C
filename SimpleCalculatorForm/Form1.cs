using System;
using System.Windows.Forms;

namespace SimpleCalculatorForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Вспомогательный метод для безопасного считывания чисел
        private bool TryGetNumbers(out double num1, out double num2)
        {
            num1 = 0;
            num2 = 0;

            // Проверяем, ввел ли пользователь числа (заменяем запятую на точку для парсинга)
            bool isNum1Valid = double.TryParse(textBoxNum1.Text.Replace(".", ","), out num1);
            bool isNum2Valid = double.TryParse(textBoxNum2.Text.Replace(".", ","), out num2);

            if (!isNum1Valid || !isNum2Valid)
            {
                MessageBox.Show("Пожалуйста, введите корректные числа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        // 1. Сложение
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
            {
                textBoxResult.Text = (a + b).ToString();
            }
        }

        // 2. Вычитание
        private void buttonSub_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
            {
                textBoxResult.Text = (a - b).ToString();
            }
        }

        // 3. Умножение
        private void buttonMul_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
            {
                textBoxResult.Text = (a * b).ToString();
            }
        }

        // 4. Деление
        private void buttonDiv_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
            {
                if (b == 0)
                {
                    MessageBox.Show("На ноль делить нельзя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                textBoxResult.Text = (a / b).ToString();
            }
        }

        // 5. Возведение в степень
        private void buttonPow_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
            {
                textBoxResult.Text = Math.Pow(a, b).ToString();
            }
        }

        // 6. Остаток от деления
        private void buttonMod_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
            {
                if (b == 0)
                {
                    MessageBox.Show("На ноль делить нельзя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                textBoxResult.Text = (a % b).ToString();
            }
        }
    }
}