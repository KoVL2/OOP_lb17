using lb_17;
using System;
using System.Windows.Forms;

namespace lb_17
{
    public partial class Form1 : Form
    {
        private Pair currentMoney1;
        private Pair currentMoney2;
        private Pair currentFraction1;
        private Pair currentFraction2;
        private Pair moneyResult;
        private Pair fractionResult;

        public Form1()
        {
            InitializeComponent();

            // Прив'язка подій
            btnCreateMoney1.Click += BtnCreateMoney1_Click;
            btnCreateMoney2.Click += BtnCreateMoney2_Click;
            btnCreateFraction1.Click += BtnCreateFraction1_Click;
            btnCreateFraction2.Click += BtnCreateFraction2_Click;
            btnAdd.Click += BtnAdd_Click;
            btnSubtract.Click += BtnSubtract_Click;
            btnMultiply.Click += BtnMultiply_Click;
            btnDivide.Click += BtnDivide_Click;
        }

        // Створення Money 1
        private void BtnCreateMoney1_Click(object sender, EventArgs e)
        {
            try
            {
                currentMoney1 = Money.Parse(txtMoney1.Text);
                lblMoney1Value.Text = currentMoney1?.ToString() ?? "—";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        // Створення Money 2
        private void BtnCreateMoney2_Click(object sender, EventArgs e)
        {
            try
            {
                currentMoney2 = Money.Parse(txtMoney2.Text);
                lblMoney2Value.Text = currentMoney2?.ToString() ?? "—";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        // Створення Fraction 1
        private void BtnCreateFraction1_Click(object sender, EventArgs e)
        {
            try
            {
                currentFraction1 = Fraction.Parse(txtFraction1.Text);
                lblFraction1Value.Text = currentFraction1?.ToString() ?? "—";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        // Створення Fraction 2
        private void BtnCreateFraction2_Click(object sender, EventArgs e)
        {
            try
            {
                currentFraction2 = Fraction.Parse(txtFraction2.Text);
                lblFraction2Value.Text = currentFraction2?.ToString() ?? "—";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        // Операція додати
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string result = "";

            // Додавання для Money
            if (currentMoney1 != null && currentMoney2 != null)
            {
                moneyResult = currentMoney1.Add(currentMoney2);
                result += moneyResult?.ToString() ?? "—";
            }
            else
            {
                result += "Гроші не створені";
            }

            result += "\r\n";

            // Додавання для Fraction
            if (currentFraction1 != null && currentFraction2 != null)
            {
                fractionResult = currentFraction1.Add(currentFraction2);
                result += fractionResult?.ToString() ?? "—";
            }
            else
            {
                result += "Дроби не створені";
            }

            lblResult.Text = result;
        }

        // Операція відняти
        private void BtnSubtract_Click(object sender, EventArgs e)
        {
            string result = "";

            // Віднімання для Money
            if (currentMoney1 != null && currentMoney2 != null)
            {
                moneyResult = currentMoney1.Subtract(currentMoney2);
                result += moneyResult?.ToString() ?? "—";
            }
            else
            {
                result += "Гроші не створені";
            }

            result += "\r\n";

            // Віднімання для Fraction
            if (currentFraction1 != null && currentFraction2 != null)
            {
                fractionResult = currentFraction1.Subtract(currentFraction2);
                result += fractionResult?.ToString() ?? "—";
            }
            else
            {
                result += "Дроби не створені";
            }

            lblResult.Text = result;
        }

        // Операція множити
        private void BtnMultiply_Click(object sender, EventArgs e)
        {
            string result = "";

            // Множення для Money (не підтримується)
            if (currentMoney1 != null && currentMoney2 != null)
            {
                result += "Множення Money не підтримується";
            }
            else
            {
                result += "Гроші не створені";
            }

            result += "\r\n";

            // Множення для Fraction
            if (currentFraction1 != null && currentFraction2 != null)
            {
                try
                {
                    fractionResult = currentFraction1.Multiply(currentFraction2);
                    result += fractionResult?.ToString() ?? "—";
                }
                catch (Exception ex)
                {
                    result += "Помилка: " + ex.Message;
                }
            }
            else
            {
                result += "Дроби не створені";
            }

            lblResult.Text = result;
        }

        // Операція ділити
        private void BtnDivide_Click(object sender, EventArgs e)
        {
            string result = "";

            // Ділення для Money (не підтримується)
            if (currentMoney1 != null && currentMoney2 != null)
            {
                result += "Ділення Money не підтримується";
            }
            else
            {
                result += "Гроші не створені";
            }

            result += "\r\n";

            // Ділення для Fraction
            if (currentFraction1 != null && currentFraction2 != null)
            {
                try
                {
                    fractionResult = currentFraction1.Divide(currentFraction2);
                    result += fractionResult?.ToString() ?? "—";
                }
                catch (Exception ex)
                {
                    result += "Помилка: " + ex.Message;
                }
            }
            else
            {
                result += "Дроби не створені";
            }

            lblResult.Text = result;
        }
    }
}