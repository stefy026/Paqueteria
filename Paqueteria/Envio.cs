namespace Paqueteria
{
    public abstract class Envio : ICotizable
    {
        private string destino;
        private double peso;

        public string Destino
        {
            get { return destino; }
            set { destino = value; }
        }

        public double Peso
        {
            get { return peso; }
            set { peso = value; }
        }

        public Envio(string destino, double peso)
        {
            this.destino = destino;
            this.peso = peso;
        }

        public abstract double CalcularCosto();

        public abstract string CrearCotizacion();

        public virtual string ObtenerDatos()
        {
            string datos;

            datos = "Destino: " + destino + " | Peso: " + peso + " kg";

            return datos;
        }
    }
}