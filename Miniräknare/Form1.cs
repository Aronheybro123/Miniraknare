using System.Diagnostics.Metrics;

namespace Miniräknare
{
    public partial class Form1 : Form
    {
        double memory;
        double forsta_talet = 0;
        string raknesatt = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void button13_Click(object sender, EventArgs e)
        //det här är koden för * knappen
        {
            forsta_talet = Convert.ToDouble(textBox1.Text);
            raknesatt = "*";
            textBox1.Text = "";
        }

        private void button14_Click(object sender, EventArgs e)
        //Det här är koden för / knappen
        {
            forsta_talet = Convert.ToDouble(textBox1.Text);
            raknesatt = "/";
            textBox1.Text = "";
        }

        private void button9_Click(object sender, EventArgs e)
        //det här är koden för knappen 5
        {
            textBox1.Text = textBox1.Text + "5";
        }

        private void button11_Click(object sender, EventArgs e)
        //det här är koden för + knappen
        {
            forsta_talet = Convert.ToDouble(textBox1.Text);
            raknesatt = "+";
            textBox1.Text = "";
        }

        private void button8_Click(object sender, EventArgs e)
        //det här är koden för knappen 4
        {
            textBox1.Text = textBox1.Text + "4";
        }

        private void button1_Click(object sender, EventArgs e)
        //det här är koden för knappen 1
        {
            textBox1.Text = textBox1.Text + "1";
        }

        private void button10_Click(object sender, EventArgs e)
            //det här är koden för knappen 0
        {
            textBox1.Text = textBox1.Text + "0";
        }

        private void button7_Click(object sender, EventArgs e)
        //det här är koden för knappen 7
        {
            textBox1.Text = textBox1.Text + "7";
        }

        private void button2_Click(object sender, EventArgs e)
        //det här är koden för knappen 8
        {
            textBox1.Text = textBox1.Text + "8";
        }

        private void button6_Click(object sender, EventArgs e)
        //det här är koden för knappen 9
        {
            textBox1.Text = textBox1.Text + "9";
        }

        private void button4_Click(object sender, EventArgs e)
        //det här är koden för knappen 6
        {
            textBox1.Text = textBox1.Text + "6";
        }

        private void button5_Click(object sender, EventArgs e)
        //det här är koden för knappen 2
        {
            textBox1.Text = textBox1.Text + "2";
        }

        private void button3_Click(object sender, EventArgs e)
        //det här är koden för knappen 3
        {
            textBox1.Text = textBox1.Text + "3";
        }

        private void button15_Click(object sender, EventArgs e)
        //det här är koden för = knappen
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

        private void button12_Click(object sender, EventArgs e)
        //det här är koden för - knappen
        {
            forsta_talet = Convert.ToDouble(textBox1.Text);
            raknesatt = "-";
            textBox1.Text = "";
        }

        private void button10_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        //det här är koden för knappen ,
        {
            textBox1.Text += ",";
        }

        private void button10_Click_2(object sender, EventArgs e)
        //det här är koden för cancel knappen
        {
            textBox1.Text = "";
        }

        private void button28_Click(object sender, EventArgs e)
        //det här är koden för pi knappen
        {
            textBox1.Text = textBox1.Text = "3,14";
        }

        private void button27_Click(object sender, EventArgs e)
        // det här är koden för ✓x knappen
        {
            forsta_talet = Convert.ToDouble(textBox1.Text);
            string svaret = Math.Sqrt(forsta_talet).ToString();
            textBox1.Text = svaret;
        }

        private void button24_Click(object sender, EventArgs e)
        //det här är koden för x2 knappen
        {
            forsta_talet = Convert.ToDouble(textBox1.Text);
            textBox1.Text = (forsta_talet * forsta_talet).ToString();
        }

        private void button20_Click(object sender, EventArgs e)
        //det här är koden för cos knappen
        {
            {

                double v = Convert.ToDouble(textBox1.Text);

                double rad = v * Math.PI / 180;

                textBox1.Text = Math.Cos(rad).ToString();

            }
        }

        private void button22_Click(object sender, EventArgs e)
        //det här är koden för tan knappen
        {
            {

                double v = Convert.ToDouble(textBox1.Text);

                double rad = v * Math.PI / 180;

                textBox1.Text = Math.Tan(rad).ToString();

            }
        }

        private void button25_Click(object sender, EventArgs e)
        //det här är koden för sin knappen
        {
            {

                double v = Convert.ToDouble(textBox1.Text);

                double rad = v * Math.PI / 180;

                textBox1.Text = Math.Sin(rad).ToString();

            }
        }

        private void button23_Click(object sender, EventArgs e)
        //det här är koden för dec knappen
        {
            string bin = textBox1.Text;

            try
            {
                int dec = Convert.ToInt32(bin, 2);
                textBox1.Text = dec.ToString();
            }
            catch
            {
                textBox1.Text = "Går ej";
            }

        }
        private void button21_Click(object sender, EventArgs e)
        //det här är koden för bin knappen
        {
            try
            {
                int dec = Convert.ToInt32(textBox1.Text);
                string bin = Convert.ToString(dec, 2);

                textBox1.Text = bin;
            }
            catch
            {
                textBox1.Text = "Går ej";
            }
        }

        private void button19_Click(object sender, EventArgs e)
        //det här är koden för M+ knappen
        {
            memory = Convert.ToDouble(textBox1.Text);
        }

        private void button18_Click(object sender, EventArgs e)
        //det här är koden för MR knappen
        {
            textBox1.Text = memory.ToString();
        }

        private void button17_Click(object sender, EventArgs e)
        //det här är koden för MC knappen
        {
            memory = 0;
        }

        private void button26_Click(object sender, EventArgs e)
        //det här är koden för % knappen
        {


            double andratalet = Convert.ToDouble(textBox1.Text);

            if (raknesatt == "+")

            {

                double svar = forsta_talet + (forsta_talet / 100) * andratalet;

                textBox1.Text = svar.ToString();

            }

            if (raknesatt == "-")

            {

                double svar = forsta_talet - (forsta_talet / 100) * andratalet;

                textBox1.Text = svar.ToString();

            }

            if (raknesatt == "*")

            {

                double svar = (forsta_talet * andratalet) / 100;

                textBox1.Text = svar.ToString();

            }

            if (raknesatt == "/")

            {

                double svar = (forsta_talet / andratalet) * 100;

                textBox1.Text = svar.ToString();

            }
        }
    }
}
