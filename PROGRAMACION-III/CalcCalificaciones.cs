using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROGRAMACION_III
{
    public partial class CalcCalificaciones : Form
    {
        public CalcCalificaciones()
        {
            InitializeComponent();
            this.AcceptButton = btnCalcular;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            int examen, plataforma, TF, AV;

            if (!int.TryParse(txtExamen.Text, out examen))
            {
                MessageBox.Show("Por favor, ingrese un número entero válido en el campo Examen.");
                txtExamen.Focus();
                return;
            }
            if (!int.TryParse(txtPlataforma.Text, out plataforma))
            {
                MessageBox.Show("Por favor, ingrese un número entero válido en el campo Plataforma.");
                txtPlataforma.Focus();
                return;
            }
            if (!int.TryParse(txtTF.Text, out TF))
            {
                MessageBox.Show("Por favor, ingrese un número entero válido en el campo TF.");
                txtTF.Focus();
                return;
            }
            if (!int.TryParse(txtAV.Text, out AV))
            {
                MessageBox.Show("Por favor, ingrese un número entero válido en el campo AV.");
                txtAV.Focus();
                return;
            }

            try
            {
                claUapa claUapa = new claUapa();                
                int nota = claUapa.calcularNota(examen, plataforma, TF, AV);
                txtNota.Text = nota.ToString();
                txtResultado.Text = claUapa.calcularResultado(nota);
                txtLiteral.Text = claUapa.calcularLiteral(nota);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular: " + ex.Message);
                return;
            }
        }
    }
}
