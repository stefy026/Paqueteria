namespace Paqueteria
{
    public class EnvioNormal : Envio, ICotizable
    {
        public EnvioNormal(string destino, double peso) : base(destino, peso)
        {
        }

        public override double CalcularCosto()
        {
            double costo;

            costo = 50 + (Peso * 10);

            return costo;
        }

        public override string ObtenerDatos()
        {
            string datos;

            datos = "Envio normal | " + base.ObtenerDatos();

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