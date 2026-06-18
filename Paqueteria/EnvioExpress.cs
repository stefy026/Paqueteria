namespace Paqueteria
{
    public class EnvioExpress : Envio, ICotizable
    {
        private double cargoRapido;

        public double CargoRapido
        {
            get { return cargoRapido; }
            set { cargoRapido = value; }
        }

        public EnvioExpress(string destino, double peso, double cargoRapido) : base(destino, peso)
        {
            this.cargoRapido = cargoRapido;
        }

        public override double CalcularCosto()
        {
            double costo;

            costo = 80 + (Peso * 15) + cargoRapido;

            return costo;
        }

        public override string ObtenerDatos()
        {
            string datos;

            datos = "Envio express | " + base.ObtenerDatos() + " | Cargo rapido: $" + cargoRapido;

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