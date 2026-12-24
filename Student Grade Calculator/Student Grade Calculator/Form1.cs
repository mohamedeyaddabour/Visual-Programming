namespace Student_Grade_Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {

            if(string.IsNullOrWhiteSpace(midtermBox.Text) || string.IsNullOrWhiteSpace(finalBox.Text) || string.IsNullOrWhiteSpace(assignmentBox.Text) || string.IsNullOrWhiteSpace(projectBox.Text) || string.IsNullOrWhiteSpace(midtermPerc.Text) || string.IsNullOrWhiteSpace(finalPerc.Text) || string.IsNullOrWhiteSpace(assignmentPerc.Text) || string.IsNullOrWhiteSpace(projectPerc.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if(!double.TryParse(midtermBox.Text, out _) || !double.TryParse(finalBox.Text, out _) || !double.TryParse(assignmentBox.Text, out _) || !double.TryParse(projectBox.Text, out _) || !double.TryParse(midtermPerc.Text, out _) || !double.TryParse(finalPerc.Text, out _) || !double.TryParse(assignmentPerc.Text, out _) || !double.TryParse(projectPerc.Text, out _))
            {
                MessageBox.Show("Please enter valid numeric values.");
                return;
            }

            if(double.Parse(midtermPerc.Text) + double.Parse(finalPerc.Text) + double.Parse(assignmentPerc.Text) + double.Parse(projectPerc.Text) != 100)
            {
                MessageBox.Show("The total percentage must equal 100.");
                return;
            }

            double midtermGrade = double.Parse(midtermBox.Text) * (double.Parse(midtermPerc.Text)/100);
            double finalGrade = double.Parse(finalBox.Text) * (double.Parse(finalPerc.Text) / 100);
            double assignmentGrade = double.Parse(assignmentBox.Text) * (double.Parse(assignmentPerc.Text) / 100);
            double projectGrade = double.Parse(projectBox.Text) * (double.Parse(projectPerc.Text) / 100);

            double totalGrade = midtermGrade + finalGrade + assignmentGrade + projectGrade;

            lblResult.Text = $"Result: {totalGrade}";
        }
    }
}
