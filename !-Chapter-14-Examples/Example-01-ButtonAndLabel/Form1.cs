using System;
using System.Windows.Forms;

namespace ButtonAndLabel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // This is the method Visual Studio generates for you when you
        // double-click button1 on the Designer surface.
        private void button1_Click(object sender, EventArgs e)
        {
            // Action when the button is clicked
            label1.Text = "Button clicked!";
        }

        // This is the method Visual Studio generates when you pick the
        // TextChanged event for textBox1 in the Properties window.
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            label1.Text = $"You typed: {textBox1.Text}";
        }
    }
}
