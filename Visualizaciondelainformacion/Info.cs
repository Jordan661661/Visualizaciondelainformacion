using System;

namespace Visualizaciondelainformacion
{
    public class Jugador
    {
        public string Nombre { get; set; } = string.Empty;
        public string Nacionalidad { get; set; } = string.Empty;
        public string Equipo { get; set; } = string.Empty;
        public string Posicion { get; set; } = string.Empty;
        // Precio de mercado actual
        public decimal Valor { get; set; }
        public decimal PrecioMercado { get; set; }
        // Precio máximo alcanzado
        public decimal PrecioMaximo { get; set; }
        public int AnoDebut { get; set; }
        public int Goles { get; set; }
        public long Partidos { get; set; }

        public Jugador() { }

        public override string ToString() => Nombre;
    }
}
