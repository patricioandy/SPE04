using System.Drawing;
namespace SPE04
{
    public partial class Form1 : Form
    {
        private int restante = 10;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            restante = 10;
            lblTiempo.Text = restante.ToString();
            lblTiempo.ForeColor = Color.Green;
            timer1.Start();
            if (int.TryParse(txtSegundos.Text, out int segundos) && segundos > 0)
            {
                restante = segundos;
                lblTiempo.Text = restante.ToString();
                lblTiempo.ForeColor = Color.Green;
                timer1.Start();
            }
            else
            {
                MessageBox.Show("Ingresa un número primero, entero mayor a cero.");
            }
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            restante--;
            lblTiempo.Text = restante.ToString();
            if (restante <= 3)
            {
                lblTiempo.ForeColor = Color.Red;
            }
            if (restante == 0)
            {
                timer1.Stop();
                MessageBox.Show("!Tiempo¡");
            }
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            restante = 10;
            txtSegundos.Text = "10";
            lblTiempo.Text = restante.ToString();
            lblTiempo.ForeColor= Color.Green;
        }
    }
}
