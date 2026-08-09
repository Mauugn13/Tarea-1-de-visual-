namespace Tarea1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contrasena = txtContrasena.Text;

            if (usuario == "admin" && contrasena == "1234")
            {
                lblMensaje.Text = "¡Bienvenido al sistema!";
                lblMensaje.ForeColor = Color.Green;
            }
            else
            {
                lblMensaje.Text = "Usuario o contraseña incorrectos.";
                lblMensaje.ForeColor = Color.Red;
            }
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            double temperatura;

            if (!double.TryParse(txtTemperatura.Text, out temperatura))
            {
                MessageBox.Show("Ingrese un valor numérico válido.");
                return;
            }

            double resultado;

            if (rbCelsiusFahrenheit.Checked)
            {
                resultado = (temperatura * 9 / 5) + 32;
                lblResultado.Text = resultado.ToString("0.00") + " °F";
            }
            else if (rbFahrenheitCelsius.Checked)
            {
                resultado = (temperatura - 32) * 5 / 9;
                lblResultado.Text = resultado.ToString("0.00") + " °C";
            }
            else
            {
                MessageBox.Show("Seleccione un tipo de conversión.");
            }
        }
        int contador = 0;

        private void btnContar_Click(object sender, EventArgs e)
        {
            contador++;

            lblContador.Text = "Clics: " + contador;
        }

        private void Reiniciar_Click(object sender, EventArgs e)
        {
            contador = 0;

            lblContador.Text = "Clics: 0";
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double peso;
            double altura;

            if (!double.TryParse(txtPeso.Text, out peso) ||
                !double.TryParse(txtAltura.Text, out altura))
            {
                MessageBox.Show("Ingrese valores numéricos válidos.");
                return;
            }

            if (peso <= 0 || altura <= 0)
            {
                MessageBox.Show("El peso y la altura deben ser mayores que cero.");
                return;
            }

            double imc = peso / (altura * altura);

            lblIMC.Text = "IMC: " + imc.ToString("0.00");

            if (imc < 18.5)
            {
                lblCategoria.Text = "Categoría: Bajo peso";
            }
            else if (imc < 25)
            {
                lblCategoria.Text = "Categoría: Peso normal";
            }
            else if (imc < 30)
            {
                lblCategoria.Text = "Categoría: Sobrepeso";
            }
            else
            {
                lblCategoria.Text = "Categoría: Obesidad";
            }
        }

        private void Login_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
