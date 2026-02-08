using System.Runtime.CompilerServices;

namespace ProyectoAdivinanzas
{
    public partial class Form1 : Form
    {
        private int numeroS;
        private int pistaS1;
        private int pistaS2;
        private Random random = new Random();

        public Form1()
        {
            InitializeComponent();
            numeroSecreto();
            pistaMa();
            pistaMe();
        }

        public void numeroSecreto()
        {
            numeroS = random.Next(1, 101);
        }
        public void pistaMa()
        {
            pistaS1 = numeroS + random.Next(1, 16);
        }
        public void pistaMe()
        {
            pistaS2 = numeroS - random.Next(1, 16);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void botonad_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                respuesta.Text ="Por favor ingrese valores";
                return;
            }
            int numIngresado = int.Parse(textBox1.Text);
            if (numIngresado == numeroS)
            {
                respuesta.Text = "Felicidades has adivinado";
            }
            else
            {
                respuesta.Text = "Número incorrecto, intenta de nuevo";
                textBox1.Clear();
                textBox1.Focus();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (pistaS1 > 100)
            {
                pistaS1 = 100;
            }
            pista1.Text = "Pista 1: El número es menor que " + pistaS1;
        }
        private void pista1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (pistaS2 < 1)
            {
                pistaS2 = 1;
            }
            pista2.Text = "Pista 2: El número es mayor que " + pistaS2;
        }

        private void total_Click(object sender, EventArgs e)
        {
            int sumatoria = 0;
            for (int i = pistaS2; i <= pistaS1; i++)
            {
                if (i != numeroS)
                {
                   sumatoria += i;
                }
            }
            textBox2.Text = "La sumatoria es: " + sumatoria;



        }
    }
}
