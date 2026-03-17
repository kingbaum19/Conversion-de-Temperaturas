namespace ConversorTemperatura
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            try
            {
                double temperatura = double.Parse(txtTemperatura.Text);
                double resultado = 0;

                //Detectar unidad de origen
                string origen = " ";
                if (rbCelsiusOrigen.Checked) origen = "C";
                else if (rbFarhrenheitOrigen.Checked) origen = "F";
                else if (rbKelvinOrigen.Checked) origen = "K";
                //Detectar unidad de destino
                string destino = " ";
                if (rbCelciusDestino.Checked) destino = "C";
                else if (rbFahrenheitDestino.Checked) destino = "F";
                else if (rbKelvinDestino.Checked) destino = "K";

                //Evitar misma unidad
                if (origen == destino)
                {
                    resultado = temperatura;
                }
                else
                {
                    //Logica de conversion
                    switch (origen + destino)
                    {
                        case "CF":
                            resultado = ConversorTemperatura.CelsiusAFahrenheit(temperatura);
                            break;
                        case "FC":
                            resultado = ConversorTemperatura.FahrenheitACelsius(temperatura);
                            break;
                        case "CK":
                            resultado = ConversorTemperatura.CelsiusAKelvin(temperatura);
                            break;
                        case "KC":
                            resultado = ConversorTemperatura.KelvinACelsius(temperatura);
                            break;
                        case "FK":
                            resultado = ConversorTemperatura.FahrenheitAKelvin(temperatura);
                            break;
                        case "KF":
                            resultado = ConversorTemperatura.KelvinAFarenheit(temperatura);
                            break;
                        default: MessageBox.Show(" Seleccione origen y destino válidos"); break;


                    }
                }
                lblResultado.Text = $"Resultado:{(double)resultado:F2}";



            }
            catch (Exception)
            {
                MessageBox.Show("Ingrese un valor numerico valido");
            }
        }

        private void rbCelsiusOrigen_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
