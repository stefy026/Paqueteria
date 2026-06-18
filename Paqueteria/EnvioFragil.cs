namespace Paqueteria
{
    public class EnvioFragil : Envio, ICotizable
    {
        private double seguro;

        public double Seguro
        {
            get { return seguro; }
            set { seguro = value; }
        }

        public EnvioFragil(string destino, double peso, double seguro) : base(destino, peso)
        {
            this.seguro = seguro;
        }

        public override double CalcularCosto()
        {
            double costo;

            costo = 100 + (Peso * 15) + seguro;

            return costo;
        }

        public override string ObtenerDatos()
        {
            string datos;

            datos = "Envio fragil | " + base.ObtenerDatos() + " | Seguro: $" + seguro;

            return datos;
        }

        public string CrearCotizacion()
        {
            string cotizacion;

            cotizacion = ObtenerDatos() + " | Costo: $" + CalcularCosto();

            return cotizacion;
        }
    }
}