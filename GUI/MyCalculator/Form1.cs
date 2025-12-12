using System;
using System.Data;
using System.Windows.Forms;

namespace MyCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Assign the same event handler to all buttons on the form
            foreach (Control control in this.Controls)
            {
                if (control is Button button)
                {
                    button.Click += Button_Click;
                }
            }
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            string buttonText = button.Text;

            switch (buttonText)
            {
                case "C":
                    txtResult.Clear();
                    break;

                case "=":
                    try
                    {
                        // Use DataTable.Compute to safely evaluate the expression
                        string expression = txtResult.Text.Replace("×", "*").Replace("÷", "/");
                        DataTable dt = new DataTable();
                        var result = dt.Compute(expression, "");
                        txtResult.Text = result.ToString();
                    }
                    catch
                    {
                        txtResult.Text = "Error";
                    }
                    break;

                default:
                    txtResult.Text += buttonText;
                    break;
            }
        }
    }
}