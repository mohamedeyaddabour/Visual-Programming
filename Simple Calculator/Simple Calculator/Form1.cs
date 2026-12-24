namespace Simple_Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculateBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(firstBox.Text) || string.IsNullOrWhiteSpace(secondBox.Text))
            {
                MessageBox.Show("Please enter both numbers.", "Simple Calculator");
                return;
            }

            if (!double.TryParse(firstBox.Text, out double firstNumber) ||
                !double.TryParse(secondBox.Text, out double secondNumber))
            {
                MessageBox.Show("Please enter valid numbers.", "Simple Calculator");
                return;
            }

            RadioButton? selectedOperation = operationGroup.Controls
                .OfType<RadioButton>()
                .FirstOrDefault(operation => operation.Checked);

            if (selectedOperation == null)
            {
                MessageBox.Show("Please select an operation.", "Simple Calculator");
                return;
            }

            double result;

            if (selectedOperation == addBtn)
            {
                result = firstNumber + secondNumber;
            }
            else if (selectedOperation == subtractBtn)
            {
                result = firstNumber - secondNumber;
            }
            else if (selectedOperation == multiplyBtn)
            {
                result = firstNumber * secondNumber;
            }
            else
            {
                if (secondNumber == 0)
                {
                    MessageBox.Show("Cannot divide by zero.", "Simple Calculator");
                    return;
                }

                result = firstNumber / secondNumber;
            }

            resultBox.Text = result.ToString();
        }
    }
}
