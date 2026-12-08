using System;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = Convert.ToDouble(textBox1.Text);
                double num2 = Convert.ToDouble(textBox2.Text);

                double result = num1 + num2;
                labelResult.Text = $"Result: {result}";
            }
            catch (FormatException)
            {
                labelResult.Text = "Error: Please enter valid numbers.";
            }
            catch (Exception ex)
            {
                labelResult.Text = $"Unexpected error: {ex.Message}";
            }
        }

        private void buttonSubtract_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = Convert.ToDouble(textBox1.Text);
                double num2 = Convert.ToDouble(textBox2.Text);

                double result = num1 - num2;
                labelResult.Text = $"Result: {result}";
            }
            catch (FormatException)
            {
                labelResult.Text = "Error: Please enter valid numbers.";
            }
            catch (Exception ex)
            {
                labelResult.Text = $"Unexpected error: {ex.Message}";
            }
        }

        private void buttonMultiply_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = Convert.ToDouble(textBox1.Text);
                double num2 = Convert.ToDouble(textBox2.Text);

                double result = num1 * num2;
                labelResult.Text = $"Result: {result}";
            }
            catch (FormatException)
            {
                labelResult.Text = "Error: Please enter valid numbers.";
            }
            catch (Exception ex)
            {
                labelResult.Text = $"Unexpected error: {ex.Message}";
            }
        }

        private void buttonDivide_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = Convert.ToDouble(textBox1.Text);
                double num2 = Convert.ToDouble(textBox2.Text);

                // Prevent division by zero
                if (num2 == 0)
                {
                    labelResult.Text = "Error: Cannot divide by zero.";
                    return;
                }

                double result = num1 / num2;
                labelResult.Text = $"Result: {result}";
            }
            catch (FormatException)
            {
                labelResult.Text = "Error: Please enter valid numbers.";
            }
            catch (Exception ex)
            {
                labelResult.Text = $"Unexpected error: {ex.Message}";
            }
        }
    }
}
