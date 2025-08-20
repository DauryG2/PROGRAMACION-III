namespace PROGRAMACION_III
{
    public partial class CalcularNomina : Form
    {
        public CalcularNomina()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double sueldoBruto;
            try
            {
                if (double.TryParse(boxSueldoBruto.Text, out sueldoBruto))
                {
                    claNomina nomina = new claNomina();
                    double afp = nomina.CalcularAfp(sueldoBruto);
                    double ars = nomina.CalcularArs(sueldoBruto);
                    double isr = nomina.CalcularIsr(sueldoBruto);
                    double totalDescuentos = nomina.CalcularTotalDescuento(afp, ars, isr);
                    double sueldoNeto = nomina.CalcularSueldoNeto(sueldoBruto, totalDescuentos);

                    boxArs.Text = ars.ToString("F2");
                    boxAfp.Text = afp.ToString("F2");
                    boxIsr.Text = isr.ToString("F2");
                    boxTotalDes.Text = totalDescuentos.ToString("F2");
                    boxSueldoNeto.Text = sueldoNeto.ToString("F2");
                }
                else
                {
                    MessageBox.Show("Por favor, ingrese un valor numérico válido para el sueldo bruto.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular: " + ex.Message);
                return;
            }
        }
    }
}
