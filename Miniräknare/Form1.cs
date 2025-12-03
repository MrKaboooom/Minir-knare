namespace Miniräknare
{
    public partial class Form1 : Form
    {
        double forsta_talet = 0;

        string raknesatt = "";

        double andra_talet = 0;

        double memory = 0;
            
        public Form1()
        {
            InitializeComponent();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            forsta_talet = Convert.ToDouble(textBox1.Text);

            raknesatt = "-";
            textBox1.Text = "";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            forsta_talet = Convert.ToDouble(textBox1.Text);

            raknesatt = "+";
            textBox1.Text = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "7";

        }

        private void button14_Click(object sender, EventArgs e)
        {


            double andratalet = Convert.ToDouble(textBox1.Text);

            if (raknesatt == "+")

            {

                double svar = forsta_talet + andratalet;

                textBox1.Text = svar.ToString();

            }

            if (raknesatt == "-")

            {

                double svar = forsta_talet - andratalet;

                textBox1.Text = svar.ToString();

            }

            if (raknesatt == "*")

            {

                double svar = forsta_talet * andratalet;

                textBox1.Text = svar.ToString();

            }

            if (raknesatt == "/")

            {

                double svar = forsta_talet / andratalet;

                textBox1.Text = svar.ToString();

            }


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            

        }

        private void button9_Click(object sender, EventArgs e)
        {
            forsta_talet = Convert.ToDouble(textBox1.Text);

            raknesatt = "*";
            textBox1.Text = "";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            forsta_talet = Convert.ToDouble(textBox1.Text);

            raknesatt = "/";
            textBox1.Text = "";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "8";

        }

        private void button15_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "9";

        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "4";

        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "5";

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "6";

        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "1";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "2";

        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "3";

        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "0";

        }

        private void button16_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
        }

        private void button17_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + ",";
        }

        private void button19_Click(object sender, EventArgs e)
        {
            memory = 0;
        }

        private void button20_Click(object sender, EventArgs e)
        {
            textBox1.Text = memory.ToString();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            memory = Convert.ToDouble(textBox1.Text);
        }

        private void button21_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "3,1415926535897932384626433832795";
        }

        private void button22_Click(object sender, EventArgs e)
        {
            forsta_talet = Convert.ToDouble(textBox1.Text);
            textBox1.Text = (forsta_talet * forsta_talet).ToString();
        }
        private void button23_Click(object sender, EventArgs e)
        {
            forsta_talet = Convert.ToDouble(textBox1.Text);

            string svaret = Math.Sqrt(forsta_talet).ToString();

            textBox1.Text = svaret;

        }
    }
}
