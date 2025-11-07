using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;

namespace NextCalculator
{
    public partial class Form1 : Form
    {
        // Fix for CS8370: Use array initializer instead of collection expression
        public string[] alphabet = new string[] { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z" };


        // visual calculator
        public void SetVisualCalculation(string num1, string operation, string num2)
        {
            displayVisualCalculation.Text = $"Current Calculation: {(num1)} {operation} {num2}";
        }

        public bool CheckIfHasCharacters(string s)
        {
            foreach (string c in alphabet)
            {
                if (s.Contains(c))
                {
                    return true;
                }
            }
            return false;
        }

        public double Flip(double value)
        {
            return -value;
        }

        double firstNumber = 0;
        string operation = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // init
            SetVisualCalculation("", "", "");
        }

        private void Number_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            // if box isnt in calculation mode
            // then reset on typing numbers
            try 
            {
                if (displayTextBox.Text != "")
                {
                    double.Parse(displayTextBox.Text, CultureInfo.InvariantCulture);
                }
            }
            catch (FormatException) 
            {
                Clear_Button(null, null);
            }

            displayTextBox.Text += btn.Text;
        }

        private void Operator_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            
            try
            {
                firstNumber = double.Parse(displayTextBox.Text, CultureInfo.InvariantCulture);
            } catch
            {
                return;
            }
            
            operation = btn.Text;
            displayTextBox.Text = "";

            SetVisualCalculation(firstNumber.ToString(), operation, "");
        }

        private void Equals_Click(object sender, EventArgs e)
        {
            if (CheckIfHasCharacters(displayTextBox.Text))
            {
                return;
            }

            if (displayTextBox.Text == "") { return; }
            double secondNumber = double.Parse(displayTextBox.Text, CultureInfo.InvariantCulture);

            double result = 0;

            switch(operation)
            {
                case "+":
                    result = firstNumber + secondNumber;
                    break;
                case "-":
                    result = firstNumber - secondNumber;
                    break;
                case "x":
                    result = firstNumber * secondNumber;
                    break;
                case "/":
                    if (secondNumber == 0)
                    {
                        displayTextBox.Text = "Division by 0!";
                        return;
                    }
                    result = firstNumber / secondNumber;
                    break;
            }

            displayTextBox.Text = $"Result: {result}";

            SetVisualCalculation(firstNumber.ToString(), operation, secondNumber.ToString());

        }

        public void Clear_Button(object sender, EventArgs e)
        {
            displayTextBox.Text = "";
            operation = "";
            firstNumber = 0;
            SetVisualCalculation("", "", "");
        }

        public void Switch_Plus_Minus(object sender, EventArgs e)
        {
            //Button btn = (Button)sender;

            try
            {
                double number = double.Parse(displayTextBox.Text, CultureInfo.InvariantCulture);
                displayTextBox.Text = Flip(number).ToString();

            } catch(Exception)
            {
                return;
            }
        }

        public void Add_Decimal_Number(object sender, EventArgs e)
        {
            if (!displayTextBox.Text.Contains(".") && displayTextBox.Text != "")
            {
                try
                {
                    double.Parse(displayTextBox.Text, CultureInfo.InvariantCulture);
                }
                catch (Exception) { return; }

                displayTextBox.Text += ".";
            }
        }

        public void Add_Power_Of_Two(object sender, EventArgs e)
        {
            if (displayTextBox.Text != "")
            {
                double number = 0;
                try
                {
                    number = double.Parse(displayTextBox.Text, CultureInfo.InvariantCulture);
                }
                catch (Exception) { return; }

                displayTextBox.Text = Math.Pow(number, 2).ToString();
            }
        }

        public void Return_Button(object sender, EventArgs e)
        {
            if (displayTextBox.Text != "")
            {
                displayTextBox.Text = displayTextBox.Text.Remove(displayTextBox.Text.Length - 1);
            }
        }
    }
}
