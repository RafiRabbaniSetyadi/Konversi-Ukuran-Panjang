namespace konversi_ukuran_panjang
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            double kilometer = double.Parse(kilometertxt.Text);
            double meter = kilometer * 1000;
            
            metertxt.Text = meter.ToString();

            double centimeter = kilometer * 100000;

            centimetertxt.Text = centimeter.ToString();

            double inchi = kilometer * 39370;

            Inchitxt.Text = inchi.ToString();
        }
    }
}
