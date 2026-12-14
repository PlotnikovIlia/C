using SimpleCalculator.Lib;
using System;
using System.Windows.Forms;

namespace SimpleCalculatorForm
{
    public partial class Form1 : Form
    {
        // Создаем экземпляр нашего класса логики
        private DataService ds = new DataService();

        public Form1()
        {
            InitializeComponent();
        }

        // Вспомогательный метод для получения чисел
        private bool TryGetNumbers(out double num1, out double num2)
        {
            num1 = 0;
            num2 = 0;

            // Заменяем точку на запятую для удобства пользователя (русская локаль)
            string str1 = textBoxNum1.Text.Replace(".", ",");
            string str2 = textBoxNum2.Text.Replace(".", ",");

            if (!double.TryParse(str1, out num1) || !double.TryParse(str2, out num2))
            {
                MessageBox.Show("Пожалуйста, введите корректные числа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
                textBoxResult.Text = ds.Add(a, b).ToString();
        }

        private void buttonSub_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
                textBoxResult.Text = ds.Subtract(a, b).ToString();
        }

        private void buttonMul_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
                textBoxResult.Text = ds.Multiply(a, b).ToString();
        }

        private void buttonDiv_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
            {
                try
                {
                    textBoxResult.Text = ds.Divide(a, b).ToString();
                }
                catch (DivideByZeroException ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonPow_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
                textBoxResult.Text = ds.Power(a, b).ToString();
        }

        private void buttonMod_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
            {
                try
                {
                    textBoxResult.Text = ds.Modulo(a, b).ToString();
                }
                catch (DivideByZeroException ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}