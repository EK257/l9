namespace l9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            decimal temp = numericUpDown1.Value;

            decimal conTemp = ConvertToFahrenheit(temp);

            label1.Text = conTemp + " F";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            decimal temp = numericUpDown1.Value;

            decimal conTemp = ConvertToCelsius(temp);

            label1.Text = conTemp + " C";
        }

        private decimal ConvertToCelsius(decimal far)
        {
            return (far - 32) / (decimal)1.8;
        }

        private decimal ConvertToFahrenheit(decimal cel)
        {
            return (decimal)1.8 * cel + 32;
        }
    }
}
