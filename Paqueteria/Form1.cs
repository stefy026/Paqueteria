using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Paqueteria
{
    public partial class Form1 : Form
    {
        private List<Envio> envios;

        public Form1()
        {
            InitializeComponent();
            envios = new List<Envio>();

            cboTipo.Items.Add("Normal");
            cboTipo.Items.Add("Express");
            cboTipo.Items.Add("Fragil");
            cboTipo.SelectedIndex = 0;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string destino;
            double peso;
            double extra;
            Envio envio;

            destino = txtDestino.Text.Trim();

            if (destino == "")
            {
                MessageBox.Show("Escribe el destino del envio.");
                return;
            }

            if (double.TryParse(txtPeso.Text, out peso) == false)
            {
                MessageBox.Show("Escribe un peso valido.");
                return;
            }

            if (peso <= 0)
            {
                MessageBox.Show("El peso debe ser mayor a cero.");
                return;
            }

            extra = 0;

            if (txtExtra.Text.Trim() != "")
            {
                if (double.TryParse(txtExtra.Text, out extra) == false)
                {
                    MessageBox.Show("Escribe un valor extra valido.");
                    return;
                }
            }

            if (cboTipo.Text == "Normal")
            {
                envio = new EnvioNormal(destino, peso);
            }
            else if (cboTipo.Text == "Express")
            {
                envio = new EnvioExpress(destino, peso, extra);
            }
            else
            {
                envio = new EnvioFragil(destino, peso, extra);
            }

            envios.Add(envio);

            MostrarCotizacion(envio);
            ActualizarLista();
            LimpiarCampos();
        }

        private void MostrarCotizacion(ICotizable cotizable)
        {
            MessageBox.Show(cotizable.CrearCotizacion(), "Cotizacion");
        }

        private void ActualizarLista()
        {
            int i;
            double total;

            lstEnvios.Items.Clear();
            total = 0;

            for (i = 0; i < envios.Count; i++)
            {
                lstEnvios.Items.Add(envios[i].ObtenerDatos() + " | Costo: $" + envios[i].CalcularCosto());
                total = total + envios[i].CalcularCosto();
            }

            lblTotal.Text = "Total: $" + total;
        }

        private void LimpiarCampos()
        {
            txtDestino.Clear();
            txtPeso.Clear();
            txtExtra.Clear();
            txtDestino.Focus();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            envios.Clear();
            lstEnvios.Items.Clear();
            lblTotal.Text = "Total: $0";
            LimpiarCampos();
        }
    }
}